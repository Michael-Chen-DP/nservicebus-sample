namespace Cnml.NServiceBusSample.Messages;

public class PlaceOrder : IMessage
{
    public required Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Item { get; set; }
    public string FullName => $"{FirstName} {LastName}";

    public OrderPlaced ToPlaced(DateTimeOffset? timestamp = default) => new()
    {
        Id = Id,
        FirstName = FirstName,
        LastName = LastName,
        Item = Item,
        Timestamp = timestamp ?? DateTime.UtcNow,
    };
}
