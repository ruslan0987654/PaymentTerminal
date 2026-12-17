using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PaymentTerminal.Pages;

partial class HistoryPage
{
    private IContainer? components = null;
    private TableLayoutPanel pageLayout = null!;
    private Panel pageHeader = null!;
    private Label title = null!;
    private Label subtitle = null!;
    private DataGridView historyGrid = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        pageLayout = new TableLayoutPanel();
        pageHeader = new Panel();
        title = new Label();
        subtitle = new Label();
        historyGrid = new DataGridView();
        SuspendLayout();
        pageLayout.SuspendLayout();
        pageHeader.SuspendLayout();
        ((ISupportInitialize)historyGrid).BeginInit();
        this.Name = "HistoryPage";
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        this.ForeColor = Color.FromArgb(22, 43, 64);
        this.BackColor = Color.FromArgb(243, 246, 250);
        this.Size = new Size(1000, 650);
        pageLayout.Name = "pageLayout";
        pageLayout.Dock = DockStyle.Fill;
        pageLayout.Margin = new Padding(0);
        pageLayout.TabIndex = 0;
        pageLayout.ColumnCount = 1;
        pageLayout.RowCount = 2;
        pageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 89F));
        pageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageHeader.Name = "pageHeader";
        pageHeader.Size = new Size(1000, 89);
        pageHeader.Dock = DockStyle.Fill;
        pageHeader.Margin = new Padding(0);
        pageHeader.TabIndex = 0;
        title.Name = "title";
        title.Location = new Point(0, 0);
        title.Size = new Size(1000, 42);
        title.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        title.Text = "Əməliyyatlar";
        title.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(22, 43, 64);
        title.AutoSize = false;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.TabIndex = 0;
        subtitle.Name = "subtitle";
        subtitle.Location = new Point(0, 44);
        subtitle.Size = new Size(1000, 32);
        subtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        subtitle.Text = "Ödənişlərinizin və köçürmələrinizin tarixçəsi.";
        subtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        subtitle.ForeColor = Color.FromArgb(97, 120, 139);
        subtitle.AutoSize = false;
        subtitle.TextAlign = ContentAlignment.MiddleLeft;
        subtitle.TabIndex = 1;
        historyGrid.Name = "historyGrid";
        historyGrid.Dock = DockStyle.Fill;
        historyGrid.Margin = new Padding(0);
        historyGrid.BackgroundColor = Color.FromArgb(255, 255, 255);
        historyGrid.BorderStyle = BorderStyle.None;
        historyGrid.ReadOnly = true;
        historyGrid.AllowUserToAddRows = false;
        historyGrid.AllowUserToDeleteRows = false;
        historyGrid.AllowUserToResizeRows = false;
        historyGrid.RowHeadersVisible = false;
        historyGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        historyGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historyGrid.MultiSelect = false;
        historyGrid.EnableHeadersVisualStyles = false;
        historyGrid.ColumnHeadersHeight = 42;
        historyGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        historyGrid.GridColor = Color.FromArgb(221, 230, 237);
        historyGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        historyGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        historyGrid.TabIndex = 1;
        historyGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 44, 64);
        historyGrid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        historyGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        historyGrid.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        historyGrid.DefaultCellStyle.ForeColor = Color.FromArgb(22, 43, 64);
        historyGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(221, 242, 240);
        historyGrid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 43, 64);
        historyGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        historyGrid.RowTemplate.Height = 37;
        this.Controls.Add(pageLayout);
        pageLayout.Controls.Add(pageHeader, 0, 0);
        pageHeader.Controls.Add(title);
        pageHeader.Controls.Add(subtitle);
        pageLayout.Controls.Add(historyGrid, 0, 1);

        ((ISupportInitialize)historyGrid).EndInit();
        pageHeader.ResumeLayout(false);
        pageHeader.PerformLayout();
        pageLayout.ResumeLayout(false);
        pageLayout.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
