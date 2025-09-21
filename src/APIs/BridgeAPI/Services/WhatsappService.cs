namespace BridgeAPI.Services;

using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class WhatsAppService : IWhatsAppService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    private readonly ILogger<WhatsAppService> _log;
    private readonly string _endpoint;
    private readonly string _token;

    public WhatsAppService(HttpClient http, IConfiguration config, ILogger<WhatsAppService> log)
    {
        _http = http;
        _config = config;
        _log = log;
        _endpoint = _config["WhatsApp:Endpoint"] ?? throw new Exception("missing endpoint");
        _token = _config["WhatsApp:Token"] ?? throw new Exception("missing token");
    }

    public async Task<SendResult> SendTemplateAsync(WhatsAppTemplateDto template)
    {
        // Minimal payload for Meta Cloud; adjust to Twilio if using Twilio.
        var payload = new
        {
            messaging_product = "whatsapp",
            to = template.Phone,
            type = "template",
            template = new
            {
                name = template.TemplateName,
                language = new { code = "en_US" },
                components = new[] {
                    new {
                        type = "body",
                        parameters = template.Params.Select(p => new { type = "text", text = p }).ToArray()
                    }
                }
            }
        };

        var req = new HttpRequestMessage(HttpMethod.Post, _endpoint)
        {
            Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);

        try
        {
            var res = await _http.SendAsync(req);
            var body = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode) return new SendResult { Success = false, Error = body };

            // parse response to get message id if available
            var json = JObject.Parse(body);
            var id = json["messages"]?.First?["id"]?.ToString();
            return new SendResult { Success = true, MessageId = id };
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "WhatsApp send exception");
            return new SendResult { Success = false, Error = ex.Message };
        }
    }
}
