using Microsoft.AspNetCore.Mvc;
using SIOMS.Data;
using SIOMS.Models;

namespace SIOMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrdersData _data;

        public OrdersController(IOrdersData data)
        {
            _data = data;
        }

        // GET api/orders
        // Returns all orders
        // Sample response: [ { "orderId":1, "customerId":1, "orderDate":"2025-01-01T00:00:00Z", "totalAmount":100.0, "status":"Pending", "items":[ ... ] } ]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> Get()
        {
            var orders = await _data.GetOrdersWithItemsAsync();
            return Ok(orders);
        }

        // GET api/orders/{id}
        // Returns an order by id
        // Sample response:
        // {
        //   "orderId": 1,
        //   "customerId": 1,
        //   "orderDate": "2025-01-01T00:00:00Z",
        //   "totalAmount": 100.0,
        //   "status": "Pending",
        //   "items": [
        //     { "orderItemId": 1, "orderId":1, "productId":1, "quantity":2, "unitPrice":25.0 }
        //   ]
        // }
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> Get(int id)
        {
            var o = await _data.GetOrderWithItemsAsync(id);
            if (o == null) return NotFound();
            return Ok(o);
        }

        // POST api/orders
        // Creates a new order with business validations and total calculation
        // Sample request payload:
        // {
        //   "customerId": 1,
        //   "status": "Pending",
        //   "items": [
        //     { "productId": 1, "quantity": 2 }
        //   ]
        // }
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] Order order)
        {
            // Validation: customer must exist and be active
            var customer = await _data.GetCustomerAsync(order.CustomerId);
            if (customer == null) return BadRequest("Customer not found");
            if (!customer.IsActive) return BadRequest("Customer is not active");

            // Validation: must have at least one order item
            if (order.Items == null || !order.Items.Any()) return BadRequest("Order must contain at least one item");

            // Validation: quantities must be > 0
            if (order.Items.Any(i => i.Quantity <= 0)) return BadRequest("All order item quantities must be greater than zero");

            // Resolve products and set pricing
            foreach (var item in order.Items)
            {
                if (item.ProductId <= 0) return BadRequest("Each order item must include a valid ProductId");

                var product = await _data.GetProductAsync(item.ProductId);
                if (product == null) return BadRequest($"Product not found for ProductId {item.ProductId}");

                item.UnitPrice = product.UnitPrice;
            }

            // Validation: status must be valid
            if (!Enum.IsDefined(typeof(OrderStatus), order.Status)) return BadRequest("Invalid order status");

            // Auto-calculate total amount
            order.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
            order.OrderDate = DateTime.UtcNow;

            // Attach items and save
            _data.AddOrder(order);
            await _data.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = order.OrderId }, order);
        }

        // PUT api/orders/{id}
        // Updates an existing order. Validates similar rules as creation.
        // Sample request payload: (same as POST but can include updated items/status)
        // {
        //   "customerId": 1,
        //   "status": "Confirmed",
        //   "items": [
        //     { "orderItemId": 1, "productId": 1, "quantity": 3 }
        //   ]
        // }
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Order order)
        {
            var existing = await _data.GetOrderWithItemsAsync(id);
            if (existing == null) return NotFound();

            // If trying to change status ensure it's valid
            if (!Enum.IsDefined(typeof(OrderStatus), order.Status)) return BadRequest("Invalid order status");

            // If customer changed, validate customer exists and active
            var customer = await _data.GetCustomerAsync(order.CustomerId);
            if (customer == null) return BadRequest("Customer not found");
            if (!customer.IsActive) return BadRequest("Customer is not active");

            // Validation: must have at least one order item
            if (order.Items == null || !order.Items.Any()) return BadRequest("Order must contain at least one item");

            // Validation: quantities must be > 0
            if (order.Items.Any(i => i.Quantity <= 0)) return BadRequest("All order item quantities must be greater than zero");

            // Resolve products and set pricing
            foreach (var item in order.Items)
            {
                if (item.ProductId <= 0) return BadRequest("Each order item must include a valid ProductId");
                var product = await _data.GetProductAsync(item.ProductId);
                if (product == null) return BadRequest($"Product not found for ProductId {item.ProductId}");
                item.UnitPrice = product.UnitPrice;
            }

            // Recalculate total
            existing.TotalAmount = order.Items.Sum(i => i.Quantity * i.UnitPrice);
            existing.Status = order.Status;
            existing.OrderDate = order.OrderDate;
            existing.CustomerId = order.CustomerId;

            // Replace items: remove existing then attach new
            _data.RemoveOrderItems(existing.Items);
            existing.Items = new List<OrderItem>();
            foreach (var it in order.Items)
            {
                it.OrderId = existing.OrderId;
                existing.Items.Add(it);
            }

            await _data.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/orders/{id}
        // Deletes an order unless it is Confirmed.
        // No payload. Returns 204 on success.
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existing = await _data.GetOrderWithItemsAsync(id);
            if (existing == null) return NotFound();
            if (existing.Status == OrderStatus.Confirmed) return BadRequest("Cannot delete confirmed order");

            _data.RemoveOrder(existing);
            await _data.SaveChangesAsync();
            return NoContent();
        }
    }
}
