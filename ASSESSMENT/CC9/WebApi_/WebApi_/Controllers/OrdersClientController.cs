using Newtonsoft.Json;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using WebApi_.Models;


namespace WebApi_.Controllers
{
    public class OrdersClientController : Controller
    {
        public async Task<ActionResult> Index()
        {
            var model = new List<OrderDTO>();

            var baseUrl = Request.Url.GetLeftPart(System.UriPartial.Authority);
            var apiUrl = $"{baseUrl}/api/orders/by-employee/5";

            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiUrl);
                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = $"API call failed: {(int)response.StatusCode} {response.ReasonPhrase}";
                    return View(model);
                }

                var json = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<List<OrderDTO>>(json);
            }

            return View(model);
        }
    }

}