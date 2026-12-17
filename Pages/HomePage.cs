using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class HomePage : UserControl
{
    private int baselineHeight;
    public HomePage()
    {
        InitializeComponent();
        baselineHeight = dashboard.Height;
        SizeChanged += (_, _) => FitDashboard();
        FitDashboard();
    }

    private void FitDashboard()
    {
        if (dashboard == null || baselineHeight <= 0 || DesignMode ||
            System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime) return;
        int extra = (int)Math.Round(115 * DeviceDpi / 96.0);
        int target = Math.Clamp(ClientSize.Height, baselineHeight, baselineHeight + extra);
        if (dashboard.Height != target) dashboard.Height = target;
    }
    public event Action<string>? CategorySelected;

    // Runtime service tiles reuse the colors and icons from this editable dashboard.
    public (Color Accent, Color Tint, string Icon) CategoryStyle(string code)
    {
        Label icon = code switch
        {
            "BANK" => bankIcon,
            "MOBILE" => mobileIcon,
            "UTILITY" => utilityIcon,
            "INTERNET" => internetIcon,
            "GOVERNMENT" => governmentIcon,
            _ => otherIcon
        };
        return (icon.ForeColor, icon.BackColor, icon.Text);
    }
    public void Bind(decimal balance, int today)
    {
        balanceValue.Text = $"{balance:0.00} AZN";
        todayValue.Text = today.ToString();
    }
    private void BANK_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("BANK");
    private void MOBILE_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("MOBILE");
    private void UTILITY_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("UTILITY");
    private void INTERNET_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("INTERNET");
    private void GOVERNMENT_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("GOVERNMENT");
    private void OTHER_Click(object? sender, EventArgs e) => CategorySelected?.Invoke("OTHER");
}
