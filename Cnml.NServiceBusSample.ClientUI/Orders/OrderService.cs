using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.Orders;

public partial class OrderService(
    ILogger<OrderService> logger,
    IMessageSession messageSession)
    : IOrderService
{
    public async Task<PlaceOrder> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken) {
        var order = new PlaceOrder()
        {
            Id = Guid.CreateVersion7(),
            FirstName = info.FirstName,
            LastName = info.LastName,
            Item = info.Item,
        };
        LogOrderPlaced(order.Id, order.Item);
        await messageSession
            .Send(order, cancellationToken)
            .ConfigureAwait(false);
        return order;
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} was placed for {item}.")]
    private partial void LogOrderPlaced(Guid id, string item);
}
