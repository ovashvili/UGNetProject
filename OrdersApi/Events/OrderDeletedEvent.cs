namespace OrdersApi.Events;

public class OrderDeletedEvent
{
    public Guid OrderId { get; set; }
    public DateTime OccurredAt { get; set; }
}
