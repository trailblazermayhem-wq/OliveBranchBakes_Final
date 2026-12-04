#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class OrderSummaryForm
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
        this.lblSummary = new System.Windows.Forms.Label();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnAccount = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(28, 22);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(650, 42);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Order Summary";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblIntro
        this.lblIntro.AutoSize = false;
        this.lblIntro.Location = new System.Drawing.Point(32, 70);
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Size = new System.Drawing.Size(680, 28);
        this.lblIntro.TabIndex = 1;
        this.lblIntro.Text = "This is a sample summary. No order has been submitted or saved.";
        this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblSummary
        this.lblSummary.AutoSize = false;
        this.lblSummary.Location = new System.Drawing.Point(34, 128);
        this.lblSummary.Name = "lblSummary";
        this.lblSummary.Size = new System.Drawing.Size(650, 170);
        this.lblSummary.TabIndex = 2;
        this.lblSummary.Text = "Your selected items will appear here in a later phase.\n\nSample preview:\n• Bakery item: Cupcakes (dozen)\n• Quantity: 1\n• Pickup: To be selected\n• Notes: None";
        this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblSummary.Padding = new System.Windows.Forms.Padding(12);
        // btnEdit
        this.btnEdit.Location = new System.Drawing.Point(34, 340);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(210, 48);
        this.btnEdit.TabIndex = 3;
        this.btnEdit.Text = "Return to Ordering";
        this.btnEdit.UseVisualStyleBackColor = true;
        // btnAccount
        this.btnAccount.Location = new System.Drawing.Point(264, 340);
        this.btnAccount.Name = "btnAccount";
        this.btnAccount.Size = new System.Drawing.Size(210, 48);
        this.btnAccount.TabIndex = 4;
        this.btnAccount.Text = "Customer Account";
        this.btnAccount.UseVisualStyleBackColor = true;
        // btnBack
        this.btnBack.Location = new System.Drawing.Point(34, 414);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(190, 46);
        this.btnBack.TabIndex = 5;
        this.btnBack.Text = "Back to Welcome";
        this.btnBack.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.lblSummary);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.btnAccount);
        this.Controls.Add(this.btnBack);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 520);
        this.Name = "OrderSummaryForm";
        this.Text = "OrderSummary";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblSummary = null!;
    private System.Windows.Forms.Button btnEdit = null!;
    private System.Windows.Forms.Button btnAccount = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
