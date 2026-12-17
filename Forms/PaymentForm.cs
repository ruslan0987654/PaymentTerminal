using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Forms;

public partial class PaymentForm : Form
{
    private User? user;
    private Service? service;
    private bool top;
    private readonly string reference = "PT-" + Guid.NewGuid().ToString("N");
    public ReceiptInfo? Receipt { get; private set; }

    public PaymentForm() => InitializeComponent();

    public PaymentForm(User user, Service service) : this()
    {
        this.user = user;
        this.service = service;
        top = service.Type == "CARD_TOPUP";
        Text = "PayPoint — " + service.Name;
        heading.Text = service.Name;
        foreach (var card in TerminalRepository.Cards(user)) cardBox.Items.Add(card);
        if (cardBox.Items.Count > 0) cardBox.SelectedIndex = 0;
        else summary.Text = "Ödəniş etmək üçün əvvəlcə test kartı əlavə edin.";
        destinationPanel.Visible = !top;
        methodPanel.Visible = top;
        if (top && methodBox.Items.Count > 0) methodBox.SelectedIndex = 0;
        if (service.Type == "CARD_TRANSFER") targetLabel.Text = "Qəbul edən test kartı";
    }

    private bool TryAmount(out decimal amount) =>
        decimal.TryParse(amountBox.Text.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint,
            System.Globalization.CultureInfo.InvariantCulture, out amount) && amount > 0;

    private decimal Fee(decimal amount) => service is null || top || service.Type == "CARD_TRANSFER" ? 0 :
        decimal.Round(amount * service.Rate + service.Fixed, 2, MidpointRounding.AwayFromZero);

    private void Amount_Changed(object? sender, EventArgs e)
    {
        if (feeLabel == null || totalLabel == null) return;
        // Only preview valid bounded amounts; repository remains authoritative.
        decimal amount = TryAmount(out var value) && value <= 100000 ? value : 0;
        decimal fee = amount > 0 ? Fee(amount) : 0;
        feeLabel.Text = $"Komissiya: {fee:0.00} AZN";
        totalLabel.Text = $"Cəmi: {amount + fee:0.00} AZN";
    }

    private void Lookup_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        if (service is null) return;
        lookupResult.Text = TerminalRepository.Lookup(service, targetBox.Text.Trim());
    });

    private void Submit_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        if (service is null || user is null || Receipt is not null) return;
        if (cardBox.SelectedItem is not Card card || !TryAmount(out var amount))
            throw new InvalidOperationException("Kart və məbləği yoxlayın.");
        if (amount > 100000 || decimal.Round(amount, 2) != amount)
            throw new InvalidOperationException("Məbləğ düzgün deyil.");
        string dest = top ? "" : targetBox.Text.Trim();
        string info = top ? card.ToString() : TerminalRepository.Lookup(service, dest);
        decimal fee = Fee(amount);
        if (MessageBox.Show($"{info}\nMəbləğ: {amount:0.00}\nKomissiya: {fee:0.00}\nCəmi: {amount + fee:0.00} AZN",
            "Təsdiq", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
        Receipt = TerminalRepository.Pay(user, card, service, dest, amount, top ? methodBox.Text : "Kart", reference);
        DialogResult = DialogResult.OK;
        Close();
    });

    private void Cancel_Click(object? sender, EventArgs e) => Close();

    private void Dialog_Shown(object? sender, EventArgs e) => Ui.FitToWorkingArea(this);
}
