using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
namespace E_LEARNP.Models
{
    public class WhatsAppService
    {
        private readonly HttpClient _http;

        public WhatsAppService(HttpClient http)
        {
            _http = http;
        }

        public async Task SendMessage(string token, string phoneNumberId, string to, string message)
        {
            var url = $"https://graph.facebook.com/v22.0/{phoneNumberId}/messages";

            var payload = new
            {
                messaging_product = "whatsapp",
                to = to,
                type = "text",
                text = new { body = message }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            req.Content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            await _http.SendAsync(req);
        }



    }
}
