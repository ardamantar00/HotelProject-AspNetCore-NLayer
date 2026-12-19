using HotelProject.WebUI.Dtos.NewsletterDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelProject.WebUI.Controllers
{
    [AllowAnonymous]
    public class DefaultController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public DefaultController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public PartialViewResult _NewsletterPartial()
        {
            return PartialView();
        }
        [HttpPost]
        public async Task<IActionResult> _NewsletterPartial(CreateNewsletterDto createNewsletterDto)
        {
            if (!ModelState.IsValid) return PartialView();
            var jsonData = JsonConvert.SerializeObject(createNewsletterDto);
            StringContent content = new StringContent(jsonData,Encoding.UTF8,"application/json");
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.PostAsync("http://localhost:30373/api/Subscribe", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
    }
}
