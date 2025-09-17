var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Sales");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.UseConventionalRoutingTopology(QueueType.Quorum);
var connectionString = builder.Configuration.GetConnectionString("RabbitMQ")
    ?? throw new InvalidProgramException("No RabbitMQ connection string provided!");
transport.ConnectionString(connectionString);
endpointConfiguration.EnableInstallers();
builder.UseNServiceBus(endpointConfiguration);

var host = builder.Build();
host.Run();
