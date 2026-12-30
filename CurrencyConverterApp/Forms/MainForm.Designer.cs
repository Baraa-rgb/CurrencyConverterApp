using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelSidebar;
        private Panel panelContent;
        private Button btnToggleMenu;
        private Button btnHome;
        private Button btnRates;
        private Button btnConverter;
        private Button btnFavorites;
        private Button btnHistory;
        private Button btnLogout;
        private ToolTip sidebarToolTip;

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
            this.components = new System.ComponentModel.Container();
            this.panelSidebar = new Panel();
            this.btnLogout = new Button();
            this.btnHistory = new Button();
            this.btnFavorites = new Button();
            this.btnConverter = new Button();
            this.btnRates = new Button();
            this.btnHome = new Button();
            this.btnToggleMenu = new Button();
            this.panelContent = new Panel();
            this.sidebarToolTip = new ToolTip(this.components);
            this.panelSidebar.SuspendLayout();
            this.SuspendLayout();
            //
            // panelSidebar
            //
            this.panelSidebar.BackColor = AppTheme.SidebarBackground;
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnHistory);
            this.panelSidebar.Controls.Add(this.btnFavorites);
            this.panelSidebar.Controls.Add(this.btnConverter);
            this.panelSidebar.Controls.Add(this.btnRates);
            this.panelSidebar.Controls.Add(this.btnHome);
            this.panelSidebar.Controls.Add(this.btnToggleMenu);
            this.panelSidebar.Dock = DockStyle.Right;
            this.panelSidebar.Location = new Point(820, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new Size(220, 620);
            this.panelSidebar.TabIndex = 0;
            //
            // btnToggleMenu
            //
            this.btnToggleMenu.Dock = DockStyle.Top;
            this.btnToggleMenu.Location = new Point(0, 0);
            this.btnToggleMenu.Name = "btnToggleMenu";
            this.btnToggleMenu.Size = new Size(220, 58);
            this.btnToggleMenu.TabIndex = 0;
            this.btnToggleMenu.Text = "القائمة";
            this.btnToggleMenu.UseVisualStyleBackColor = true;
            this.btnToggleMenu.Click += new EventHandler(this.btnToggleMenu_Click);
            //
            // btnHome
            //
            this.btnHome.Dock = DockStyle.Top;
            this.btnHome.Location = new Point(0, 58);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new Size(220, 52);
            this.btnHome.TabIndex = 1;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = true;
            this.btnHome.Click += new EventHandler(this.btnHome_Click);
            //
            // btnRates
            //
            this.btnRates.Dock = DockStyle.Top;
            this.btnRates.Location = new Point(0, 110);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new Size(220, 52);
            this.btnRates.TabIndex = 2;
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = true;
            this.btnRates.Click += new EventHandler(this.btnRates_Click);
            //
            // btnConverter
            //
            this.btnConverter.Dock = DockStyle.Top;
            this.btnConverter.Location = new Point(0, 162);
            this.btnConverter.Name = "btnConverter";
            this.btnConverter.Size = new Size(220, 52);
            this.btnConverter.TabIndex = 3;
            this.btnConverter.Text = "تحويل العملات";
            this.btnConverter.UseVisualStyleBackColor = true;
            this.btnConverter.Click += new EventHandler(this.btnConverter_Click);
            //
            // btnFavorites
            //
            this.btnFavorites.Dock = DockStyle.Top;
            this.btnFavorites.Location = new Point(0, 214);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new Size(220, 52);
            this.btnFavorites.TabIndex = 4;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = true;
            this.btnFavorites.Click += new EventHandler(this.btnFavorites_Click);
            //
            // btnHistory
            //
            this.btnHistory.Dock = DockStyle.Top;
            this.btnHistory.Location = new Point(0, 266);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new Size(220, 52);
            this.btnHistory.TabIndex = 5;
            this.btnHistory.Text = "التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = true;
            this.btnHistory.Click += new EventHandler(this.btnHistory_Click);
            //
            // btnLogout
            //
            this.btnLogout.Dock = DockStyle.Top;
            this.btnLogout.Location = new Point(0, 318);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new Size(220, 52);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new EventHandler(this.btnLogout_Click);
            //
            // panelContent
            //
            this.panelContent.BackColor = AppTheme.PageBackground;
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.Location = new Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new Size(820, 620);
            this.panelContent.TabIndex = 1;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = AppTheme.PageBackground;
            this.ClientSize = new Size(1040, 620);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelSidebar);
            this.Font = AppTheme.BodyFont;
            this.MinimumSize = new Size(920, 560);
            this.Name = "MainForm";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.panelSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
