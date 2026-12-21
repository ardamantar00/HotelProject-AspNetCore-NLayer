using HotelProject.WebUI.Dtos.Contact;
using HotelProject.WebUI.Dtos.MessageCategoryDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelProject.WebUI.Controllers
{
    [AllowAnonymous]
    public class ContactController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ContactController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task LoadCategoriesAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("http://localhost:30373/api/MessageCategory");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMessageCategoryDto>>(jsonData) ?? new List<ResultMessageCategoryDto>();

                ViewBag.Categories = values.Select(x => new SelectListItem
                {
                    Text = x.MessageCategoryName,
                    Value = x.MessageCategoryID.ToString()
                }).ToList();
            }
            else
            {
                ViewBag.Categories = new List<SelectListItem>();
            }
        }

        public async Task<IActionResult> Index()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpGet]
        public PartialViewResult SendMessage()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(CreateContactDto createContactDto)
        {
            createContactDto.Date = DateTime.Parse(DateTime.Now.ToShortDateString());
            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync();
                return View("Index", createContactDto);
            }

            var jsonData = JsonConvert.SerializeObject(createContactDto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.PostAsync("http://localhost:30373/api/Contact", content);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            await LoadCategoriesAsync();
            return View("Index", createContactDto);
        }
    }
}
