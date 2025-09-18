using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public partial class OrderService(
    ILogger<OrderService> logger,
    AppDbContext dbContext,
    IHubContext<OrderHub, IOrderClient> hubContext,
    IMessageSession messageSession)
    : IOrderService
{
    public async Task<Order> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken)
    {
        var order = await CreateOrderAsync(info, cancellationToken)
            .ConfigureAwait(false);
        var command = PlaceOrder.FromOrder(order);
        await messageSession
            .Send(command, cancellationToken)
            .ConfigureAwait(false);
        LogOrderPlaced(order.Id, order.Item);
        return order;
    }

    public ValueTask<Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken)
        => dbContext
            .Orders
            .FindAsync(keyValues: [id], cancellationToken: cancellationToken);

    public async ValueTask<Order?> SetStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken)
    {
        if (await GetOrderAsync(id, cancellationToken)
            .ConfigureAwait(false)
            is not { } order)
        {
            return null;
        }

        order.Status = status;
        await SaveAndNotifyAsync(order, cancellationToken)
            .ConfigureAwait(false);
        return order;
    }

    private async Task<Order> CreateOrderAsync(OrderInfo info, CancellationToken cancellationToken)
    {
        var order = new Order()
        {
            Id = Guid.CreateVersion7(),
            Status = OrderStatus.Created,
            FirstName = info.FirstName,
            LastName = info.LastName,
            Item = info.Item,
        };
        _ = await dbContext.Orders
            .AddAsync(order, cancellationToken)
            .ConfigureAwait(false);
        await SaveAndNotifyAsync(order, cancellationToken)
            .ConfigureAwait(false);
        return order;
    }

    private async Task SaveAndNotifyAsync(Order order, CancellationToken cancellationToken)
    {
        var entry = dbContext.Orders.Entry(order);
        if (entry.State is not EntityState.Unchanged)
        {
            _ = await dbContext
                .SaveChangesAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        await NotifyClientAsync(order)
            .ConfigureAwait(false);
    }

    public Task NotifyClientAsync(Order order)
        => hubContext.Clients.All
            .StatusUpdated(order.Id, order.Status);

    [LoggerMessage(LogLevel.Information, Message = "Order {id} was created for {item}.")]
    private partial void LogOrderPlaced(Guid id, string item);
}

