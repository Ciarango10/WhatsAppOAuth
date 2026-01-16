using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.IO;
using System.Threading.Tasks;
using WhatsappOauth2._0.Models;

[Route("api/webhook")]
[ApiController]
public class WebhookController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> ReceiveWebhook()
    {
        // Leer el cuerpo de la solicitud (Webhook de WhatsApp)
        using (var reader = new StreamReader(Request.Body))
        {
            var body = await reader.ReadToEndAsync();

            Console.WriteLine($"Received Webhook: {body}");

            // Procesar la respuesta según tus necesidades
            // Por ejemplo, si es una notificación de entrega, leer el estado de entrega
            var webhookData = JsonConvert.DeserializeObject<WhatsAppWebhookResponse>(body);

            // Aquí se puede agregar lógica para manejar las respuestas, por ejemplo:
            if (webhookData?.Status == "delivered")
            {
                // Mensaje entregado
                Console.WriteLine("El mensaje fue entregado correctamente.");
            }
            else if (webhookData?.Status == "read")
            {
                // Mensaje leído
                Console.WriteLine("El mensaje fue leído.");
            }

            return Ok();
        }
    }
}