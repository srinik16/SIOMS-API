using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SIOMS.Data;
using SIOMS.Models;

namespace SIOMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly SiomsDbContext _db;

        public CustomersController(SiomsDbContext db)
        {
            _db = db;
        }

        // GET api/customers
        // Returns all customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> Get()
        {
            return Ok(await _db.Customers.ToListAsync());
        }

        // GET api/customers/{id}
        // Returns a single customer by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> Get(int id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        // POST api/customers
        // Creates a new customer
        // Sample request payload:
        // {
        //   "name": "Acme Corp",
        //   "email": "contact@acme.com",
        //   "phone": "+1234567890",
        //   "isActive": true
        // }
        [HttpPost]
        public async Task<ActionResult<Customer>> Post([FromBody] Customer customer)
        {
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = customer.CustomerId }, customer);
        }

        // PUT api/customers/{id}
        // Updates existing customer
        // Sample request payload (same shape as POST):
        // {
        //   "name": "Acme Corporation",
        //   "email": "info@acme.com",
        //   "phone": "+1987654321",
        //   "isActive": false
        // }
        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Customer customer)
        {
            var exists = await _db.Customers.AnyAsync(c => c.CustomerId == id);
            if (!exists) return NotFound();
            customer.CustomerId = id;
            _db.Entry(customer).State = EntityState.Modified;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE api/customers/{id}
        // Deletes a customer
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var c = await _db.Customers.FindAsync(id);
            if (c == null) return NotFound();
            _db.Customers.Remove(c);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
