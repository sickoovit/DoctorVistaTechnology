namespace BridgeAPI.Controllers;

using BridgeAPI.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class WhatsAppController : ControllerBase
{
    private readonly ICustomerRepository _customers;
    private readonly IWhatsAppService _whatsApp;
    private readonly ILogger<WhatsAppController> _log;

    public WhatsAppController(ICustomerRepository customers, IWhatsAppService whatsApp, ILogger<WhatsAppController> log)
    {
        _customers = customers;
        _whatsApp = whatsApp;
        _log = log;
    }

    [HttpPost("send-cashback")]
    public async Task<IActionResult> SendCashback([FromBody] SendCashbackDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var customer = await _customers.GetByIdAsync(dto.CustomerId);
        if (customer == null) return NotFound("customer");

        if (!customer.HasOptedInForWhatsApp) return BadRequest("customer not opted-in");

        var template = new WhatsAppTemplateDto
        {
            Phone = customer.Phone,
            TemplateName = "cashback_notification",
            Params = new[] { customer.Name, dto.Item, dto.Price.ToString("0.##"), dto.PointsEarned.ToString(), dto.Balance.ToString("0.##") }
        };

        var result = await _whatsApp.SendTemplateAsync(template);

        if (!result.Success)
        {
            _log.LogWarning("WhatsApp send failed for {CustomerId}: {Error}", customer.Id, result.Error);
            return StatusCode(502, result.Error);
        }

        // optionally: record notification in domain repo
        await _customers.RecordNotificationAsync(customer.Id, "cashback", DateTime.UtcNow);

        return Ok(new { sent = true, messageId = result.MessageId });
    }
}
