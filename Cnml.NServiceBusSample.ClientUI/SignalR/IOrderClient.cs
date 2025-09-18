using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI.SignalR;

public interface IOrderClient
{
    Task StatusUpdated(Guid id, OrderStatus status);
}