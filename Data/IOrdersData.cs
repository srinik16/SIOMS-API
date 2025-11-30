using SIOMS.Models;

namespace SIOMS.Data
{
    public interface IOrdersData
    {
        Task<Customer?> GetCustomerAsync(int id);
        Task<Product?> GetProductAsync(int id);
        Task<Order?> GetOrderWithItemsAsync(int id);
        Task<List<Order>> GetOrdersWithItemsAsync();
        void AddOrder(Order order);
        void RemoveOrderItems(IEnumerable<OrderItem> items);
        void RemoveOrder(Order order);
        Task SaveChangesAsync();
    }
}
