using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;


namespace MVC_DBFirst.Controllers
{
    public class CustomerOrderController : Controller
    {
        Northwind_dbEntities db = new Northwind_dbEntities();

        public ActionResult CustomersInGermany()
        {
            var customers = db.Customers
                              .Where(c => c.Country == "Germany")
                              .OrderBy(c => c.CompanyName)
                              .ToList();

            return View(customers);
        }


        public ActionResult CustomerByOrder()
        {
            var order = db.Orders
                          .Include(o => o.Customer)
                          .FirstOrDefault(o => o.OrderID == 10248);

            return View(order);
        }



    }
}