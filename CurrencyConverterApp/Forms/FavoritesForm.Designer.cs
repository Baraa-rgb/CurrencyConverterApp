using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelActions;
        private Button btnUsePair;
        private Button btnDelete;
        private Panel panelGridContainer;
        private DataGridView dgvFavorites;
        private DataGridViewTextBoxColumn colFrom;
        private DataGridViewTextBoxColumn colTo;
        private Panel panelFooter;
        private Label lblHint;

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
            this.panelActions = new Panel();
            this.btnUsePair = new Button();
            this.btnDelete = new Button();
            this.panelGridContainer = new Panel();
            this.dgvFavorites = new DataGridView();
            this.colFrom = new DataGridViewTextBoxColumn();
            this.colTo = new DataGridViewTextBoxColumn();
            this.panelFooter = new Panel();
            this.lblHint = new Label();
            this.panelHeader.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.panelGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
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
            this.lblTitle.Text = "التحويلات المفضلة";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelActions
            //
            this.panelActions.Size = new Size(800, 56);
            this.panelActions.Controls.Add(this.btnDelete);
            this.panelActions.Controls.Add(this.btnUsePair);
            this.panelActions.Dock = DockStyle.Top;
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new Padding(28, 6, 28, 8);
            //
            // btnUsePair
            //
            this.btnUsePair.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnUsePair.Location = new Point(552, 8);
            this.btnUsePair.Name = "btnUsePair";
            this.btnUsePair.Size = new Size(220, 38);
            this.btnUsePair.TabIndex = 0;
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.Click += new EventHandler(this.btnUsePair_Click);
            //
            // btnDelete
            //
            this.btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.btnDelete.Location = new Point(316, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new Size(220, 38);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.Click += new EventHandler(this.btnDelete_Click);
            //
            // panelGridContainer
            //
            this.panelGridContainer.Controls.Add(this.dgvFavorites);
            this.panelGridContainer.Dock = DockStyle.Fill;
            this.panelGridContainer.Name = "panelGridContainer";
            this.panelGridContainer.Padding = new Padding(28, 6, 28, 6);
            //
            // dgvFavorites
            //
            this.dgvFavorites.Columns.AddRange(new DataGridViewColumn[] {
                this.colFrom,
                this.colTo
            });
            this.dgvFavorites.Dock = DockStyle.Fill;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.TabIndex = 0;
            this.dgvFavorites.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);
            //
            // colFrom
            //
            this.colFrom.DataPropertyName = "FromCurrency";
            this.colFrom.FillWeight = 50F;
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            //
            // colTo
            //
            this.colTo.DataPropertyName = "ToCurrency";
            this.colTo.FillWeight = 50F;
            this.colTo.HeaderText = "إلى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.lblHint);
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.Height = 48;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new Padding(28, 4, 28, 12);
            //
            // lblHint
            //
            this.lblHint.Dock = DockStyle.Fill;
            this.lblHint.Font = AppTheme.BodyFont;
            this.lblHint.ForeColor = AppTheme.TextSecondary;
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FavoritesForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 560);
            this.Controls.Add(this.panelGridContainer);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this.panelHeader);
            this.Name = "FavoritesForm";
            this.Text = "المفضلة";
            this.panelHeader.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.panelGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
