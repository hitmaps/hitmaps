using API.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;

namespace API.Test;

public class SignozTelemetryTests
{
    [Test]
    public void ItStaysOffWithoutAnIngestionKey()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Signoz:Endpoint"] = "https://otel.hitmaps.com",
            ["Signoz:IngestionKey"] = ""
        });

        builder.AddSignozTelemetry();

        Assert.That(TelemetryRegistrations(builder.Services), Is.Empty);
    }

    [Test]
    public void ItRegistersTracingWhenEndpointAndKeyAreSet()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Signoz:Endpoint"] = "http://127.0.0.1:9",
            ["Signoz:IngestionKey"] = "test-key"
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
