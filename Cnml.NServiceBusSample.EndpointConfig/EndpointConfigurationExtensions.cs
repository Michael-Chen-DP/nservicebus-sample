using Cnml.NServiceBusSample.Messages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NServiceBus;

namespace Cnml.NServiceBusSample.EndpointConfig;

public static class EndpointConfigurationExtensions
{
    public static IHostApplicationBuilder ConfigureEndpoint(
        this IHostApplicationBuilder builder, 
        EndpointConfiguration endpointConfiguration, 
        Action<RoutingSettings<RabbitMQTransport>>? configureRouting = default) {
        endpointConfiguration.UseSerialization<SystemJsonSerializer>();

        var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
        var rabbitMqConnectionString = builder.Configuration.GetConnectionString("RabbitMQ")
            ?? throw new InvalidProgramException("No RabbitMQ connection string provided!");
        transport.UseConventionalRoutingTopology(QueueType.Quorum);
        transport.ConnectionString(rabbitMqConnectionString);

        if (configureRouting is not null)
        {
            var routing = transport.Routing();
            configureRouting(routing);
        }

        var metrics = endpointConfiguration.EnableMetrics();
        var serviceControlMetricsAddress = builder.Configuration.GetConnectionString("ServiceControl")
            ?? throw new InvalidProgramException("No ServiceControl connection string provided!");
        metrics.SendMetricDataToServiceControl(serviceControlMetricsAddress, TimeSpan.FromMinutes(1));

        endpointConfiguration.EnableInstallers();

        return builder;
    }
}
