using System.Collections.Concurrent;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public class InMemoryStatusService : IStatusService
{
    private readonly ConcurrentDictionary<Guid, OrderStatus> _status = [];

    public void SetOrderStatus(Guid id, OrderStatus status)
        => _status[id] = status;

    public OrderStatus? GetOrderStatus(Guid id)
        => _status.GetValueOrDefault(id);
}

