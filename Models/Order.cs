using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOMS.Models
{
    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public List<OrderItem> Items { get; set; } = new();

        // Navigation property is optional but helpful in EF queries
        public Customer? Customer { get; set; }
    }
}
