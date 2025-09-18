namespace Cnml.NServiceBusSample.Messages;

public class Order
{
    public required Guid Id { get; set; }
    public required OrderStatus Status { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Item { get; set; }
    public string FullName => $"{FirstName} {LastName}";
}
