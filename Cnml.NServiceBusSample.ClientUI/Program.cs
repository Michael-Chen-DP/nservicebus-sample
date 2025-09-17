using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.EndpointConfig;
using Cnml.NServiceBusSample.Messages;
using Cnml.NServiceBusSample.Orders;

var builder = WebApplication.CreateBuilder(args);

var endpointConfiguration = new EndpointConfiguration("ClientUI");
builder.ConfigureEndpoint(
    endpointConfiguration,
    routing =>
    {
        routing.RouteToEndpoint(typeof(OrderPlaced), "Sales");
    });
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
