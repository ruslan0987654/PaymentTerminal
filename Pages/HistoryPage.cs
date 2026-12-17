using PaymentTerminal.Helpers;
using PaymentTerminal.Repositories;
using PaymentTerminal.Models;


namespace PaymentTerminal.Pages;

public partial class HistoryPage : UserControl
{
    public HistoryPage() => InitializeComponent();
    public void Bind(System.Data.DataTable table)
    {
        historyGrid.DataSource = table;
        if (historyGrid.Columns["Tarix"] is DataGridViewColumn date)
            date.DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
        foreach (string key in new[] { "Məbləğ", "Komissiya" })
            if (historyGrid.Columns[key] is DataGridViewColumn column) column.DefaultCellStyle.Format = "0.00";
        if (table.Rows.Count == 0) subtitle.Text = "Hələ əməliyyatınız yoxdur.";
    }
}
