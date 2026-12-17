namespace PaymentTerminal.Models;

public sealed record CardInfo(long Id, string Number, string FirstName, string LastName, decimal Balance, bool IsActive)
{
    public string MaskedNumber => Number.Length >= 4 ? "•••• •••• •••• " + Number[^4..] : "••••";
    public string MaskedName => FirstName + " " + (LastName.Length > 1 ? LastName[0] + new string('*', Math.Max(1, LastName.Length - 2)) + LastName[^1] : "*");
}

public sealed record ServiceInfo(long Id, string Name, string Category, string Type, decimal CommissionRate, decimal FixedCommission);
public sealed record ReceiptInfo(string Reference, string Service, decimal Amount, decimal Commission, decimal Total, string Target, DateTime CreatedAt);
