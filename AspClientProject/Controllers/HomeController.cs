using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;
using AspClientProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspClientProject.Controllers
{
    public class HomeController : Controller
    {


        public async Task<IActionResult> Index()
        {
            var products = new List<ProductDto>();

            using var httpClient = new HttpClient();

            try
            {
                var response = await httpClient.GetAsync("https://localhost:7174/api/products");

                if (response.IsSuccessStatusCode)
                {
                    var apiResponse = await response.Content.ReadAsStringAsync();

                    if (!string.IsNullOrWhiteSpace(apiResponse))
                    {
                        products = JsonSerializer.Deserialize<List<ProductDto>>(apiResponse,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<ProductDto>();
                    }
                    else
                    {
                        Console.WriteLine("API boþ yanýt döndü.");
                    }
                }
                else
                {
                    Console.WriteLine($"API yanýtý baþarýsýz: {response.StatusCode}");
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"API baðlantý hatasý: {ex.Message}");
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"JSON çözümleme hatasý: {ex.Message}");
            }

            return View(products);



        }
    }
}
