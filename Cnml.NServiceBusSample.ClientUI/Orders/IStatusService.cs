using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public interface IStatusService
{
    OrderStatus? GetOrderStatus(Guid id);
    Task SetOrderStatus(Guid id, OrderStatus status);
}
