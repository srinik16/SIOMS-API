using Microsoft.EntityFrameworkCore;
using SIOMS.Models;

namespace SIOMS.Data
{
    public class OrdersEfData : IOrdersData
    {
        private readonly SiomsDbContext _db;
        public OrdersEfData(SiomsDbContext db) => _db = db;

        public Task<Customer?> GetCustomerAsync(int id) => _db.Customers.FindAsync(id).AsTask();
        public Task<Product?> GetProductAsync(int id) => _db.Products.FindAsync(id).AsTask();
        public Task<Order?> GetOrderWithItemsAsync(int id) => _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.OrderId == id);
        public Task<List<Order>> GetOrdersWithItemsAsync() => _db.Orders.Include(o => o.Items).ToListAsync();
        public void AddOrder(Order order) => _db.Orders.Add(order);
        public void RemoveOrderItems(IEnumerable<OrderItem> items) => _db.OrderItems.RemoveRange(items);
        public void RemoveOrder(Order order) => _db.Orders.Remove(order);
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
