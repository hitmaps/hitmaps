using API.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace API.Test;

public class SignozTelemetryTests
{
    [Test]
    public void ItStaysOffWithoutAnEndpoint()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Signoz:Endpoint"] = ""
        });

        builder.AddSignozTelemetry();

        Assert.That(TelemetryRegistrations(builder.Services), Is.Empty);
    }

    [Test]
    public void ItRegistersTracingWhenAnEndpointIsSet()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Signoz:Endpoint"] = "http://127.0.0.1:9"
        });

        builder.AddSignozTelemetry();

        var registrations = TelemetryRegistrations(builder.Services);
        Assert.That(registrations, Does.Contain("OpenTelemetry.Trace.TracerProvider"));
        Assert.That(registrations, Does.Contain("OpenTelemetry.Metrics.MeterProvider"));
    }

    [Test]
    public void ItAddsTheCollectorSignalPath()
    {
        var endpoint = new Uri("http://operations-signoz-hrg4gf-otel-collector-1:4318");

        Assert.That(
            SignozTelemetryExtensions.WithSignalPath(endpoint, "/v1/traces").AbsoluteUri,
            Is.EqualTo("http://operations-signoz-hrg4gf-otel-collector-1:4318/v1/traces"));
        Assert.That(
            SignozTelemetryExtensions.WithSignalPath(endpoint, "/v1/metrics").AbsoluteUri,
            Is.EqualTo("http://operations-signoz-hrg4gf-otel-collector-1:4318/v1/metrics"));
        Assert.That(
            SignozTelemetryExtensions.WithSignalPath(endpoint, "/v1/logs").AbsoluteUri,
            Is.EqualTo("http://operations-signoz-hrg4gf-otel-collector-1:4318/v1/logs"));
    }

    [Test]
    public void ItLeavesAnAddressThatAlreadyHasTheSignalPath()
    {
        var endpoint = new Uri("http://operations-signoz-hrg4gf-otel-collector-1:4318/v1/traces");

        Assert.That(
            SignozTelemetryExtensions.WithSignalPath(endpoint, "/v1/traces").AbsoluteUri,
            Is.EqualTo("http://operations-signoz-hrg4gf-otel-collector-1:4318/v1/traces"));
    }

    [Test]
    public void ItUsesTheStandardExporterVariableWhenTheAppSettingIsBlank()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Signoz:Endpoint"] = "",
            ["OTEL_EXPORTER_OTLP_ENDPOINT"] = "http://127.0.0.1:9"
        });

        builder.AddSignozTelemetry();

        var registrations = TelemetryRegistrations(builder.Services);
        Assert.That(registrations, Does.Contain("OpenTelemetry.Trace.TracerProvider"));
        Assert.That(registrations, Does.Contain("OpenTelemetry.Metrics.MeterProvider"));
    }

    private static string[] TelemetryRegistrations(IServiceCollection services)
    {
        return services
            .SelectMany(descriptor => new[]
            {
                descriptor.ServiceType.FullName,
                descriptor.ImplementationType?.FullName
            })
            .OfType<string>()
            .Where(name => name.StartsWith("OpenTelemetry.", StringComparison.Ordinal))
            .Distinct()
            .Order()
            .ToArray();
    }
}
