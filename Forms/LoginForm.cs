using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Forms;

public partial class LoginForm : Form
{
    public LoginForm() => InitializeComponent();

    private void Login_Click(object? sender, EventArgs e) => Ui.Safe(() =>
    {
        var user = TerminalRepository.Login(emailBox.Text, passwordBox.Text);
        Hide();
        try { using var main = new MainForm(user); main.ShowDialog(); }
        finally { passwordBox.Clear(); Show(); }
    });

    private void Register_Click(object? sender, EventArgs e)
    {
        using var form = new RegisterForm();
        form.ShowDialog(this);
    }

    private void Dialog_Shown(object? sender, EventArgs e) => Ui.FitToWorkingArea(this);
}
