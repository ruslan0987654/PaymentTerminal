namespace PaymentTerminal.Helpers;

public static class LayoutHelper
{
    // Flow tiles are created from the database. Their layout and styling are
    // editable in ServiceTile.Designer.cs and CardTile.Designer.cs.
    public static int TileWidth(FlowLayoutPanel panel, int minWidth, int maxColumns)
    {
        // Convert layout measurements from 96 DPI to the active monitor.
        float scale = panel.DeviceDpi / 96f;
        int gap = (int)Math.Ceiling(12 * scale);
        int min = (int)Math.Ceiling(minWidth * scale);
        // Reserve space even before the scrollbar first appears.
        int available = Math.Max(1, panel.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - panel.Padding.Horizontal - 2);
        int columns = Math.Clamp(available / (min + gap), 1, maxColumns);
        return Math.Max(1, available / columns - gap);
    }
}
