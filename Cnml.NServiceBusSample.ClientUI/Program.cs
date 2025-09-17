using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.Messages;
using Cnml.NServiceBusSample.Orders;
using Microsoft.AspNetCore.Builder;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var endpointConfiguration = new EndpointConfiguration("ClientUI");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.UseConventionalRoutingTopology(QueueType.Quorum);
var connectionString = builder.Configuration.GetConnectionString("RabbitMQ")
    ?? throw new InvalidProgramException("No RabbitMQ connection string provided!");
transport.ConnectionString(connectionString);
var routing = transport.Routing();
routing.RouteToEndpoint(typeof(PlaceOrder), "Sales");
endpointConfiguration.EnableInstallers();
builder.UseNServiceBus(endpointConfiguration);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddSingleton<IStatusService, InMemoryStatusService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSignalR();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapHub<OrderHub>("/hub");
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

await app.RunAsync();
