using MVC_Contact_Asgn.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Data.Entity;

namespace MVC_Contact_Asgn.Repository
{
    public class ContactRepository : IContactRepository
    {
        ContactContext db = new ContactContext();

        public async Task<List<Contact>> GetAllAsync()
        {
            return await db.contacts.ToListAsync();
        }

        public async Task CreateAsync(Contact contact)
        {
            db.contacts.Add(contact);
            await db.SaveChangesAsync();
        }

        public async Task DeleteAsync(long id)
        {
            var contact = await db.contacts.FindAsync(id);
            if (contact != null)
            {
                db.contacts.Remove(contact);
                await db.SaveChangesAsync();
            }
        }
    }
}