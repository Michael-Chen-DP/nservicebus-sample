using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public partial class OrderService(
    ILogger<OrderService> logger,
    AppDbContext dbContext,
    IMessageSession messageSession)
    : IOrderService
{
    public async Task<Order> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken)
    {
        var order = new Order()
        {
            Id = Guid.CreateVersion7(),
            Status = OrderStatus.Created,
            FirstName = info.FirstName,
            LastName = info.LastName,
            Item = info.Item,
        };
        await dbContext.Orders
            .AddAsync(order, cancellationToken)
            .ConfigureAwait(false);
        await dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        var command = new PlaceOrder()
        {
            Id = Guid.CreateVersion7(),
            FirstName = order.FirstName,
            LastName = order.LastName,
            RequestedAt = DateTimeOffset.UtcNow,
            Item = order.Item,
        };
        await messageSession
            .Send(command, cancellationToken)
            .ConfigureAwait(false);
        LogOrderPlaced(order.Id, order.Item);
        return order;
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} was created for {item}.")]
    private partial void LogOrderPlaced(Guid id, string item);
}

