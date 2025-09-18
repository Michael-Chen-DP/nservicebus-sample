namespace Cnml.NServiceBusSample.EndpointConfig;

public static class EndpointConfigurationExtensions
{
    private static readonly ServicePlatformConnectionConfiguration _configuration = new()
    {
        ErrorQueue = "error",
        Heartbeats = new()
        {
            Enabled = true,
            HeartbeatsQueue = "Particular.ServiceControl",
            Frequency = TimeSpan.FromSeconds(10),
            TimeToLive = TimeSpan.FromSeconds(40),
        },
        CustomChecks = new()
        {
            Enabled = true,
            CustomChecksQueue = "Particular.ServiceControl"
        },
        MessageAudit = new()
        {
            Enabled = true,
            AuditQueue = "audit"
        },
        SagaAudit = new()
        {
            Enabled = true,
            SagaAuditQueue = "audit"
        },
        Metrics = new()
        {
            Enabled = true,
            MetricsQueue = "Particular.Monitoring",
            Interval = TimeSpan.FromSeconds(1),
        }
    };

    public static EndpointConfiguration UseServicePlatform(this EndpointConfiguration endpointConfiguration)
    {
        endpointConfiguration.ConnectToServicePlatform(_configuration);
        return endpointConfiguration;
    }
}
