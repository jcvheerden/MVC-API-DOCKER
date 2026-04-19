using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(config["ApiSettings:BaseUrl"]!); 
        }

        // --- READ ---
        public async Task<IActionResult> Index()
        {
            var records = new List<ExchangeRecord>();
            ViewBag.Rates = "Loading rates...";

            try
            {
                var ratesResponse = await _httpClient.GetAsync("api/rates/latest");
                if (ratesResponse.IsSuccessStatusCode)
                {
                    ViewBag.Rates = await ratesResponse.Content.ReadAsStringAsync();
                }
                else
                {
                    ViewBag.Rates = $"API Error: {ratesResponse.StatusCode}";
                }

                var recordsResponse = await _httpClient.GetAsync("api/exchangerecords");
                if (recordsResponse.IsSuccessStatusCode)
                {
                    var result = await recordsResponse.Content.ReadFromJsonAsync<IEnumerable<ExchangeRecord>>();
                    if (result != null)
                    {
                        records = result.ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine($"Connection Exception: {ex.Message}");
            }

            return View(records);
        }

        // --- CREATE ---
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExchangeRecord record)
        {
            var response = await _httpClient.PostAsJsonAsync("api/exchangerecords", record);
            
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            
            ModelState.AddModelError(string.Empty, "Failed to save the record to the API.");
            return View(record);
        }

    

        // --- DELETE ---
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"api/exchangerecords/{id}");
            
            if (response.IsSuccessStatusCode)
            {
                var record = await response.Content.ReadFromJsonAsync<ExchangeRecord>();
                return View(record);
            }
            
            return RedirectToAction("Index");
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/exchangerecords/{id}");
            
            return RedirectToAction("Index");
        }
    }
}