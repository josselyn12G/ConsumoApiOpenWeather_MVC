using ConsumoApiOpenWeather_MVC.Models;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ConsumoApiOpenWeather_MVC.Controllers
{
    public class WeatherController : Controller
    {
        // 👉 Tu API Key
        private readonly string apiKey = "b99e86624b508ee95ffe85c19500227b";
        private readonly string baseUrl = "https://api.openweathermap.org/data/2.5/weather";

        public async Task<ActionResult> Index(string city = "Quito")
        {
            WeatherResponse weatherData = null;

            try
            {
                // Forzar TLS 1.2 (a veces necesario en .NET Framework)
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                using (var client = new HttpClient())
                {
                    string url = $"{baseUrl}?q={city}&appid={apiKey}&units=metric&lang=es";

                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        weatherData = JsonConvert.DeserializeObject<WeatherResponse>(json);
                    }
                    else
                    {
                        ViewBag.Error = $"Error {(int)response.StatusCode} - {response.ReasonPhrase}";
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al consumir la API: " + ex.Message;
            }

            ViewBag.City = city;
            return View(weatherData);
        }
    }
}
