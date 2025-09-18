using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace Cnml.NServiceBusSample.ClientUI.Orders;

public class InMemoryStatusService(
    IHubContext<OrderHub, IOrderClient> hubContext)
    : IStatusService
{
    private readonly ConcurrentDictionary<Guid, OrderStatus> _status = [];

    public async Task SetOrderStatus(Guid id, OrderStatus status)
    {
        _status[id] = status;
        await hubContext.Clients.All
            .StatusUpdated(id, status)
            .ConfigureAwait(false);
    }

    public OrderStatus? GetOrderStatus(Guid id)
        => _status.GetValueOrDefault(id);
}

