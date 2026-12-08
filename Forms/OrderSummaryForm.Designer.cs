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
            lblHeading = new Label();
            lblIntro = new Label();
            lblSummary = new Label();
            btnEdit = new Button();
            btnAccount = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Location = new Point(32, 9);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(650, 42);
            lblHeading.TabIndex = 0;
            lblHeading.Tag = "heading";
            lblHeading.Text = "Order Summary";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblIntro
            // 
            lblIntro.Location = new Point(32, 51);
            lblIntro.Name = "lblIntro";
            lblIntro.Size = new Size(680, 28);
            lblIntro.TabIndex = 1;
            lblIntro.Text = "This is a sample summary. No order has been submitted or saved.";
            lblIntro.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSummary
            // 
            lblSummary.BorderStyle = BorderStyle.FixedSingle;
            lblSummary.Location = new Point(34, 74);
            lblSummary.Name = "lblSummary";
            lblSummary.Padding = new Padding(12);
            lblSummary.Size = new Size(1105, 363);
            lblSummary.TabIndex = 2;
            lblSummary.Text = "Your selected items will appear here in a later phase.\n\nSample preview:\n• Bakery item: Cupcakes (dozen)\n• Quantity: 1\n• Pickup: To be selected\n• Notes: None";
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(279, 452);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(210, 48);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Return to Ordering";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAccount
            // 
            btnAccount.Location = new Point(538, 450);
            btnAccount.Name = "btnAccount";
            btnAccount.Size = new Size(210, 48);
            btnAccount.TabIndex = 4;
            btnAccount.Text = "Customer Account";
            btnAccount.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(32, 452);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(190, 46);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back to Welcome";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // OrderSummaryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1166, 553);
            Controls.Add(lblHeading);
            Controls.Add(lblIntro);
            Controls.Add(lblSummary);
            Controls.Add(btnEdit);
            Controls.Add(btnAccount);
            Controls.Add(btnBack);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "OrderSummaryForm";
            Text = "OrderSummary";
            ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblSummary = null!;
    private System.Windows.Forms.Button btnEdit = null!;
    private System.Windows.Forms.Button btnAccount = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
