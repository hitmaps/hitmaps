using API.Filters;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace API.Extensions;

public static class SignozTelemetryExtensions
{
    public const string ServiceName = "hitmaps-api";

    public static WebApplicationBuilder AddSignozTelemetry(this WebApplicationBuilder builder)
    {
        var endpoint = FirstConfigured(
            builder.Configuration["Signoz:Endpoint"],
            builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"])?.TrimEnd('/');
        var ingestionKey = FirstConfigured(
            builder.Configuration["Signoz:IngestionKey"],
            builder.Configuration["SIGNOZ_INGESTION_KEY"]);
        if (endpoint is null || ingestionKey is null)
            return builder;

        if (!Uri.TryCreate(endpoint, UriKind.Absolute, out var endpointUri)
            || (endpointUri.Scheme != Uri.UriSchemeHttp && endpointUri.Scheme != Uri.UriSchemeHttps))
        {
            Console.Error.WriteLine("SigNoz telemetry is off because Signoz:Endpoint is not an http(s) URL.");
            return builder;
        }

        var environmentName = builder.Environment.EnvironmentName;
        builder.Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource
                .AddService(ServiceName)
                .AddAttributes(new Dictionary<string, object>
                {
                    ["deployment.environment"] = environmentName
                }))
            .WithTracing(tracing => tracing
                .AddSource(HangfireTelemetryFilter.ActivitySourceName)
                .AddAspNetCoreInstrumentation(options =>
                {
                    options.RecordException = true;
                    options.Filter = context =>
                    {
                        var path = context.Request.Path;
                        return !path.StartsWithSegments("/hangfire")
                               && !path.StartsWithSegments("/openapi")
                               && !path.StartsWithSegments("/docs");
                    };
                })
                .AddHttpClientInstrumentation(options => { options.RecordException = true; })
                .AddSqlClientInstrumentation(options => { options.RecordException = true; })
                .AddOtlpExporter(options => ConfigureExporter(options, endpointUri, ingestionKey)))
            .WithMetrics(metrics => metrics
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation()
                .AddSqlClientInstrumentation()
                .AddOtlpExporter(options => ConfigureExporter(options, endpointUri, ingestionKey)));

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
            logging.AddOtlpExporter(options => ConfigureExporter(options, endpointUri, ingestionKey));
        });

        return builder;
    }

    private static void ConfigureExporter(OtlpExporterOptions options, Uri endpoint, string ingestionKey)
    {
        options.Endpoint = endpoint;
        options.Protocol = OtlpExportProtocol.HttpProtobuf;
        options.Headers = "signoz-ingestion-key=" + Uri.EscapeDataString(ingestionKey);
    }

    private static string? FirstConfigured(params string?[] values)
    {
        foreach (var value in values)
        {
            if (string.IsNullOrWhiteSpace(value))
                continue;

            var trimmed = value.Trim();
            if (trimmed.Length > 0)
                return trimmed;
        }

        return null;
    }
}
