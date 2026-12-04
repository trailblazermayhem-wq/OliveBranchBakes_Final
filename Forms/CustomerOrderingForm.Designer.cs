#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class CustomerOrderingForm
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
        this.lblProduct = new System.Windows.Forms.Label();
        this.cboProduct = new System.Windows.Forms.ComboBox();
        this.lblQuantity = new System.Windows.Forms.Label();
        this.numQuantity = new System.Windows.Forms.NumericUpDown();
        this.lblPickup = new System.Windows.Forms.Label();
        this.dtpPickup = new System.Windows.Forms.DateTimePicker();
        this.lblNotes = new System.Windows.Forms.Label();
        this.txtNotes = new System.Windows.Forms.TextBox();
        this.lblNotice = new System.Windows.Forms.Label();
        this.btnAddToOrder = new System.Windows.Forms.Button();
        this.btnSummary = new System.Windows.Forms.Button();
        this.btnAccount = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(24, 18);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(680, 40);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Place a Bakery Order";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblIntro
        this.lblIntro.AutoSize = false;
        this.lblIntro.Location = new System.Drawing.Point(28, 62);
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Size = new System.Drawing.Size(700, 28);
        this.lblIntro.TabIndex = 1;
        this.lblIntro.Text = "Prototype only — select sample options to preview the ordering layout.";
        this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblProduct
        this.lblProduct.AutoSize = false;
        this.lblProduct.Location = new System.Drawing.Point(30, 112);
        this.lblProduct.Name = "lblProduct";
        this.lblProduct.Size = new System.Drawing.Size(180, 28);
        this.lblProduct.TabIndex = 2;
        this.lblProduct.Text = "Bakery item";
        this.lblProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // cboProduct
        this.cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboProduct.FormattingEnabled = true;
        this.cboProduct.Location = new System.Drawing.Point(220, 108);
        this.cboProduct.Name = "cboProduct";
        this.cboProduct.Size = new System.Drawing.Size(420, 34);
        this.cboProduct.TabIndex = 3;
        this.cboProduct.Items.AddRange(new object[] { "Cupcakes (dozen)", "Chocolate chip cookies (dozen)", "Sourdough loaf", "Seasonal pie", "Custom celebration cake" });
        this.cboProduct.SelectedIndex = 0;
        // lblQuantity
        this.lblQuantity.AutoSize = false;
        this.lblQuantity.Location = new System.Drawing.Point(30, 162);
        this.lblQuantity.Name = "lblQuantity";
        this.lblQuantity.Size = new System.Drawing.Size(180, 28);
        this.lblQuantity.TabIndex = 4;
        this.lblQuantity.Text = "Quantity";
        this.lblQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // numQuantity
        this.numQuantity.Location = new System.Drawing.Point(220, 158);
        this.numQuantity.Name = "numQuantity";
        this.numQuantity.Size = new System.Drawing.Size(120, 34);
        this.numQuantity.TabIndex = 5;
        this.numQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numQuantity.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
        this.numQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
        // lblPickup
        this.lblPickup.AutoSize = false;
        this.lblPickup.Location = new System.Drawing.Point(30, 212);
        this.lblPickup.Name = "lblPickup";
        this.lblPickup.Size = new System.Drawing.Size(180, 28);
        this.lblPickup.TabIndex = 6;
        this.lblPickup.Text = "Preferred pickup date";
        this.lblPickup.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // dtpPickup
        this.dtpPickup.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpPickup.Location = new System.Drawing.Point(220, 208);
        this.dtpPickup.Name = "dtpPickup";
        this.dtpPickup.Size = new System.Drawing.Size(250, 34);
        this.dtpPickup.TabIndex = 7;
        // lblNotes
        this.lblNotes.AutoSize = false;
        this.lblNotes.Location = new System.Drawing.Point(30, 262);
        this.lblNotes.Name = "lblNotes";
        this.lblNotes.Size = new System.Drawing.Size(300, 28);
        this.lblNotes.TabIndex = 8;
        this.lblNotes.Text = "Order notes / allergy information";
        this.lblNotes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // txtNotes
        this.txtNotes.Location = new System.Drawing.Point(30, 294);
        this.txtNotes.Name = "txtNotes";
        this.txtNotes.Size = new System.Drawing.Size(610, 92);
        this.txtNotes.TabIndex = 9;
        this.txtNotes.Multiline = true;
        // lblNotice
        this.lblNotice.AutoSize = false;
        this.lblNotice.Location = new System.Drawing.Point(30, 400);
        this.lblNotice.Name = "lblNotice";
        this.lblNotice.Size = new System.Drawing.Size(650, 28);
        this.lblNotice.TabIndex = 10;
        this.lblNotice.Text = "No prices, orders, or customer data are saved in this Phase 2 prototype.";
        this.lblNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // btnAddToOrder
        this.btnAddToOrder.Location = new System.Drawing.Point(30, 452);
        this.btnAddToOrder.Name = "btnAddToOrder";
        this.btnAddToOrder.Size = new System.Drawing.Size(190, 48);
        this.btnAddToOrder.TabIndex = 11;
        this.btnAddToOrder.Text = "Preview Selection";
        this.btnAddToOrder.UseVisualStyleBackColor = true;
        // btnSummary
        this.btnSummary.Location = new System.Drawing.Point(235, 452);
        this.btnSummary.Name = "btnSummary";
        this.btnSummary.Size = new System.Drawing.Size(210, 48);
        this.btnSummary.TabIndex = 12;
        this.btnSummary.Text = "View Order Summary";
        this.btnSummary.UseVisualStyleBackColor = true;
        // btnAccount
        this.btnAccount.Location = new System.Drawing.Point(460, 452);
        this.btnAccount.Name = "btnAccount";
        this.btnAccount.Size = new System.Drawing.Size(190, 48);
        this.btnAccount.TabIndex = 13;
        this.btnAccount.Text = "Customer Account";
        this.btnAccount.UseVisualStyleBackColor = true;
        // btnBack
        this.btnBack.Location = new System.Drawing.Point(30, 516);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(190, 44);
        this.btnBack.TabIndex = 14;
        this.btnBack.Text = "Back to Welcome";
        this.btnBack.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.lblProduct);
        this.Controls.Add(this.cboProduct);
        this.Controls.Add(this.lblQuantity);
        this.Controls.Add(this.numQuantity);
        this.Controls.Add(this.lblPickup);
        this.Controls.Add(this.dtpPickup);
        this.Controls.Add(this.lblNotes);
        this.Controls.Add(this.txtNotes);
        this.Controls.Add(this.lblNotice);
        this.Controls.Add(this.btnAddToOrder);
        this.Controls.Add(this.btnSummary);
        this.Controls.Add(this.btnAccount);
        this.Controls.Add(this.btnBack);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 580);
        this.Name = "CustomerOrderingForm";
        this.Text = "Customer Ordering";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblProduct = null!;
    private System.Windows.Forms.ComboBox cboProduct = null!;
    private System.Windows.Forms.Label lblQuantity = null!;
    private System.Windows.Forms.NumericUpDown numQuantity = null!;
    private System.Windows.Forms.Label lblPickup = null!;
    private System.Windows.Forms.DateTimePicker dtpPickup = null!;
    private System.Windows.Forms.Label lblNotes = null!;
    private System.Windows.Forms.TextBox txtNotes = null!;
    private System.Windows.Forms.Label lblNotice = null!;
    private System.Windows.Forms.Button btnAddToOrder = null!;
    private System.Windows.Forms.Button btnSummary = null!;
    private System.Windows.Forms.Button btnAccount = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
