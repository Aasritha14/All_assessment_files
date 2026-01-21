using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using WebApi_CC9.Models;


namespace WebApi_CC9.Controllers
{
   
    [RoutePrefix("api/countries")]
    public class CountryController : ApiController
    {
        
        private static readonly List<Country> countries = new List<Country>
        {
            new Country { ID = 1, CountryName = "South Korea", Capital = "Seoul " },
            new Country { ID = 2, CountryName = "USA", Capital = "Washington, D.C." }
        };

        
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(countries);
        }

        
        [HttpGet]
        [Route("{id:int}", Name = "GetCountryById")]
        public IHttpActionResult GetById(int id)
        {
            var country = countries.FirstOrDefault(c => c.ID == id);
            if (country == null) return NotFound();
            return Ok(country);
        }

     
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] Country country)
        {
            if (country == null)
                return BadRequest("Request body is missing.");

            if (string.IsNullOrWhiteSpace(country.CountryName) ||
                string.IsNullOrWhiteSpace(country.Capital))
                return BadRequest("CountryName and Capital are required.");

           
            country.ID = countries.Count == 0 ? 1 : countries.Max(c => c.ID) + 1;
            countries.Add(country);

            
            return CreatedAtRoute("GetCountryById", new { id = country.ID }, country);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] Country updated)
        {
            if (updated == null)
                return BadRequest("Request body is missing.");

            var existing = countries.FirstOrDefault(c => c.ID == id);
            if (existing == null) return NotFound();

            if (string.IsNullOrWhiteSpace(updated.CountryName) ||
                string.IsNullOrWhiteSpace(updated.Capital))
                return BadRequest("CountryName and Capital are required.");

            existing.CountryName = updated.CountryName;
            existing.Capital = updated.Capital;

            return Ok(existing);
        }

        
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var existing = countries.FirstOrDefault(c => c.ID == id);
            if (existing == null) return NotFound();

            countries.Remove(existing);
            return StatusCode(System.Net.HttpStatusCode.NoContent); 
        }
    }
}
