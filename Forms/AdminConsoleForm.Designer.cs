#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class AdminConsoleForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
        this.lblHeading = new System.Windows.Forms.Label();
        this.lblIntro = new System.Windows.Forms.Label();
        this.lblPanel = new System.Windows.Forms.Label();
        this.btnOrders = new System.Windows.Forms.Button();
        this.btnSummary = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(28, 22);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(650, 42);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Bakery Admin Console";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblIntro
        this.lblIntro.AutoSize = false;
        this.lblIntro.Location = new System.Drawing.Point(32, 70);
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Size = new System.Drawing.Size(680, 28);
        this.lblIntro.TabIndex = 1;
        this.lblIntro.Text = "Administrator dashboard placeholder for future order management.";
        this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblPanel
        this.lblPanel.AutoSize = false;
        this.lblPanel.Location = new System.Drawing.Point(34, 124);
        this.lblPanel.Name = "lblPanel";
        this.lblPanel.Size = new System.Drawing.Size(650, 180);
        this.lblPanel.TabIndex = 2;
        this.lblPanel.Text = "Planned tools\n\n• Review incoming orders\n• Update order status\n• View customer accounts\n• Maintain bakery product list";
        this.lblPanel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblPanel.Padding = new System.Windows.Forms.Padding(12);
        // btnOrders
        this.btnOrders.Location = new System.Drawing.Point(34, 340);
        this.btnOrders.Name = "btnOrders";
        this.btnOrders.Size = new System.Drawing.Size(280, 48);
        this.btnOrders.TabIndex = 3;
        this.btnOrders.Text = "Open Customer Ordering Preview";
        this.btnOrders.UseVisualStyleBackColor = true;
        // btnSummary
        this.btnSummary.Location = new System.Drawing.Point(334, 340);
        this.btnSummary.Name = "btnSummary";
        this.btnSummary.Size = new System.Drawing.Size(270, 48);
        this.btnSummary.TabIndex = 4;
        this.btnSummary.Text = "View Order Summary Preview";
        this.btnSummary.UseVisualStyleBackColor = true;
        // btnBack
        this.btnBack.Location = new System.Drawing.Point(34, 414);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(190, 46);
        this.btnBack.TabIndex = 5;
        this.btnBack.Text = "Back to Welcome";
        this.btnBack.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.lblPanel);
        this.Controls.Add(this.btnOrders);
        this.Controls.Add(this.btnSummary);
        this.Controls.Add(this.btnBack);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 520);
        this.Name = "AdminConsoleForm";
        this.Text = "AdminConsole";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblPanel = null!;
    private System.Windows.Forms.Button btnOrders = null!;
    private System.Windows.Forms.Button btnSummary = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
