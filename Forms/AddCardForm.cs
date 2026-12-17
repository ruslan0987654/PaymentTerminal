using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Forms;

public partial class AddCardForm : Form
{
    private User? user;
    public AddCardForm() => InitializeComponent();
    public AddCardForm(User user) : this()
    {
        this.user = user;
        expiryPicker.Value = DateTime.Today.AddYears(3);
    }
    private void Add_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        if (user is null) return;
        TerminalRepository.AddCard(user, numberBox.Text.Trim(), expiryPicker.Value);
        DialogResult = DialogResult.OK;
        Close();
    });
    private void Cancel_Click(object? sender, EventArgs e) => Close();

    private void Dialog_Shown(object? sender, EventArgs e) => Ui.FitToWorkingArea(this);
}
