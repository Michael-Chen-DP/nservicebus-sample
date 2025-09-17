using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.ClientUI;

public sealed partial class OrderPlacedHandler(
    ILogger<OrderPlacedHandler> logger)
    : IHandleMessages<OrderPlaced>
{
    public Task Handle(OrderPlaced message, IMessageHandlerContext context)
    {
        LogOrderPlaced(message.Id, message.Item, message.FullName, message.Timestamp);
        return Task.CompletedTask;
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} by {user} for item {item} was placed at {time}.")]
    private partial void LogOrderPlaced(Guid id, string item, string user, DateTimeOffset time);
}
