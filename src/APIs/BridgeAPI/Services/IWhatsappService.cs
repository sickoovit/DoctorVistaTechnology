namespace BridgeAPI.Services;

using System.Net.Http.Headers;
using System.Text;

public interface IWhatsAppService
{
    Task<SendResult> SendTemplateAsync(WhatsAppTemplateDto template);
}

public class SendResult
{
    public bool Success { get; set; }
    public string? MessageId { get; set; }
    public string? Error { get; set; }
}
