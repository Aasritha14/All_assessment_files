using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MVC_Contact_Asgn.Models
{
    public class ContactContext : DbContext
    {
        public ContactContext() : base("name=contactstr") { }
        public DbSet<Contact> contacts { get; set; }
        public object Contacts { get; internal set; }
    }
}