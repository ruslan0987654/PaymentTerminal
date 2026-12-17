using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PaymentTerminal.Pages;

partial class CardTile
{
    private IContainer? components = null;
    private Label brand = null!;
    private Label chipIcon = null!;
    private Label status = null!;
    private Label number = null!;
    private Label balance = null!;
    private Label expiry = null!;
    private Button toggleButton = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        brand = new Label();
        chipIcon = new Label();
        status = new Label();
        number = new Label();
        balance = new Label();
        expiry = new Label();
        toggleButton = new Button();
        SuspendLayout();
        this.Name = "CardTile";
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        this.ForeColor = Color.FromArgb(22, 43, 64);
        this.BackColor = Color.FromArgb(20, 44, 64);
        this.Size = new Size(450, 240);
        this.Margin = new Padding(0, 0, 12, 12);
        brand.Name = "brand";
        brand.Location = new Point(19, 13);
        brand.Size = new Size(230, 28);
        brand.Text = "PayPoint  /  TEST";
        brand.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        brand.ForeColor = Color.FromArgb(185, 213, 224);
        brand.AutoSize = false;
        brand.TextAlign = ContentAlignment.MiddleLeft;
        brand.TabIndex = 0;
        chipIcon.Name = "chipIcon";
        chipIcon.Location = new Point(19, 49);
        chipIcon.Size = new Size(42, 42);
        chipIcon.Text = "";
        chipIcon.Font = new Font("Segoe MDL2 Assets", 27F, FontStyle.Regular);
        chipIcon.ForeColor = Color.FromArgb(127, 227, 218);
        chipIcon.AutoSize = false;
        chipIcon.TextAlign = ContentAlignment.MiddleCenter;
        chipIcon.TabIndex = 1;
        status.Name = "status";
        status.Location = new Point(270, 17);
        status.Size = new Size(160, 28);
        status.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        status.Text = "Aktiv";
        status.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        status.ForeColor = Color.FromArgb(127, 227, 218);
        status.AutoSize = false;
        status.TextAlign = ContentAlignment.MiddleRight;
        status.TabIndex = 2;
        number.Name = "number";
        number.Location = new Point(19, 93);
        number.Size = new Size(408, 33);
        number.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        number.Text = "0000  ••••  ••••  0000";
        number.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        number.ForeColor = Color.FromArgb(255, 255, 255);
        number.AutoSize = false;
        number.TextAlign = ContentAlignment.MiddleLeft;
        number.TabIndex = 3;
        balance.Name = "balance";
        balance.Location = new Point(19, 132);
        balance.Size = new Size(408, 44);
        balance.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        balance.Text = "0.00 AZN";
        balance.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        balance.ForeColor = Color.FromArgb(255, 255, 255);
        balance.AutoSize = false;
        balance.TextAlign = ContentAlignment.MiddleLeft;
        balance.TabIndex = 4;
        expiry.Name = "expiry";
        expiry.Location = new Point(285, 55);
        expiry.Size = new Size(145, 28);
        expiry.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        expiry.Text = "01/2030";
        expiry.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        expiry.ForeColor = Color.FromArgb(185, 213, 224);
        expiry.AutoSize = false;
        expiry.TextAlign = ContentAlignment.MiddleRight;
        expiry.TabIndex = 5;
        toggleButton.Name = "toggleButton";
        toggleButton.Location = new Point(19, 187);
        toggleButton.Size = new Size(408, 38);
        toggleButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        toggleButton.BackColor = Color.FromArgb(37, 80, 100);
        toggleButton.Text = "Statusu dəyiş";
        toggleButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        toggleButton.ForeColor = Color.FromArgb(255, 255, 255);
        toggleButton.FlatStyle = FlatStyle.Flat;
        toggleButton.Cursor = Cursors.Hand;
        toggleButton.TextAlign = ContentAlignment.MiddleCenter;
        toggleButton.UseVisualStyleBackColor = false;
        toggleButton.TabIndex = 6;
        toggleButton.FlatAppearance.BorderSize = 0;
        toggleButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(37, 80, 100);
        toggleButton.Click += Toggle_Click;
        this.Controls.Add(brand);
        this.Controls.Add(chipIcon);
        this.Controls.Add(status);
        this.Controls.Add(number);
        this.Controls.Add(balance);
        this.Controls.Add(expiry);
        this.Controls.Add(toggleButton);

        ResumeLayout(false);
        PerformLayout();
    }
}
