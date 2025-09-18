using Cnml.NServiceBusSample.ClientUI.Data;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public interface IOrderService
{
    Task<Order> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken);
}

