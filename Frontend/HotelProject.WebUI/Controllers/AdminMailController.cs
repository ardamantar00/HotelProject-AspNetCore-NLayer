using HotelProject.WebUI.Dtos.SendMessageDto;
using HotelProject.WebUI.Models.Mail;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MimeKit;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HotelProject.WebUI.Controllers
{
    public class AdminMailController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminMailController(IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(AdminMailViewModel model)
        {
            var senderMail = _configuration["MailSettings:SenderMail"];
            var appPassword = _configuration["MailSettings:AppPassword"];

            if (string.IsNullOrWhiteSpace(senderMail) || string.IsNullOrWhiteSpace(appPassword))
            {
                TempData["MailError"] = "Mail ayarları (SenderMail / AppPassword) bulunamadı. Lütfen User Secrets dosyasını kontrol edin.";
                return View(model);
            }

            try
            {
                MimeMessage mimeMessage = new MimeMessage();

                MailboxAddress mailboxAddressFrom = new MailboxAddress("HotelierAdmin", senderMail);
                mimeMessage.From.Add(mailboxAddressFrom);

                MailboxAddress mailboxAddressTo = new MailboxAddress("User", model.ReceiverMail);
                mimeMessage.To.Add(mailboxAddressTo);

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = model.Body;
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                mimeMessage.Subject = model.Subject;

                using SmtpClient smtpClient = new SmtpClient();
                smtpClient.Connect("smtp.gmail.com", 587, false);
                smtpClient.Authenticate(senderMail, appPassword);
                smtpClient.Send(new SmtpSendRequest(mimeMessage));
                smtpClient.Disconnect(true);

                CreateSendMessageDto createSendMessageDto = new CreateSendMessageDto
                {
                    SenderName = "HotelierAdmin",
                    SenderMail = senderMail,
                    ReceiverName = model.Name ?? model.ReceiverMail,
                    ReceiverMail = model.ReceiverMail,
                    Title = model.Subject,
                    Content = model.Body,
                    Date = DateTime.Now
                };

                var httpClient = _httpClientFactory.CreateClient();
                var jsonData = JsonConvert.SerializeObject(createSendMessageDto);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var responseMessage = await httpClient.PostAsync("http://localhost:30373/api/SendMessage", content);

                if (responseMessage.IsSuccessStatusCode)
                {
                    TempData["MailSuccess"] = $"{model.ReceiverMail} adresine mail başarıyla gönderildi ve giden kutusuna kaydedildi.";
                }
                else
                {
                    TempData["MailError"] = "Mail gönderildi ancak giden kutusuna kaydedilemedi.";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["MailError"] = $"Mail gönderilirken hata oluştu: {ex.Message}";
                return View(model);
            }
        }
    }
}
