namespace SIOMS.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        // Reference to an existing product in the Products table
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // Navigation (optional)
        public Order? Order { get; set; }

        // Navigation to product
        public Product? Product { get; set; }
    }
}
