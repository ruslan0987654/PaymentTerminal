using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Forms;

public partial class ReceiptForm : Form
{
    private ReceiptInfo? receipt;
    public ReceiptForm() => InitializeComponent();
    public ReceiptForm(ReceiptInfo receipt) : this()
    {
        this.receipt = receipt;
        serviceValue.Text = receipt.Service;
        referenceValue.Text = receipt.Reference;
        dateValue.Text = receipt.CreatedAt.ToString("dd.MM.yyyy HH:mm:ss");
        targetValue.Text = receipt.Target;
        amountValue.Text = $"{receipt.Amount:0.00} AZN";
        feeValue.Text = $"{receipt.Commission:0.00} AZN";
        totalValue.Text = $"{receipt.Total:0.00} AZN";
    }
    private void Close_Click(object? sender, EventArgs e) => Close();

    private void Print_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        if (receipt is null) return;
        string[] lines = { "PAYPOINT — ÖDƏNİŞ TERMİNALı", "------------------------------------------",
            "Əməliyyat: " + receipt.Service, "Referans: " + receipt.Reference,
            "Tarix: " + dateValue.Text, "Təyinat: " + receipt.Target,
            "Məbləğ: " + amountValue.Text, "Komissiya: " + feeValue.Text,
            "CƏMİ: " + totalValue.Text, "Status: UĞURLU", "------------------------------------------",
            "Bu qəbz tədris simulyasiyası üçündür." };
        using var doc = new System.Drawing.Printing.PrintDocument();
        doc.PrintPage += (_, args) =>
        {
            using var font = new Font("Segoe UI", 12);
            args.Graphics!.DrawString(string.Join("\n\n", lines), font, Brushes.Black, args.MarginBounds);
        };
        using var dialog = new PrintDialog { Document = doc };
        if (dialog.ShowDialog(this) == DialogResult.OK) doc.Print();
    });

    private void Dialog_Shown(object? sender, EventArgs e) => Ui.FitToWorkingArea(this);
}
