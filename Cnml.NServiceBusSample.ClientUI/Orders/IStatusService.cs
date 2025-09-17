namespace Cnml.NServiceBusSample.ClientUI.Orders;

public interface IStatusService
{
    OrderStatus? GetOrderStatus(Guid id);
    void SetOrderStatus(Guid id, OrderStatus status);
}