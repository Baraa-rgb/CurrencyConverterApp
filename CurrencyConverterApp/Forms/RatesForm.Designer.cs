using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelToolbar;
        private Label lblDate;
        private ComboBox cmbDates;
        private Button btnImport;
        private Panel panelGridContainer;
        private DataGridView dgvRates;
        private DataGridViewTextBoxColumn colCode;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colRate;
        private Panel panelFooter;
        private Label lblSummary;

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
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.panelToolbar = new Panel();
            this.lblDate = new Label();
            this.cmbDates = new ComboBox();
            this.btnImport = new Button();
            this.panelGridContainer = new Panel();
            this.dgvRates = new DataGridView();
            this.colCode = new DataGridViewTextBoxColumn();
            this.colName = new DataGridViewTextBoxColumn();
            this.colRate = new DataGridViewTextBoxColumn();
            this.panelFooter = new Panel();
            this.lblSummary = new Label();
            this.panelHeader.SuspendLayout();
            this.panelToolbar.SuspendLayout();
            this.panelGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.Size = new Size(800, 64);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new Padding(28, 16, 28, 6);
            //
            // lblTitle
            //
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Font = AppTheme.TitleFont;
            this.lblTitle.ForeColor = AppTheme.TextPrimary;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "أسعار العملات اليومية";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelToolbar
            //
            this.panelToolbar.Size = new Size(800, 58);
            this.panelToolbar.Controls.Add(this.btnImport);
            this.panelToolbar.Controls.Add(this.cmbDates);
            this.panelToolbar.Controls.Add(this.lblDate);
            this.panelToolbar.Dock = DockStyle.Top;
            this.panelToolbar.Name = "panelToolbar";
            this.panelToolbar.Padding = new Padding(28, 8, 28, 8);
            //
            // lblDate
            //
            this.lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblDate.Font = AppTheme.BodyFont;
            this.lblDate.ForeColor = AppTheme.TextPrimary;
            this.lblDate.Location = new Point(710, 12);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new Size(62, 32);
            this.lblDate.TabIndex = 0;
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbDates
            //
            this.cmbDates.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDates.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new Point(525, 13);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.RightToLeft = RightToLeft.No;
            this.cmbDates.Size = new Size(175, 28);
            this.cmbDates.TabIndex = 1;
            this.cmbDates.SelectedIndexChanged += new EventHandler(this.cmbDates_SelectedIndexChanged);
            //
            // btnImport
            //
            this.btnImport.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnImport.Location = new Point(28, 9);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new Size(185, 38);
            this.btnImport.TabIndex = 2;
            this.btnImport.Text = "استيراد JSON";
            this.btnImport.Click += new EventHandler(this.btnImport_Click);
            //
            // panelGridContainer
            //
            this.panelGridContainer.Controls.Add(this.dgvRates);
            this.panelGridContainer.Dock = DockStyle.Fill;
            this.panelGridContainer.Name = "panelGridContainer";
            this.panelGridContainer.Padding = new Padding(28, 6, 28, 6);
            //
            // dgvRates
            //
            this.dgvRates.Columns.AddRange(new DataGridViewColumn[] {
                this.colCode,
                this.colName,
                this.colRate
            });
            this.dgvRates.Dock = DockStyle.Fill;
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.TabIndex = 0;
            //
            // colCode
            //
            this.colCode.DataPropertyName = "Code";
            this.colCode.FillWeight = 28F;
            this.colCode.HeaderText = "الرمز";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            //
            // colName
            //
            this.colName.DataPropertyName = "CurrencyName";
            this.colName.FillWeight = 42F;
            this.colName.HeaderText = "العملة";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            //
            // colRate
            //
            this.colRate.DataPropertyName = "RatePerUsd";
            this.colRate.DefaultCellStyle.Format = "0.0000";
            this.colRate.FillWeight = 30F;
            this.colRate.HeaderText = "لكل دولار";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.lblSummary);
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.Height = 46;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new Padding(28, 4, 28, 10);
            //
            // lblSummary
            //
            this.lblSummary.Dock = DockStyle.Fill;
            this.lblSummary.Font = AppTheme.BodyFont;
            this.lblSummary.ForeColor = AppTheme.TextSecondary;
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Text = "عدد العملات: 0";
            this.lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            //
            // RatesForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 560);
            this.Controls.Add(this.panelGridContainer);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelToolbar);
            this.Controls.Add(this.panelHeader);
            this.Name = "RatesForm";
            this.Text = "أسعار العملات";
            this.panelHeader.ResumeLayout(false);
            this.panelToolbar.ResumeLayout(false);
            this.panelGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
