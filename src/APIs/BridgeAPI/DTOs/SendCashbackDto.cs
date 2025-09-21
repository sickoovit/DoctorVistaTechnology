namespace BridgeAPI.DTOs;

using System.ComponentModel.DataAnnotations;

public class SendCashbackDto
{
    [Required] public Guid CustomerId { get; set; }
    [Required] public string Item { get; set; }
    [Required] public double Price { get; set; }
    public int PointsEarned { get; set; } // compute in domain or here
    public double Balance { get; set; }    // customer's cashback balance
}