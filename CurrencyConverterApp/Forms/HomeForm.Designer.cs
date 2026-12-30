using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelCenter;
        private Label lblTitle;
        private Label lblWelcome;
        private Label lblDescription;
        private Label lblHint;
        private Panel panelStatus;
        private Label lblStatus;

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
            this.panelCenter = new Panel();
            this.lblTitle = new Label();
            this.lblWelcome = new Label();
            this.lblDescription = new Label();
            this.lblHint = new Label();
            this.panelStatus = new Panel();
            this.lblStatus = new Label();
            this.panelCenter.SuspendLayout();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCenter
            //
            this.panelCenter.Anchor = AnchorStyles.None;
            this.panelCenter.BackColor = AppTheme.PageBackground;
            this.panelCenter.Controls.Add(this.lblTitle);
            this.panelCenter.Controls.Add(this.lblWelcome);
            this.panelCenter.Controls.Add(this.lblDescription);
            this.panelCenter.Controls.Add(this.lblHint);
            this.panelCenter.Controls.Add(this.panelStatus);
            this.panelCenter.Location = new Point(80, 120);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new Size(640, 320);
            this.panelCenter.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = AppTheme.TextPrimary;
            this.lblTitle.Location = new Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(600, 52);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblWelcome
            //
            this.lblWelcome.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            this.lblWelcome.ForeColor = AppTheme.PrimaryButton;
            this.lblWelcome.Location = new Point(20, 88);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new Size(600, 36);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            this.lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDescription
            //
            this.lblDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            this.lblDescription.ForeColor = AppTheme.TextPrimary;
            this.lblDescription.Location = new Point(20, 134);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new Size(600, 34);
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            this.lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblHint
            //
            this.lblHint.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.lblHint.ForeColor = AppTheme.TextSecondary;
            this.lblHint.Location = new Point(20, 178);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new Size(600, 32);
            this.lblHint.TabIndex = 3;
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelStatus
            //
            this.panelStatus.BackColor = AppTheme.CardBackground;
            this.panelStatus.BorderStyle = BorderStyle.FixedSingle;
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Location = new Point(70, 236);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new Size(500, 48);
            this.panelStatus.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.Font = AppTheme.SmallFont;
            this.lblStatus.ForeColor = AppTheme.TextSecondary;
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "جاري تحميل بيانات أسعار الصرف...";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // HomeForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 560);
            this.Controls.Add(this.panelCenter);
            this.Name = "HomeForm";
            this.Text = "الرئيسية";
            this.panelCenter.ResumeLayout(false);
            this.panelStatus.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
