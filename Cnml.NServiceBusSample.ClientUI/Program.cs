using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.EndpointConfig;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var endpointConfiguration = new EndpointConfiguration("ClientUI");
builder.ConfigureEndpoint(
    endpointConfiguration,
    routing =>
    {
        routing.RouteToEndpoint(typeof(PlaceOrder), "Sales");
    });
builder.UseNServiceBus(endpointConfiguration);

var npgsqlConnectionString = builder.Configuration.GetConnectionString("Npgsql")
    ?? throw new InvalidProgramException("No Npgsql connection string provided!");
builder.Services.AddDbContextPool<AppDbContext>(options => options
    .UseConfiguredNpgsql(npgsqlConnectionString)
);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddSignalR()
    .AddJsonProtocol(options => options
        .PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter<OrderStatus>())
    );
builder.Services.AddDataProtection()
    .PersistKeysToDbContext<AppDbContext>();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope
        .ServiceProvider
        .GetRequiredService<AppDbContext>()
        .Database
        .MigrateAsync()
        .ConfigureAwait(false);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    _ = app.UseExceptionHandler("/Error");
}

app.UseRouting();

app.UseAuthorization();

app.MapHealthChecks("/healthz")
    .RequireHost("localhost", "127.0.0.1");
app.MapHub<OrderHub>("/hub");
app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

await app
    .RunAsync()
    .ConfigureAwait(false);
