using Cnml.NServiceBusSample.EndpointConfig;

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Sales");
builder.ConfigureEndpoint(endpointConfiguration);
builder.UseNServiceBus(endpointConfiguration);

var host = builder.Build();
host.Run();
