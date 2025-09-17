using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.Orders;

public interface IOrderService
{
    Task<PlaceOrder> PlaceOrderAsync(OrderInfo info, CancellationToken cancellationToken);
}