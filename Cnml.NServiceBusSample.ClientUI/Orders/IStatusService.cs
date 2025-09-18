using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public interface IStatusService
{
    Task<OrderStatus?> GetOrderStatus(Guid id, CancellationToken cancellationToken);
    Task SetOrderStatus(Guid id, OrderStatus status, CancellationToken cancellationToken);
}
