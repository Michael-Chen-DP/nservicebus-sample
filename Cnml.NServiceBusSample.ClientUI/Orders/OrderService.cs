using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.Orders;

public partial class OrderService(
    ILogger<OrderService> logger,
    IStatusService statusService,
    IMessageSession messageSession)
    : IOrderService
{
    public async Task<PlaceOrder> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken) {
        var order = new PlaceOrder()
        {
            Id = Guid.CreateVersion7(),
            FirstName = info.FirstName,
            LastName = info.LastName,
            RequestedAt = DateTimeOffset.UtcNow,
            Item = info.Item,
        };
        await messageSession
            .Send(order, cancellationToken)
            .ConfigureAwait(false);
        await statusService
            .SetOrderStatus(order.Id, OrderStatus.Created)
            .ConfigureAwait(false);
        LogOrderPlaced(order.Id, order.Item);
        return order;
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} was created for {item}.")]
    private partial void LogOrderPlaced(Guid id, string item);
}

