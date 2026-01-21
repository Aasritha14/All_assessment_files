using System.Linq;
using System.Web.Http;
using WebApi_.Models;

namespace WebApi_.Controllers
{
    [RoutePrefix("api/customers")]
    public class CustomersController : ApiController
    {
        
        [HttpGet, Route("by-country/{country}")]
        public IHttpActionResult GetByCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country))
                return BadRequest("Country is required.");

            using (var db = new Northwind_dbEntities1())
            {
                
                var customers = db.GetCustomersByCountry(country).ToList();

                if (customers == null || customers.Count == 0)
                    return NotFound();

                return Ok(customers);
            }
        }

    }
}