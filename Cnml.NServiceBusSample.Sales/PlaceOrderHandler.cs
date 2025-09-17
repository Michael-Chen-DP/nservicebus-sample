using Cnml.NServiceBusSample.Messages;

namespace Cnml.NServiceBusSample.Sales;

public partial class PlaceOrderHandler(
    ILogger<PlaceOrderHandler> logger)
    : IHandleMessages<PlaceOrder>
{
    public Task Handle(PlaceOrder message, IMessageHandlerContext context)
    {
        LogOrderReceived(message.Id, message.Item, $"{message.FirstName} {message.LastName}");
        return Task.CompletedTask;
    }

    [LoggerMessage(LogLevel.Information, Message = "Order {id} was received by {user} for item {item}.")]
    private partial void LogOrderReceived(Guid id, string item, string user);
}
