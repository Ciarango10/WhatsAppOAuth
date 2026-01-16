using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using WhatsappOauth2._0.Models;

public class WhatsAppController : Controller
{
    private static readonly string accessToken = "EAAQuY6iBW70BO4fc2u3ZC58gDVhNg9d8xJzhCP4BIw6EYe08fqZBmxI3ZCSyfBFUUorvxhIpSyrDZBoXCzxKyF5HvvyYzfIe91ZCsAVZA2WDWnHvPZAQ6folpnkTvI4gfHGBqwLsBm9yLZATrKGk4XdBuACvipPksBnx2qMcgniGsc44v5xgZA432cK9XAgD3vdPGKI4wWl4Owei8Y0eSg58hfPzOfOwSrZAcm1trxJf0ABrdG";
    private static readonly string phoneNumberId = "522719240935294";
    private static readonly string apiUrl = $"https://graph.facebook.com/v22.0/{phoneNumberId}/messages";

    public IActionResult SendMessage()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> SendMessage(WhatsAppMessage message)
    {
        string templateName = "hello_world";
        using (HttpClient client = new HttpClient())
        {
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
            var messageData = new
            {
                messaging_product = "whatsapp",
                to = message.PhoneNumber,
                type = "template",
                template = new { name = templateName, language = new { code = "en_US" } }
            };

            string json = JsonConvert.SerializeObject(messageData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await client.PostAsync(apiUrl, content);

            ViewBag.Status = response.IsSuccessStatusCode ? "✅ Mensaje enviado con éxito" : "❌ Error al enviar mensaje";
        }

        return View();
    }
}