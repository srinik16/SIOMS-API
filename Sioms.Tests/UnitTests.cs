using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SIOMS.Controllers;
using SIOMS.Data;
using SIOMS.Models;
using Xunit;

namespace Sioms.Tests
{
    public class UnitTests
    {
        private class FakeOrdersData : IOrdersData
        {
            public List<Customer> Customers { get; } = new();
            public List<Product> Products { get; } = new();
            public List<Order> Orders { get; } = new();

            public Task<Customer?> GetCustomerAsync(int id) => Task.FromResult(Customers.FirstOrDefault(c => c.CustomerId == id));
            public Task<Product?> GetProductAsync(int id) => Task.FromResult(Products.FirstOrDefault(p => p.ProductId == id));
            public Task<Order?> GetOrderWithItemsAsync(int id) => Task.FromResult(Orders.FirstOrDefault(o => o.OrderId == id));
            public Task<List<Order>> GetOrdersWithItemsAsync() => Task.FromResult(Orders.ToList());
            public void AddOrder(Order order)
            {
                if (order.OrderId == 0)
                {
                    order.OrderId = Orders.Count == 0 ? 1 : Orders.Max(o => o.OrderId) + 1;
                }
                Orders.Add(order);
            }
            public void RemoveOrderItems(IEnumerable<OrderItem> items)
            {
                foreach (var it in items.ToList())
                {
                    var owning = Orders.FirstOrDefault(o => o.Items.Any(x => x.OrderItemId == it.OrderItemId));
                    if (owning != null)
                    {
                        owning.Items.Remove(it);
                    }
                }
            }
            public void RemoveOrder(Order order) => Orders.Remove(order);
            public Task SaveChangesAsync() => Task.CompletedTask;
        }

        // Verifies that creating an order for an inactive customer returns BadRequest.
        [Fact]
        public async Task CreateOrder_ShouldReturnBadRequest_WhenCustomerInactive()
        {
            var data = new FakeOrdersData();
            var inactive = new Customer { CustomerId = 1, Name = "Inactive", IsActive = false };
            data.Customers.Add(inactive);
            var product = new Product { ProductId = 1, Name = "P1", Category = "Cat", UnitPrice = 10m, StockQuantity = 100, CreatedDate = DateTime.UtcNow };
            data.Products.Add(product);

            var controller = new OrdersController(data);
            var order = new Order
            {
                CustomerId = inactive.CustomerId,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.ProductId, Quantity = 1 } }
            };

            var result = await controller.Post(order);
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        // Verifies that creating an order with no items returns BadRequest.
        [Fact]
        public async Task CreateOrder_ShouldReturnBadRequest_WhenNoOrderItems()
        {
            var data = new FakeOrdersData();
            var active = new Customer { CustomerId = 1, Name = "Active", IsActive = true };
            data.Customers.Add(active);

            var controller = new OrdersController(data);
            var order = new Order { CustomerId = active.CustomerId, Status = OrderStatus.Pending, Items = new List<OrderItem>() };

            var result = await controller.Post(order);
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        // Verifies that a valid order creation returns Created result with correct total amount.
        [Fact]
        public async Task CreateOrder_ShouldReturnOk_WhenValid()
        {
            var data = new FakeOrdersData();
            var active = new Customer { CustomerId = 1, Name = "Active", IsActive = true };
            data.Customers.Add(active);
            var product = new Product { ProductId = 1, Name = "P2", Category = "Cat", UnitPrice = 5m, StockQuantity = 100, CreatedDate = DateTime.UtcNow };
            data.Products.Add(product);

            var controller = new OrdersController(data);
            var order = new Order
            {
                CustomerId = active.CustomerId,
                Status = OrderStatus.Pending,
                Items = new List<OrderItem> { new OrderItem { ProductId = product.ProductId, Quantity = 2 } }
            };

            var result = await controller.Post(order);
            var created = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returned = Assert.IsType<Order>(created.Value);
            Assert.Equal(10m, returned.TotalAmount);
        }

        // Verifies that attempting to delete a confirmed order returns BadRequest.
        [Fact]
        public async Task DeleteOrder_ShouldReturnBadRequest_WhenOrderIsConfirmed()
        {
            var data = new FakeOrdersData();
            var active = new Customer { CustomerId = 1, Name = "Active", IsActive = true };
            data.Customers.Add(active);
            var product = new Product { ProductId = 1, Name = "P3", Category = "Cat", UnitPrice = 5m, StockQuantity = 100, CreatedDate = DateTime.UtcNow };
            data.Products.Add(product);

            var order = new Order { OrderId = 1, CustomerId = active.CustomerId, Status = OrderStatus.Confirmed, OrderDate = DateTime.UtcNow };
            order.Items.Add(new OrderItem { OrderItemId = 1, ProductId = product.ProductId, Quantity = 1, UnitPrice = product.UnitPrice });
            data.Orders.Add(order);

            var controller = new OrdersController(data);
            var result = await controller.Delete(order.OrderId);
            Assert.IsType<BadRequestObjectResult>(result);
        }

        // Verifies that requesting a non-existing order id returns NotFound.
        [Fact]
        public async Task GetOrder_ShouldReturnNotFound_WhenIdInvalid()
        {
            var data = new FakeOrdersData();
            var controller = new OrdersController(data);
            var result = await controller.Get(999);
            Assert.IsType<NotFoundResult>(result.Result);
        }
    }
}