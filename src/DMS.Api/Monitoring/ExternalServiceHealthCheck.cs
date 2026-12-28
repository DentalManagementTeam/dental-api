using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DMS.Api.Monitoring;

public sealed class ExternalServiceHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public ExternalServiceHealthCheck(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var services = _configuration.GetSection("Monitoring:ExternalServices").Get<ExternalServiceEndpoint[]>() ?? [];
        if (services.Length == 0)
        {
            return HealthCheckResult.Healthy("No external services are configured.");
        }

        var client = _httpClientFactory.CreateClient("external-health");
        var failed = new List<string>();
        foreach (var service in services)
        {
            var name = string.IsNullOrWhiteSpace(service.Name) ? "external" : service.Name;
            if (string.IsNullOrWhiteSpace(service.Url))
            {
                failed.Add(name);
                continue;
            }

            try
            {
                using var response = await client.GetAsync(service.Url, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    failed.Add($"{name} ({(int)response.StatusCode})");
                }
            }
            catch (Exception)
            {
                failed.Add(name);
            }
        }

        return failed.Count == 0
            ? HealthCheckResult.Healthy($"{services.Length} external service(s) reachable.")
            : HealthCheckResult.Unhealthy("Unreachable: " + string.Join(", ", failed));
    }

    private sealed class ExternalServiceEndpoint
    {
        public string Name { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
    }
}
