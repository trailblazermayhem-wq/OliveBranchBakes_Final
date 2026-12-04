#nullable enable
namespace OliveBranchBakes
{
    partial class ProjectInfoForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectInfoForm));
            lblTitle = new Label();
            lblTitle2 = new Label();
            lblProject = new Label();
            lblStudentName = new Label();
            lblPhase = new Label();
            lblClass = new Label();
            txtProject = new TextBox();
            txtStudentName = new TextBox();
            txtPhase = new TextBox();
            txtClass = new TextBox();
            txtDate = new TextBox();
            txtDescription = new TextBox();
            lblDate = new Label();
            lblDescription = new Label();
            btnClose = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(353, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(126, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "OLIVE BRANCH BAKES";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Location = new Point(311, 24);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(207, 15);
            lblTitle2.TabIndex = 1;
            lblTitle2.Text = "Customer Order Management System";
            // 
            // lblProject
            // 
            lblProject.AutoSize = true;
            lblProject.Location = new Point(12, 74);
            lblProject.Name = "lblProject";
            lblProject.Size = new Size(85, 15);
            lblProject.TabIndex = 2;
            lblProject.Text = "Project Name: ";
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(12, 103);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(86, 15);
            lblStudentName.TabIndex = 3;
            lblStudentName.Text = "Student Name:";
            // 
            // lblPhase
            // 
            lblPhase.AutoSize = true;
            lblPhase.Location = new Point(12, 132);
            lblPhase.Name = "lblPhase";
            lblPhase.Size = new Size(81, 15);
            lblPhase.TabIndex = 4;
            lblPhase.Text = "Current Phase";
            // 
            // lblClass
            // 
            lblClass.AutoSize = true;
            lblClass.Location = new Point(12, 161);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(37, 15);
            lblClass.TabIndex = 5;
            lblClass.Text = "Class:";
            // 
            // txtProject
            // 
            txtProject.Location = new Point(114, 71);
            txtProject.Name = "txtProject";
            txtProject.ReadOnly = true;
            txtProject.Size = new Size(169, 23);
            txtProject.TabIndex = 6;
            txtProject.Text = "Olive Branch Bakes";
            // 
            // txtStudentName
            // 
            txtStudentName.Location = new Point(114, 100);
            txtStudentName.Name = "txtStudentName";
            txtStudentName.ReadOnly = true;
            txtStudentName.Size = new Size(169, 23);
            txtStudentName.TabIndex = 7;
            txtStudentName.Text = "Ruthie Smith";
            // 
            // txtPhase
            // 
            txtPhase.Location = new Point(114, 129);
            txtPhase.Name = "txtPhase";
            txtPhase.ReadOnly = true;
            txtPhase.Size = new Size(258, 23);
            txtPhase.TabIndex = 8;
            txtPhase.Text = "Phase 1 -Customer Requirements and Scope";
            // 
            // txtClass
            // 
            txtClass.Location = new Point(114, 158);
            txtClass.Name = "txtClass";
            txtClass.ReadOnly = true;
            txtClass.Size = new Size(226, 23);
            txtClass.TabIndex = 9;
            txtClass.Text = "Object-Oriented Programming";
            // 
            // txtDate
            // 
            txtDate.Location = new Point(114, 187);
            txtDate.Name = "txtDate";
            txtDate.ReadOnly = true;
            txtDate.Size = new Size(169, 23);
            txtDate.TabIndex = 10;
            txtDate.Text = "September 28, 2026";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(70, 277);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ReadOnly = true;
            txtDescription.Size = new Size(321, 179);
            txtDescription.TabIndex = 11;
            txtDescription.Text = resources.GetString("txtDescription.Text");
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(13, 190);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(34, 15);
            lblDate.TabIndex = 12;
            lblDate.Text = "Date:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(44, 249);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(110, 15);
            lblDescription.TabIndex = 13;
            lblDescription.Text = "Project Description:";
            // 
            // btnClose
            // 
            btnClose.Location = new Point(432, 459);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // ProjectInfoForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(733, 494);
            Controls.Add(btnClose);
            Controls.Add(lblDescription);
            Controls.Add(lblDate);
            Controls.Add(txtDescription);
            Controls.Add(txtDate);
            Controls.Add(txtClass);
            Controls.Add(txtPhase);
            Controls.Add(txtStudentName);
            Controls.Add(txtProject);
            Controls.Add(lblClass);
            Controls.Add(lblPhase);
            Controls.Add(lblStudentName);
            Controls.Add(lblProject);
            Controls.Add(lblTitle2);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ProjectInfoForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Olive Branch Bakes - Phase 1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTitle2;
        private Label lblProject;
        private Label lblStudentName;
        private Label lblPhase;
        private Label lblClass;
        private TextBox txtProject;
        private TextBox txtStudentName;
        private TextBox txtPhase;
        private TextBox txtClass;
        private TextBox txtDate;
        private TextBox txtDescription;
        private Label lblDate;
        private Label lblDescription;
        private Button btnClose;
    }
}
