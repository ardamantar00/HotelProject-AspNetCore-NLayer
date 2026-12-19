using HotelProject.WebUI.Dtos.Contact;
using HotelProject.WebUI.Dtos.SendMessageDto;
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

        private async Task LoadMessageCountsAsync()
        {
            var client = _httpClientFactory.CreateClient();

            try
            {
                var contactCountResponse = await client.GetAsync("http://localhost:30373/api/Contact/GetContactCount");
                if (contactCountResponse.IsSuccessStatusCode)
                {
                    ViewBag.ContactCount = await contactCountResponse.Content.ReadAsStringAsync();
                }
            }
            catch
            {
                ViewBag.ContactCount = 0;
            }

            try
            {
                var sendMessageCountResponse = await client.GetAsync("http://localhost:30373/api/SendMessage/GetSendMessageCount");
                if (sendMessageCountResponse.IsSuccessStatusCode)
                {
                    ViewBag.SendMessageCount = await sendMessageCountResponse.Content.ReadAsStringAsync();
                }
            }
            catch
            {
                ViewBag.SendMessageCount = 0;
            }
        }

        public async Task<IActionResult> Inbox()
        {
            await LoadMessageCountsAsync();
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

        public async Task<IActionResult> Sendbox()
        {
            await LoadMessageCountsAsync();
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("http://localhost:30373/api/SendMessage");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultSendMessageDto>>(jsonData);
                return View(values ?? new List<ResultSendMessageDto>());
            }
            return View(new List<ResultSendMessageDto>());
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
        public async Task<IActionResult> AddSendMessage()
        {
            await LoadMessageCountsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddSendMessage(CreateSendMessageDto model)
        {
            model.SenderMail = "admin@gmail.com";
            model.SenderName = "Admin";
            model.Date = DateTime.Now;

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(model);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("http://localhost:30373/api/SendMessage", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Sendbox");
            }
            await LoadMessageCountsAsync();
            return View(model);
        }

        public async Task<IActionResult> MessageDetailsByInbox(int id)
        {
            await LoadMessageCountsAsync();
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"http://localhost:30373/api/Contact/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<ResultContactDto>(jsonData);
                return View(value);
            }
            return RedirectToAction("Inbox");
        }

        public async Task<IActionResult> MessageDetailsBySendbox(int id)
        {
            await LoadMessageCountsAsync();
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"http://localhost:30373/api/SendMessage/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var value = JsonConvert.DeserializeObject<ResultSendMessageDto>(jsonData);
                return View(value);
            }
            return RedirectToAction("Sendbox");
        }

        public async Task<IActionResult> DeleteContact(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"http://localhost:30373/api/Contact/{id}");
            return RedirectToAction("Inbox");
        }

        public async Task<IActionResult> DeleteSendMessage(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync($"http://localhost:30373/api/SendMessage/{id}");
            return RedirectToAction("Sendbox");
        }
    }
}
