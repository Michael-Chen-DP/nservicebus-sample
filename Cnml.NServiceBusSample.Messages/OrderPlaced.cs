namespace Cnml.NServiceBusSample.Messages;

public class OrderPlaced : IEvent
{
    public required Guid Id { get; set; }
    public required DateTimeOffset RequestedAt { get; set; }
    public required DateTimeOffset PlacedAt { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Item { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}
