using Cnml.NServiceBusSample.ClientUI.SignalR;
using Cnml.NServiceBusSample.Data;
using Cnml.NServiceBusSample.Messages;
using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace Cnml.NServiceBusSample.ClientUI.Orders;


public class DbStatusService(
    AppDbContext dbContext,
    IHubContext<OrderHub, IOrderClient> hubContext)
    : IStatusService
{
    public async Task<OrderStatus?> GetOrderStatus(Guid id, CancellationToken cancellationToken)
    {
        if (await dbContext
            .Orders
            .FindAsync(keyValues: [id], cancellationToken: cancellationToken)
            .ConfigureAwait(false)
            is not { } order)
            return null;
        return order.Status;
    }

    public async Task SetOrderStatus(Guid id, OrderStatus status, CancellationToken cancellationToken)
    {
        if (await dbContext
            .Orders
            .FindAsync(keyValues: [id], cancellationToken: cancellationToken)
            .ConfigureAwait(false)
            is not { } order)
            throw new KeyNotFoundException($"Order {id} does not exist!");
        order.Status = status;
        await dbContext
            .SaveChangesAsync(cancellationToken)
            .ConfigureAwait(false);
        await hubContext.Clients.All
            .StatusUpdated(id, status)
            .ConfigureAwait(false);
    }
}
