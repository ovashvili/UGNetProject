namespace OrdersApi.Events
{
    public class OrderCreatedEvent
    {
        public Guid OrderId { get; set; }
        public int CustomerId { get; set; }
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime OccurredAt { get; set; }
    }
}
