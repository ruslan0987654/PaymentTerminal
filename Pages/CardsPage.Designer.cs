using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PaymentTerminal.Pages;

partial class CardsPage
{
    private IContainer? components = null;
    private TableLayoutPanel pageLayout = null!;
    private Panel pageHeader = null!;
    private Label title = null!;
    private Label subtitle = null!;
    private Button addButton = null!;
    private FlowLayoutPanel tiles = null!;
    private CardTile sampleCard1 = null!;
    private CardTile sampleCard2 = null!;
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
        addButton = new Button();
        tiles = new FlowLayoutPanel();
        sampleCard1 = new CardTile();
        sampleCard2 = new CardTile();
        SuspendLayout();
        pageLayout.SuspendLayout();
        pageHeader.SuspendLayout();
        tiles.SuspendLayout();
        this.Name = "CardsPage";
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
        title.Text = "Kartlarım";
        title.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        title.ForeColor = Color.FromArgb(22, 43, 64);
        title.AutoSize = false;
        title.TextAlign = ContentAlignment.MiddleLeft;
        title.TabIndex = 0;
        subtitle.Name = "subtitle";
        subtitle.Location = new Point(0, 44);
        subtitle.Size = new Size(1000, 32);
        subtitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        subtitle.Text = "Test kartlarınızı və balansınızı idarə edin.";
        subtitle.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
        subtitle.ForeColor = Color.FromArgb(97, 120, 139);
        subtitle.AutoSize = false;
        subtitle.TextAlign = ContentAlignment.MiddleLeft;
        subtitle.TabIndex = 1;
        title.Size = new Size(735, 42);
        subtitle.Size = new Size(735, 32);
        addButton.Name = "addButton";
        addButton.Location = new Point(756, 18);
        addButton.Size = new Size(244, 45);
        addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addButton.BackColor = Color.FromArgb(8, 127, 131);
        addButton.Text = "+  Test kartı əlavə et";
        addButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        addButton.ForeColor = Color.FromArgb(255, 255, 255);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Cursor = Cursors.Hand;
        addButton.TextAlign = ContentAlignment.MiddleCenter;
        addButton.UseVisualStyleBackColor = false;
        addButton.TabIndex = 2;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 110, 114);
        addButton.Click += Add_Click;
        tiles.Name = "tiles";
        tiles.Dock = DockStyle.Fill;
        tiles.Margin = new Padding(0);
        tiles.WrapContents = true;
        tiles.AutoScroll = true;
        tiles.TabIndex = 1;
        sampleCard1.Name = "sampleCard1";
        sampleCard1.Size = new Size(450, 240);
        sampleCard1.Margin = new Padding(0, 0, 12, 12);
        sampleCard1.TabIndex = 0;
        sampleCard2.Name = "sampleCard2";
        sampleCard2.Size = new Size(450, 240);
        sampleCard2.Margin = new Padding(0, 0, 12, 12);
        sampleCard2.TabIndex = 1;
        tiles.SizeChanged += Tiles_SizeChanged;
        this.Controls.Add(pageLayout);
        pageLayout.Controls.Add(pageHeader, 0, 0);
        pageHeader.Controls.Add(title);
        pageHeader.Controls.Add(subtitle);
        pageHeader.Controls.Add(addButton);
        pageLayout.Controls.Add(tiles, 0, 1);
        tiles.Controls.Add(sampleCard1);
        tiles.Controls.Add(sampleCard2);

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
