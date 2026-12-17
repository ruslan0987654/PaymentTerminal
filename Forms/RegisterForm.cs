using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Forms;

public partial class RegisterForm : Form
{
    public RegisterForm() => InitializeComponent();

    private void Submit_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        TerminalRepository.Register(firstBox.Text, lastBox.Text, phoneBox.Text, emailBox.Text, passwordBox.Text);
        MessageBox.Show("Hesab yaradıldı.", "PayPoint", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    });

    private void Cancel_Click(object? sender, EventArgs e) => Close();

    private void Dialog_Shown(object? sender, EventArgs e) => Ui.FitToWorkingArea(this);
}
