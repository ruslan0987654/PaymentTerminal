using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class ServiceTile : UserControl
{
    public ServiceTile() => InitializeComponent();
    public event Action? Selected;
    public void Bind(string heading, string description, (Color Accent, Color Tint, string Icon) style)
    {
        serviceName.Text = heading;
        serviceDescription.Text = description;
        var (accent, tint, icon) = style;
        serviceIcon.Text = icon;
        serviceIcon.ForeColor = selectButton.ForeColor = accent;
        serviceIcon.BackColor = selectButton.BackColor = tint;
        selectButton.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(tint, .04f);
    }
    private void Select_Click(object? sender, EventArgs e) => Selected?.Invoke();
}
