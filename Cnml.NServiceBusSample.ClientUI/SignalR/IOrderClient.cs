using Cnml.NServiceBusSample.ClientUI.Orders;

namespace Cnml.NServiceBusSample.ClientUI.SignalR;

public interface IOrderClient
{
    Task StatusUpdated(Guid id, OrderStatus status);
}