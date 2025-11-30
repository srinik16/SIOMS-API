namespace SIOMS.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        // Matches database column `UnitPrice`
        public decimal UnitPrice { get; set; }
        public string? Category { get; set; }
        public int StockQuantity { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
