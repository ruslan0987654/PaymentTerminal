using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace PaymentTerminal.Pages;

partial class ServiceTile
{
    private IContainer? components = null;
    private Label serviceIcon = null!;
    private Label serviceName = null!;
    private Label serviceDescription = null!;
    private Button selectButton = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new Container();
        serviceIcon = new Label();
        serviceName = new Label();
        serviceDescription = new Label();
        selectButton = new Button();
        SuspendLayout();
        this.Name = "ServiceTile";
        this.AutoScaleDimensions = new SizeF(96F, 96F);
        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        this.ForeColor = Color.FromArgb(22, 43, 64);
        this.BackColor = Color.FromArgb(255, 255, 255);
        this.Size = new Size(305, 174);
        this.Margin = new Padding(0, 0, 12, 12);
        serviceIcon.Name = "serviceIcon";
        serviceIcon.Location = new Point(15, 14);
        serviceIcon.Size = new Size(42, 42);
        serviceIcon.BackColor = Color.FromArgb(234, 242, 254);
        serviceIcon.Text = "";
        serviceIcon.Font = new Font("Segoe MDL2 Assets", 22F, FontStyle.Regular);
        serviceIcon.ForeColor = Color.FromArgb(40, 102, 184);
        serviceIcon.AutoSize = false;
        serviceIcon.TextAlign = ContentAlignment.MiddleCenter;
        serviceIcon.TabIndex = 0;
        serviceName.Name = "serviceName";
        serviceName.Location = new Point(15, 62);
        serviceName.Size = new Size(275, 42);
        serviceName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        serviceName.Text = "Xidmətin adı";
        serviceName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        serviceName.ForeColor = Color.FromArgb(22, 43, 64);
        serviceName.AutoSize = false;
        serviceName.TextAlign = ContentAlignment.MiddleLeft;
        serviceName.TabIndex = 1;
        serviceDescription.Name = "serviceDescription";
        serviceDescription.Location = new Point(15, 104);
        serviceDescription.Size = new Size(275, 23);
        serviceDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        serviceDescription.Text = "Ödəniş etmək üçün seçin";
        serviceDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        serviceDescription.ForeColor = Color.FromArgb(97, 120, 139);
        serviceDescription.AutoSize = false;
        serviceDescription.TextAlign = ContentAlignment.MiddleLeft;
        serviceDescription.TabIndex = 2;
        selectButton.Name = "selectButton";
        selectButton.Location = new Point(15, 133);
        selectButton.Size = new Size(275, 31);
        selectButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        selectButton.BackColor = Color.FromArgb(234, 242, 254);
        selectButton.Text = "Davam et  →";
        selectButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        selectButton.ForeColor = Color.FromArgb(40, 102, 184);
        selectButton.FlatStyle = FlatStyle.Flat;
        selectButton.Cursor = Cursors.Hand;
        selectButton.TextAlign = ContentAlignment.MiddleLeft;
        selectButton.UseVisualStyleBackColor = false;
        selectButton.TabIndex = 3;
        selectButton.FlatAppearance.BorderSize = 0;
        selectButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(234, 242, 254);
        selectButton.Click += Select_Click;
        this.Controls.Add(serviceIcon);
        this.Controls.Add(serviceName);
        this.Controls.Add(serviceDescription);
        this.Controls.Add(selectButton);

        ResumeLayout(false);
        PerformLayout();
    }
}
