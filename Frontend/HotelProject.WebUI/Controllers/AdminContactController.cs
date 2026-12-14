using HotelProject.WebUI.Dtos.Contact;
using HotelProject.WebUI.Dtos.Room;
using HotelProject.WebUI.Dtos.SendMessageDto;
using HotelProject.WebUI.Models.Staff;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelProject.WebUI.Controllers
{
    public class AdminContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminContactController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Inbox()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("http://localhost:30373/api/Contact");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultContactDto>>(jsonData);
                return View(values ?? new List<ResultContactDto>());
            }
            return View(new List<ResultContactDto>());
        }
        public PartialViewResult SidebarAdminContactPartial()
        {
            return PartialView();
        }
        public PartialViewResult SidebarAdminContactCategoriesPartial()
        {
            return PartialView();
        }
        [HttpGet]
        public IActionResult AddSendMessage()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddSendMessage(CreateSendMessageDto model)
        {
            var client = _httpClientFactory.CreateClient();
            // C# nesnesini JSON formatına dönüştürüyoruz.
            var jsonData = JsonConvert.SerializeObject(model);
            // JSON verisini HTTP isteğine uygun hâle getiriyoruz.
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            // API'ye POST isteği gönderiyoruz.
            var responseMessage = await client.PostAsync("http://localhost:30373/api/Contact", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("SendMessage");
            }
            return View();
        }
    }
}
