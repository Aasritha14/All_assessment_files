using System.Linq;
using System.Web.Http;
using System.Collections.Generic;
using WebApi_.Models;

namespace WebApi_.Controllers
{

    [RoutePrefix("api/orders")]
    public class OrdersController : ApiController
    {
        
        [HttpGet, Route("by-employee/{employeeId:int}")]
        public IHttpActionResult GetByEmployee(int employeeId)
        {
            using (var db = new Northwind_dbEntities1())
            {
                
                var data = db.Orders
                             .Where(o => o.EmployeeID == employeeId)
                             .Select(o => new OrderDTO
                             {
                                 OrderID = o.OrderID,
                                 CustomerID = o.CustomerID,
                                 EmployeeID = o.EmployeeID ?? 0,
                                 OrderDate = o.OrderDate,
                                 ShipCity = o.ShipCity,
                                 ShipCountry = o.ShipCountry
                             })
                             .ToList();

                if (data.Count == 0)
                    return NotFound();

                return Ok(data);
            }
        }

    }
}