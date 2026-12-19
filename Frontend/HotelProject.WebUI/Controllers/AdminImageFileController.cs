using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace HotelProject.WebUI.Controllers
{
    public class AdminImageFileController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminImageFileController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ImageError"] = "Lütfen yüklemek için bir resim seçiniz.";
                return View();
            }

            using var stream = new MemoryStream();
            await file.CopyToAsync(stream);
            var bytes = stream.ToArray();

            ByteArrayContent byteArrayContent = new ByteArrayContent(bytes);
            byteArrayContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
            multipartFormDataContent.Add(byteArrayContent, "file", file.FileName);

            var httpClient = _httpClientFactory.CreateClient();
            var responseMessage = await httpClient.PostAsync("http://localhost:30373/api/FileImage", multipartFormDataContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                TempData["ImageSuccess"] = $"\"{file.FileName}\" resmi başarıyla yüklendi.";
            }
            else
            {
                TempData["ImageError"] = "Resim yüklenirken bir hata oluştu.";
            }

            return RedirectToAction("Index");
        }
    }
}
