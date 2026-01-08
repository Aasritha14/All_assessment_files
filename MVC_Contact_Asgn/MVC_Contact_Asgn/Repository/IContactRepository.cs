using MVC_Contact_Asgn.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MVC_Contact_Asgn.Repository
{
   
        public interface IContactRepository
        {
            Task<List<Contact>> GetAllAsync();
            Task CreateAsync(Contact contact);
            Task DeleteAsync(long id);
        }
 }

