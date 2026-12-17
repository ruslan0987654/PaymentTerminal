using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class ProfilePage : UserControl
{
    public ProfilePage() => InitializeComponent();
    public event Action? CardsRequested;
    public event Action? HistoryRequested;
    public void Bind(User user)
    {
        fullName.Text = user.First + " " + user.Last;
        emailValue.Text = user.Email;
        phoneValue.Text = user.Phone;
    }
    private void Cards_Click(object? sender, EventArgs e) => CardsRequested?.Invoke();
    private void History_Click(object? sender, EventArgs e) => HistoryRequested?.Invoke();
}
