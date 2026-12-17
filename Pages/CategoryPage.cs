using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class CategoryPage : UserControl
{
    public CategoryPage() => InitializeComponent();
    public event Action<Service>? ServiceSelected;
    public event Action? BalanceSelected;

    public void Bind(string heading, string code, IEnumerable<Service> services, (Color Accent, Color Tint, string Icon) style)
    {
        title.Text = heading;
        foreach (Control control in tiles.Controls.Cast<Control>().ToArray()) control.Dispose();
        foreach (var service in services)
        {
            var tile = new ServiceTile();
            tile.Bind(service.Name, "Ödəniş etmək üçün seçin", style);
            tile.Selected += () => ServiceSelected?.Invoke(service);
            tiles.Controls.Add(tile);
        }
        if (code == "BANK")
        {
            var tile = new ServiceTile();
            tile.Bind("Balans sorğusu", "Kartlarınız və cari balans", style);
            tile.Selected += () => BalanceSelected?.Invoke();
            tiles.Controls.Add(tile);
        }
        if (tiles.Controls.Count == 0)
            subtitle.Text = "Hazırda aktiv xidmət yoxdur.";
        ResizeTiles();
    }

    private bool IsDesignerPreview => DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
    private void Tiles_SizeChanged(object? sender, EventArgs e) => ResizeTiles();
    private void ResizeTiles()
    {
        if (tiles == null || IsDesignerPreview) return;
        int width = LayoutHelper.TileWidth(tiles, 245, 3);
        foreach (Control tile in tiles.Controls) if (tile.Width != width) tile.Width = width;
    }
}
