#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class CustomerAccountForm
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
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnSignIn = new System.Windows.Forms.Button();
        this.btnContinue = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(28, 22);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(650, 42);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Customer Account";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblIntro
        this.lblIntro.AutoSize = false;
        this.lblIntro.Location = new System.Drawing.Point(32, 70);
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Size = new System.Drawing.Size(650, 28);
        this.lblIntro.TabIndex = 1;
        this.lblIntro.Text = "Account controls are placeholders for a later phase.";
        this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblEmail
        this.lblEmail.AutoSize = false;
        this.lblEmail.Location = new System.Drawing.Point(34, 128);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(170, 28);
        this.lblEmail.TabIndex = 2;
        this.lblEmail.Text = "Email address";
        this.lblEmail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // txtEmail
        this.txtEmail.Location = new System.Drawing.Point(210, 124);
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.Size = new System.Drawing.Size(400, 34);
        this.txtEmail.TabIndex = 3;
        // lblPassword
        this.lblPassword.AutoSize = false;
        this.lblPassword.Location = new System.Drawing.Point(34, 182);
        this.lblPassword.Name = "lblPassword";
        this.lblPassword.Size = new System.Drawing.Size(170, 28);
        this.lblPassword.TabIndex = 4;
        this.lblPassword.Text = "Password";
        this.lblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // txtPassword
        this.txtPassword.Location = new System.Drawing.Point(210, 178);
        this.txtPassword.Name = "txtPassword";
        this.txtPassword.Size = new System.Drawing.Size(400, 34);
        this.txtPassword.TabIndex = 5;
        this.txtPassword.UseSystemPasswordChar = true;
        // btnSignIn
        this.btnSignIn.Location = new System.Drawing.Point(34, 246);
        this.btnSignIn.Name = "btnSignIn";
        this.btnSignIn.Size = new System.Drawing.Size(200, 48);
        this.btnSignIn.TabIndex = 6;
        this.btnSignIn.Text = "Sign In (Prototype)";
        this.btnSignIn.UseVisualStyleBackColor = true;
        // btnContinue
        this.btnContinue.Location = new System.Drawing.Point(254, 246);
        this.btnContinue.Name = "btnContinue";
        this.btnContinue.Size = new System.Drawing.Size(220, 48);
        this.btnContinue.TabIndex = 7;
        this.btnContinue.Text = "Continue to Ordering";
        this.btnContinue.UseVisualStyleBackColor = true;
        // btnBack
        this.btnBack.Location = new System.Drawing.Point(34, 324);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(190, 46);
        this.btnBack.TabIndex = 8;
        this.btnBack.Text = "Back to Welcome";
        this.btnBack.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.btnSignIn);
        this.Controls.Add(this.btnContinue);
        this.Controls.Add(this.btnBack);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 520);
        this.Name = "CustomerAccountForm";
        this.Text = "Customer Account";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblEmail = null!;
    private System.Windows.Forms.TextBox txtEmail = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.Button btnSignIn = null!;
    private System.Windows.Forms.Button btnContinue = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
