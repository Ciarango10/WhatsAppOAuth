namespace WhatsappOauth2._0.Models
{
    public class WhatsAppWebhookResponse
    {
        public string MessagingProduct { get; set; }
        public string Status { get; set; }
        public string To { get; set; }
        public string Id { get; set; }
        public DateTime Timestamp { get; set; }
        public string Error { get; set; }
    }
}
