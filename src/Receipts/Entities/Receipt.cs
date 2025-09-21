namespace Receipts.Entities;

public class Receipt
{
    public Guid ReceiptId;
    public Guid CustomerId;
    public DateTime RecieveDate;
    public string? DeviceType;
    public List<string>? Accessories;
    public string? Requirements;
    public string? Notes;
    public Guid EmployeeId;
}
