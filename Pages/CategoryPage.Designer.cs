using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PaymentTerminal.Pages;

partial class CategoryPage
{
    private IContainer? components = null;
    private TableLayoutPanel pageLayout = null!;
    private Panel pageHeader = null!;
    private Label title = null!;
    private Label subtitle = null!;
    private FlowLayoutPanel tiles = null!;
    private ServiceTile sampleService1 = null!;
    private ServiceTile sampleService2 = null!;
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
        tiles = new FlowLayoutPanel();
        sampleService1 = new ServiceTile();
        sampleService2 = new ServiceTile();
        SuspendLayout();
        pageLayout.SuspendLayout();
        pageHeader.SuspendLayout();
        tiles.SuspendLayout();
        this.Name = "CategoryPage";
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
        title.Text = "Bank xidmətləri";
        title.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(22, 43, 64);
        title.AutoSize = false;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.TabIndex = 0;
        subtitle.Name = "subtitle";
        subtitle.Location = new Point(0, 44);
        subtitle.Size = new Size(1000, 32);
        subtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        subtitle.Text = "Davam etmək üçün xidmət seçin.";
        subtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        subtitle.ForeColor = Color.FromArgb(97, 120, 139);
        subtitle.AutoSize = false;
        subtitle.TextAlign = ContentAlignment.MiddleLeft;
        subtitle.TabIndex = 1;
        tiles.Name = "tiles";
        tiles.Dock = DockStyle.Fill;
        tiles.Margin = new Padding(0);
        tiles.AutoScroll = true;
        tiles.WrapContents = true;
        tiles.FlowDirection = FlowDirection.LeftToRight;
        tiles.TabIndex = 1;
        sampleService1.Name = "sampleService1";
        sampleService1.Size = new Size(305, 174);
        sampleService1.Margin = new Padding(0, 0, 12, 12);
        sampleService1.TabIndex = 0;
        sampleService2.Name = "sampleService2";
        sampleService2.Size = new Size(305, 174);
        sampleService2.Margin = new Padding(0, 0, 12, 12);
        sampleService2.TabIndex = 1;
        tiles.SizeChanged += Tiles_SizeChanged;
        this.Controls.Add(pageLayout);
        pageLayout.Controls.Add(pageHeader, 0, 0);
        pageHeader.Controls.Add(title);
        pageHeader.Controls.Add(subtitle);
        pageLayout.Controls.Add(tiles, 0, 1);
        tiles.Controls.Add(sampleService1);
        tiles.Controls.Add(sampleService2);

        tiles.ResumeLayout(false);
        tiles.PerformLayout();
        pageHeader.ResumeLayout(false);
        pageHeader.PerformLayout();
        pageLayout.ResumeLayout(false);
        pageLayout.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
