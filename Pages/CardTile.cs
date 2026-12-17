using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class CardTile : UserControl
{
    public CardTile() => InitializeComponent();
    public event Action? ToggleRequested;
    public void Bind(Card card)
    {
        number.Text = card.Number[..4] + "  ••••  ••••  " + card.Number[^4..];
        balance.Text = $"{card.Balance:0.00} AZN";
        expiry.Text = card.Expires.ToString("MM/yyyy");
        status.Text = card.Active ? "Aktiv" : "Deaktiv";
        status.ForeColor = card.Active ? Color.FromArgb(127,227,218) : Color.FromArgb(245,184,191);
    }
    private void Toggle_Click(object? sender, EventArgs e) => ToggleRequested?.Invoke();
}
