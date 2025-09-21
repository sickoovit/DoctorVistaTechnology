namespace Shared.Entities;

using System.Text.RegularExpressions;

public record PhoneNumber
{
    public string Value { get; }
    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Phone cannot be empty");
        if (!Regex.IsMatch(value, @"^\+\d{10,15}$"))
            throw new ArgumentException("Phone must be in international format (+...)");
        Value = value;
    }
    public override string ToString() => Value;
}