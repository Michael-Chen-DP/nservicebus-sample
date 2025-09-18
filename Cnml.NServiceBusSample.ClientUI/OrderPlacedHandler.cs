using Cnml.NServiceBusSample.ClientUI.Orders;
using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI;

public sealed partial class OrderPlacedHandler(
    ILogger<OrderPlacedHandler> logger,
    IStatusService statusService)
    : IHandleMessages<OrderPlaced>
{
    public async Task Handle(OrderPlaced message, IMessageHandlerContext context)
    {
        LogOrderPlaced(message.Id, message.Item, message.FullName, message.PlacedAt);
        await statusService
            .SetOrderStatus(message.Id, OrderStatus.Placed, context.CancellationToken)
            .ConfigureAwait(false);
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} by {user} for item {item} was placed at {time}.")]
    private partial void LogOrderPlaced(Guid id, string item, string user, DateTimeOffset time);
}
