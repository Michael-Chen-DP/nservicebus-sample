using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public interface IOrderService
{
    ValueTask<Order?> GetOrderAsync(Guid id, CancellationToken cancellationToken);
    Task<Order> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken);
    ValueTask<Order?> SetStatusAsync(Guid id, OrderStatus status, CancellationToken cancellationToken);
}
