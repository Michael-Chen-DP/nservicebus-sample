using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Cnml.NServiceBusSample.EndpointConfig;

public static class HostApplicationBuilderExtensions
{
    public static IHostApplicationBuilder ConfigureEndpoint(
        this IHostApplicationBuilder builder,
        EndpointConfiguration endpointConfiguration,
        Action<RoutingSettings<RabbitMQTransport>>? configureRouting = default)
    {
        _ = endpointConfiguration.UseSerialization<SystemJsonSerializer>();

        var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
        var rabbitMqConnectionString = builder.Configuration.GetConnectionString("RabbitMQ")
            ?? throw new InvalidProgramException("No RabbitMQ connection string provided!");
        _ = transport.UseConventionalRoutingTopology(QueueType.Quorum);
        _ = transport.ConnectionString(rabbitMqConnectionString);

        if (configureRouting is not null)
        {
            var routing = transport.Routing();
            configureRouting(routing);
        }

        _ = endpointConfiguration.UseServicePlatform();

        return builder;
    }
}
