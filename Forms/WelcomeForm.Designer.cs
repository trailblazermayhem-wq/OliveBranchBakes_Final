#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class WelcomeForm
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
        this.lblSubtitle = new System.Windows.Forms.Label();
        this.lblWelcome = new System.Windows.Forms.Label();
        this.btnOrder = new System.Windows.Forms.Button();
        this.btnAccount = new System.Windows.Forms.Button();
        this.btnAdmin = new System.Windows.Forms.Button();
        this.lblSeasonal = new System.Windows.Forms.Label();
        this.btnExit = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(30, 24);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(650, 45);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Olive Branch Bakes";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblSubtitle
        this.lblSubtitle.AutoSize = false;
        this.lblSubtitle.Location = new System.Drawing.Point(34, 76);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new System.Drawing.Size(650, 30);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Homemade goodness, made with care.";
        this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblWelcome
        this.lblWelcome.AutoSize = false;
        this.lblWelcome.Location = new System.Drawing.Point(34, 126);
        this.lblWelcome.Name = "lblWelcome";
        this.lblWelcome.Size = new System.Drawing.Size(650, 30);
        this.lblWelcome.TabIndex = 2;
        this.lblWelcome.Text = "Welcome! Choose where you would like to begin.";
        this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // btnOrder
        this.btnOrder.Location = new System.Drawing.Point(34, 184);
        this.btnOrder.Name = "btnOrder";
        this.btnOrder.Size = new System.Drawing.Size(220, 58);
        this.btnOrder.TabIndex = 3;
        this.btnOrder.Text = "Start an Order";
        this.btnOrder.UseVisualStyleBackColor = true;
        // btnAccount
        this.btnAccount.Location = new System.Drawing.Point(274, 184);
        this.btnAccount.Name = "btnAccount";
        this.btnAccount.Size = new System.Drawing.Size(220, 58);
        this.btnAccount.TabIndex = 4;
        this.btnAccount.Text = "Customer Account";
        this.btnAccount.UseVisualStyleBackColor = true;
        // btnAdmin
        this.btnAdmin.Location = new System.Drawing.Point(514, 184);
        this.btnAdmin.Name = "btnAdmin";
        this.btnAdmin.Size = new System.Drawing.Size(220, 58);
        this.btnAdmin.TabIndex = 5;
        this.btnAdmin.Text = "Administrator";
        this.btnAdmin.UseVisualStyleBackColor = true;
        // lblSeasonal
        this.lblSeasonal.AutoSize = false;
        this.lblSeasonal.Location = new System.Drawing.Point(34, 282);
        this.lblSeasonal.Name = "lblSeasonal";
        this.lblSeasonal.Size = new System.Drawing.Size(650, 30);
        this.lblSeasonal.TabIndex = 6;
        this.lblSeasonal.Text = "Freshly baked • Family made • Simply delicious";
        this.lblSeasonal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // btnExit
        this.btnExit.Location = new System.Drawing.Point(34, 365);
        this.btnExit.Name = "btnExit";
        this.btnExit.Size = new System.Drawing.Size(150, 46);
        this.btnExit.TabIndex = 7;
        this.btnExit.Text = "Exit";
        this.btnExit.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblSubtitle);
        this.Controls.Add(this.lblWelcome);
        this.Controls.Add(this.btnOrder);
        this.Controls.Add(this.btnAccount);
        this.Controls.Add(this.btnAdmin);
        this.Controls.Add(this.lblSeasonal);
        this.Controls.Add(this.btnExit);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 520);
        this.Name = "WelcomeForm";
        this.Text = "Welcome";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblSubtitle = null!;
    private System.Windows.Forms.Label lblWelcome = null!;
    private System.Windows.Forms.Button btnOrder = null!;
    private System.Windows.Forms.Button btnAccount = null!;
    private System.Windows.Forms.Button btnAdmin = null!;
    private System.Windows.Forms.Label lblSeasonal = null!;
    private System.Windows.Forms.Button btnExit = null!;
    }
}
