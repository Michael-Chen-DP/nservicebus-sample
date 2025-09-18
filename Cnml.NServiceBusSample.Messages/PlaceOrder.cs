namespace Cnml.NServiceBusSample.Messages;

public class PlaceOrder : IMessage
{
    public required Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Item { get; set; }
    public required DateTimeOffset RequestedAt { get; set; }
    public string FullName => $"{FirstName} {LastName}";

    public static PlaceOrder FromOrder(Order order) => new()
    {
        Id = order.Id,
        FirstName = order.FirstName,
        LastName = order.LastName,
        RequestedAt = DateTimeOffset.UtcNow,
        Item = order.Item,
    };

    public OrderPlaced ToPlaced(DateTimeOffset? timestamp = default) => new()
    {
        Id = Id,
        FirstName = FirstName,
        LastName = LastName,
        RequestedAt = RequestedAt,
        Item = Item,
        PlacedAt = timestamp ?? DateTime.UtcNow,
    };
}
