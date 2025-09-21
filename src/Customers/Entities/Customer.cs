namespace Customers.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public PhoneNumber Phone { get; private set; }

    public bool HasOptedInForWhatsApp { get; private set; }
    public RewardPoints RewardBalance { get; private set; }

    protected Customer() { } // for EF / serialization

    public Customer(string name, PhoneNumber phone)
    {
        Id = Guid.NewGuid();
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Phone = phone ?? throw new ArgumentNullException(nameof(phone));
        HasOptedInForWhatsApp = false;
        RewardBalance = new RewardPoints(0);
    }

    public void OptInWhatsApp() => HasOptedInForWhatsApp = true;
    public void OptOutWhatsApp() => HasOptedInForWhatsApp = false;

    public void AddPoints(int points) => RewardBalance = RewardBalance.Add(points);
    public void RedeemPoints(int points) => RewardBalance = RewardBalance.Subtract(points);
}
