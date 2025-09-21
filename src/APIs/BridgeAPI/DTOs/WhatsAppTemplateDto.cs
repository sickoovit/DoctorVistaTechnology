namespace BridgeAPI.DTOs;
public class WhatsAppTemplateDto
{
    public string Phone { get; set; } = default!;
    public string TemplateName { get; set; } = default!;
    public string[] Params { get; set; } = Array.Empty<string>();
}