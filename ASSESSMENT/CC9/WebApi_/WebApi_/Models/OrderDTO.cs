using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace WebApi_.Models
{
    public class OrderDTO
    {
        public int OrderID { get; set; }
        public string CustomerID { get; set; }
        public int EmployeeID { get; set; }
        public System.DateTime? OrderDate { get; set; }
        public string ShipCity { get; set; }
        public string ShipCountry { get; set; }

    }
}