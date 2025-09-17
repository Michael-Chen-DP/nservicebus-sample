using NServiceBus;

namespace Cnml.NServiceBusSample.Messages;

public class PlaceOrder : IMessage
{
    public required Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Item { get; set; }
}
