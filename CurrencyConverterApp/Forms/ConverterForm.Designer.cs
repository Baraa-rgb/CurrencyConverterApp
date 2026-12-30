using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class ConverterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelCenter;
        private Label lblTitle;
        private Label lblLatestDate;
        private Label lblFrom;
        private ComboBox cmbFrom;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnSwap;
        private Label lblTo;
        private ComboBox cmbTo;
        private Label lblResult;
        private TextBox txtResult;
        private Button btnConvert;
        private Button btnAddFavorite;
        private Label lblUnitRate;
        private Label lblValidation;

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
            this.lblLatestDate = new Label();
            this.lblFrom = new Label();
            this.cmbFrom = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.btnSwap = new Button();
            this.lblTo = new Label();
            this.cmbTo = new ComboBox();
            this.lblResult = new Label();
            this.txtResult = new TextBox();
            this.btnConvert = new Button();
            this.btnAddFavorite = new Button();
            this.lblUnitRate = new Label();
            this.lblValidation = new Label();
            this.panelCenter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelCenter
            //
            this.panelCenter.Anchor = AnchorStyles.Top;
            this.panelCenter.BackColor = AppTheme.PageBackground;
            this.panelCenter.Controls.Add(this.lblTitle);
            this.panelCenter.Controls.Add(this.lblLatestDate);
            this.panelCenter.Controls.Add(this.lblFrom);
            this.panelCenter.Controls.Add(this.cmbFrom);
            this.panelCenter.Controls.Add(this.lblAmount);
            this.panelCenter.Controls.Add(this.txtAmount);
            this.panelCenter.Controls.Add(this.btnSwap);
            this.panelCenter.Controls.Add(this.lblTo);
            this.panelCenter.Controls.Add(this.cmbTo);
            this.panelCenter.Controls.Add(this.lblResult);
            this.panelCenter.Controls.Add(this.txtResult);
            this.panelCenter.Controls.Add(this.btnConvert);
            this.panelCenter.Controls.Add(this.btnAddFavorite);
            this.panelCenter.Controls.Add(this.lblUnitRate);
            this.panelCenter.Controls.Add(this.lblValidation);
            this.panelCenter.Location = new Point(100, 26);
            this.panelCenter.Name = "panelCenter";
            this.panelCenter.Size = new Size(600, 495);
            this.panelCenter.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.Font = AppTheme.TitleFont;
            this.lblTitle.ForeColor = AppTheme.TextPrimary;
            this.lblTitle.Location = new Point(30, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(540, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblLatestDate
            //
            this.lblLatestDate.Font = AppTheme.SmallFont;
            this.lblLatestDate.ForeColor = AppTheme.TextSecondary;
            this.lblLatestDate.Location = new Point(30, 50);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new Size(540, 26);
            this.lblLatestDate.TabIndex = 1;
            this.lblLatestDate.Text = "أحدث تاريخ للأسعار: -";
            this.lblLatestDate.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblFrom
            //
            this.lblFrom.Font = AppTheme.BodyFont;
            this.lblFrom.ForeColor = AppTheme.TextPrimary;
            this.lblFrom.Location = new Point(425, 96);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new Size(145, 34);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "من عملة";
            this.lblFrom.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbFrom
            //
            this.cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFrom.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new Point(30, 98);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.RightToLeft = RightToLeft.No;
            this.cmbFrom.Size = new Size(380, 28);
            this.cmbFrom.TabIndex = 3;
            this.cmbFrom.SelectedIndexChanged += new EventHandler(this.OnInputChanged);
            //
            // lblAmount
            //
            this.lblAmount.Font = AppTheme.BodyFont;
            this.lblAmount.ForeColor = AppTheme.TextPrimary;
            this.lblAmount.Location = new Point(425, 148);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new Size(145, 34);
            this.lblAmount.TabIndex = 4;
            this.lblAmount.Text = "المبلغ";
            this.lblAmount.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtAmount
            //
            this.txtAmount.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            this.txtAmount.Location = new Point(30, 150);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = RightToLeft.No;
            this.txtAmount.Size = new Size(380, 28);
            this.txtAmount.TabIndex = 5;
            this.txtAmount.Text = "100";
            this.txtAmount.TextAlign = HorizontalAlignment.Center;
            this.txtAmount.TextChanged += new EventHandler(this.OnInputChanged);
            //
            // btnSwap
            //
            this.btnSwap.Location = new Point(30, 198);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new Size(380, 38);
            this.btnSwap.TabIndex = 6;
            this.btnSwap.Text = "تبديل العملات ⇄";
            this.btnSwap.Click += new EventHandler(this.btnSwap_Click);
            //
            // lblTo
            //
            this.lblTo.Font = AppTheme.BodyFont;
            this.lblTo.ForeColor = AppTheme.TextPrimary;
            this.lblTo.Location = new Point(425, 254);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new Size(145, 34);
            this.lblTo.TabIndex = 7;
            this.lblTo.Text = "إلى عملة";
            this.lblTo.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbTo
            //
            this.cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new Point(30, 256);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.RightToLeft = RightToLeft.No;
            this.cmbTo.Size = new Size(380, 28);
            this.cmbTo.TabIndex = 8;
            this.cmbTo.SelectedIndexChanged += new EventHandler(this.OnInputChanged);
            //
            // lblResult
            //
            this.lblResult.Font = AppTheme.BodyFont;
            this.lblResult.ForeColor = AppTheme.TextPrimary;
            this.lblResult.Location = new Point(425, 306);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new Size(145, 34);
            this.lblResult.TabIndex = 9;
            this.lblResult.Text = "المبلغ بعد التحويل";
            this.lblResult.TextAlign = ContentAlignment.MiddleLeft;
            //
            // txtResult
            //
            this.txtResult.BackColor = Color.FromArgb(236, 242, 248);
            this.txtResult.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.txtResult.ForeColor = AppTheme.TextPrimary;
            this.txtResult.Location = new Point(30, 308);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.RightToLeft = RightToLeft.No;
            this.txtResult.Size = new Size(380, 28);
            this.txtResult.TabIndex = 10;
            this.txtResult.TextAlign = HorizontalAlignment.Center;
            //
            // btnConvert
            //
            this.btnConvert.Location = new Point(30, 360);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new Size(182, 42);
            this.btnConvert.TabIndex = 11;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.Click += new EventHandler(this.btnConvert_Click);
            //
            // btnAddFavorite
            //
            this.btnAddFavorite.Location = new Point(228, 360);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new Size(182, 42);
            this.btnAddFavorite.TabIndex = 12;
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.Click += new EventHandler(this.btnAddFavorite_Click);
            //
            // lblUnitRate
            //
            this.lblUnitRate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblUnitRate.ForeColor = AppTheme.TextPrimary;
            this.lblUnitRate.Location = new Point(30, 420);
            this.lblUnitRate.Name = "lblUnitRate";
            this.lblUnitRate.RightToLeft = RightToLeft.No;
            this.lblUnitRate.Size = new Size(380, 30);
            this.lblUnitRate.TabIndex = 13;
            this.lblUnitRate.Text = "-";
            this.lblUnitRate.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblValidation
            //
            this.lblValidation.Font = AppTheme.SmallFont;
            this.lblValidation.ForeColor = AppTheme.DangerButton;
            this.lblValidation.Location = new Point(30, 454);
            this.lblValidation.Name = "lblValidation";
            this.lblValidation.Size = new Size(540, 28);
            this.lblValidation.TabIndex = 14;
            this.lblValidation.Text = "";
            this.lblValidation.TextAlign = ContentAlignment.MiddleCenter;
            //
            // ConverterForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 560);
            this.Controls.Add(this.panelCenter);
            this.Name = "ConverterForm";
            this.Text = "تحويل العملات";
            this.panelCenter.ResumeLayout(false);
            this.panelCenter.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
