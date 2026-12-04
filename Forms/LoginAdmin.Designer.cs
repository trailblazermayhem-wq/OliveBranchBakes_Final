#nullable enable
namespace OliveBranchBakes.Forms
{
    partial class LoginAdmin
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
        this.lblUsername = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnLogin = new System.Windows.Forms.Button();
        this.btnBack = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // lblHeading
        this.lblHeading.AutoSize = false;
        this.lblHeading.Location = new System.Drawing.Point(28, 22);
        this.lblHeading.Name = "lblHeading";
        this.lblHeading.Size = new System.Drawing.Size(650, 42);
        this.lblHeading.TabIndex = 0;
        this.lblHeading.Text = "Administrator Login";
        this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.lblHeading.Tag = "heading";
        // lblIntro
        this.lblIntro.AutoSize = false;
        this.lblIntro.Location = new System.Drawing.Point(32, 70);
        this.lblIntro.Name = "lblIntro";
        this.lblIntro.Size = new System.Drawing.Size(650, 28);
        this.lblIntro.TabIndex = 1;
        this.lblIntro.Text = "Authentication is not implemented in this prototype.";
        this.lblIntro.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // lblUsername
        this.lblUsername.AutoSize = false;
        this.lblUsername.Location = new System.Drawing.Point(34, 128);
        this.lblUsername.Name = "lblUsername";
        this.lblUsername.Size = new System.Drawing.Size(170, 28);
        this.lblUsername.TabIndex = 2;
        this.lblUsername.Text = "Username";
        this.lblUsername.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // txtUsername
        this.txtUsername.Location = new System.Drawing.Point(210, 124);
        this.txtUsername.Name = "txtUsername";
        this.txtUsername.Size = new System.Drawing.Size(400, 34);
        this.txtUsername.TabIndex = 3;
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
        // btnLogin
        this.btnLogin.Location = new System.Drawing.Point(34, 246);
        this.btnLogin.Name = "btnLogin";
        this.btnLogin.Size = new System.Drawing.Size(210, 48);
        this.btnLogin.TabIndex = 6;
        this.btnLogin.Text = "Sign In (Prototype)";
        this.btnLogin.UseVisualStyleBackColor = true;
        // btnBack
        this.btnBack.Location = new System.Drawing.Point(34, 324);
        this.btnBack.Name = "btnBack";
        this.btnBack.Size = new System.Drawing.Size(190, 46);
        this.btnBack.TabIndex = 7;
        this.btnBack.Text = "Back to Welcome";
        this.btnBack.UseVisualStyleBackColor = true;
        this.Controls.Add(this.lblHeading);
        this.Controls.Add(this.lblIntro);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.btnBack);
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(760, 520);
        this.Name = "LoginAdmin";
        this.Text = "AdminLogin";
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.ResumeLayout(false);
        }

    private System.Windows.Forms.Label lblHeading = null!;
    private System.Windows.Forms.Label lblIntro = null!;
    private System.Windows.Forms.Label lblUsername = null!;
    private System.Windows.Forms.TextBox txtUsername = null!;
    private System.Windows.Forms.Label lblPassword = null!;
    private System.Windows.Forms.TextBox txtPassword = null!;
    private System.Windows.Forms.Button btnLogin = null!;
    private System.Windows.Forms.Button btnBack = null!;
    }
}
