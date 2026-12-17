using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class CardsPage : UserControl
{
    public CardsPage() => InitializeComponent();
    public event Action? AddRequested;
    public event Action<Card>? ToggleRequested;
    public void Bind(IEnumerable<Card> cards)
    {
        foreach (Control control in tiles.Controls.Cast<Control>().ToArray()) control.Dispose();
        foreach (var card in cards)
        {
            var tile = new CardTile();
            tile.Bind(card);
            tile.ToggleRequested += () => ToggleRequested?.Invoke(card);
            tiles.Controls.Add(tile);
        }
        subtitle.Text = tiles.Controls.Count == 0
            ? "Hələ test kartınız yoxdur. Yeni kart əlavə edin."
            : "Test kartlarınızı və balansınızı idarə edin.";
        ResizeTiles();
    }
    private void Add_Click(object? sender, EventArgs e) => AddRequested?.Invoke();
    private bool IsDesignerPreview => DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime;
    private void Tiles_SizeChanged(object? sender, EventArgs e) => ResizeTiles();
    private void ResizeTiles()
    {
        if (tiles == null || IsDesignerPreview) return;
        int width = LayoutHelper.TileWidth(tiles, 315, 2);
        foreach (Control tile in tiles.Controls) if (tile.Width != width) tile.Width = width;
    }
}
