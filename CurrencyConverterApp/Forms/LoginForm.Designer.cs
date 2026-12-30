using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelCard;
        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCard = new Panel();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.txtUsername = new TextBox();
            this.lblPassword = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCard
            //
            this.panelCard.BackColor = AppTheme.CardBackground;
            this.panelCard.BorderStyle = BorderStyle.FixedSingle;
            this.panelCard.Controls.Add(this.lblTitle);
            this.panelCard.Controls.Add(this.lblUsername);
            this.panelCard.Controls.Add(this.txtUsername);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.btnLogin);
            this.panelCard.Location = new Point(200, 90);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new Size(460, 320);
            this.panelCard.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            this.lblTitle.ForeColor = AppTheme.TextPrimary;
            this.lblTitle.Location = new Point(30, 32);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(400, 46);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblUsername
            //
            this.lblUsername.Font = AppTheme.BodyFont;
            this.lblUsername.ForeColor = AppTheme.TextPrimary;
            this.lblUsername.Location = new Point(305, 112);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new Size(125, 32);
            this.lblUsername.TabIndex = 1;
            this.lblUsername.Text = "اسم المستخدم";
            this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtUsername
            //
            this.txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtUsername.Location = new Point(40, 114);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.RightToLeft = RightToLeft.No;
            this.txtUsername.Size = new Size(255, 27);
            this.txtUsername.TabIndex = 2;
            this.txtUsername.TextAlign = HorizontalAlignment.Left;
            //
            // lblPassword
            //
            this.lblPassword.Font = AppTheme.BodyFont;
            this.lblPassword.ForeColor = AppTheme.TextPrimary;
            this.lblPassword.Location = new Point(305, 168);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Size = new Size(125, 32);
            this.lblPassword.TabIndex = 3;
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtPassword
            //
            this.txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.txtPassword.Location = new Point(40, 170);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.RightToLeft = RightToLeft.No;
            this.txtPassword.Size = new Size(255, 27);
            this.txtPassword.TabIndex = 4;
            this.txtPassword.TextAlign = HorizontalAlignment.Left;
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            this.btnLogin.Location = new Point(40, 232);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new Size(390, 44);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            //
            // LoginForm
            //
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = AppTheme.PageBackground;
            this.ClientSize = new Size(860, 500);
            this.Controls.Add(this.panelCard);
            this.Font = AppTheme.BodyFont;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.Load += new EventHandler(this.LoginForm_Load);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
