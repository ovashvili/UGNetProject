namespace OrdersApi.Models.Entities
{
    public class Order
    {
        public Guid Id { get; set; }
        public int CustomerId { get; set; }
        public string Product { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedAt {  get; set; }
    }
}
