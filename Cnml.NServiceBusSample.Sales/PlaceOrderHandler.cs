using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.Sales;

public partial class PlaceOrderHandler(
    ILogger<PlaceOrderHandler> logger)
    : IHandleMessages<PlaceOrder>
{
    public async Task Handle(PlaceOrder message, IMessageHandlerContext context)
    {
        LogOrderProcessing(message.Id, message.Item, message.FullName);
        await Task
            .Delay(5000, context.CancellationToken)
            .ConfigureAwait(false);
        var placedOrder = message.ToPlaced();
        LogOrderProcessed(placedOrder.Id, placedOrder.Timestamp);
        await context
            .Publish(placedOrder)
            .ConfigureAwait(false);
    }

    [LoggerMessage(LogLevel.Information, Message = "Processing order {id} received by {user} for item {item}...")]
    private partial void LogOrderProcessing(Guid id, string item, string user);

    [LoggerMessage(LogLevel.Information, Message = "Finished processing order {id} at {time}.")]
    private partial void LogOrderProcessed(Guid id, DateTimeOffset time);
}
