using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelFilters;
        private Label lblFromDate;
        private DateTimePicker dtpFrom;
        private Label lblToDate;
        private DateTimePicker dtpTo;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Button btnShowChart;
        private Panel panelChartContainer;
        private Chart chartHistory;
        private Panel panelFooter;
        private Label lblStats;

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
            ChartArea chartArea = new ChartArea("MainArea");
            Series series = new Series("ExchangeRate");
            this.panelHeader = new Panel();
            this.lblTitle = new Label();
            this.panelFilters = new Panel();
            this.lblFromDate = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblToDate = new Label();
            this.dtpTo = new DateTimePicker();
            this.lblCurrency = new Label();
            this.cmbCurrency = new ComboBox();
            this.btnShowChart = new Button();
            this.panelChartContainer = new Panel();
            this.chartHistory = new Chart();
            this.panelFooter = new Panel();
            this.lblStats = new Label();
            this.panelHeader.SuspendLayout();
            this.panelFilters.SuspendLayout();
            this.panelChartContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            //
            // panelHeader
            //
            this.panelHeader.Size = new Size(800, 58);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new Padding(28, 12, 28, 4);
            //
            // lblTitle
            //
            this.lblTitle.Dock = DockStyle.Fill;
            this.lblTitle.Font = AppTheme.TitleFont;
            this.lblTitle.ForeColor = AppTheme.TextPrimary;
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "التحليل التاريخي مقابل الدولار";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // panelFilters
            //
            this.panelFilters.Size = new Size(800, 96);
            this.panelFilters.Controls.Add(this.btnShowChart);
            this.panelFilters.Controls.Add(this.cmbCurrency);
            this.panelFilters.Controls.Add(this.lblCurrency);
            this.panelFilters.Controls.Add(this.dtpTo);
            this.panelFilters.Controls.Add(this.lblToDate);
            this.panelFilters.Controls.Add(this.dtpFrom);
            this.panelFilters.Controls.Add(this.lblFromDate);
            this.panelFilters.Dock = DockStyle.Top;
            this.panelFilters.Name = "panelFilters";
            //
            // lblFromDate
            //
            this.lblFromDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblFromDate.Font = AppTheme.BodyFont;
            this.lblFromDate.ForeColor = AppTheme.TextPrimary;
            this.lblFromDate.Location = new Point(692, 10);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new Size(80, 30);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "من تاريخ";
            this.lblFromDate.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dtpFrom
            //
            this.dtpFrom.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.dtpFrom.CustomFormat = "dd-MM-yyyy";
            this.dtpFrom.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.dtpFrom.Format = DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new Point(455, 11);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.RightToLeft = RightToLeft.No;
            this.dtpFrom.Size = new Size(225, 26);
            this.dtpFrom.TabIndex = 1;
            //
            // lblToDate
            //
            this.lblToDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.lblToDate.Font = AppTheme.BodyFont;
            this.lblToDate.ForeColor = AppTheme.TextPrimary;
            this.lblToDate.Location = new Point(692, 50);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new Size(80, 30);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "إلى تاريخ";
            this.lblToDate.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dtpTo
            //
            this.dtpTo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            this.dtpTo.CustomFormat = "dd-MM-yyyy";
            this.dtpTo.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular);
            this.dtpTo.Format = DateTimePickerFormat.Custom;
            this.dtpTo.Location = new Point(455, 51);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.RightToLeft = RightToLeft.No;
            this.dtpTo.Size = new Size(225, 26);
            this.dtpTo.TabIndex = 3;
            //
            // lblCurrency
            //
            this.lblCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.lblCurrency.Font = AppTheme.BodyFont;
            this.lblCurrency.ForeColor = AppTheme.TextPrimary;
            this.lblCurrency.Location = new Point(208, 10);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new Size(64, 30);
            this.lblCurrency.TabIndex = 4;
            this.lblCurrency.Text = "العملة";
            this.lblCurrency.TextAlign = ContentAlignment.MiddleLeft;
            //
            // cmbCurrency
            //
            this.cmbCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurrency.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.cmbCurrency.FormattingEnabled = true;
            this.cmbCurrency.Location = new Point(28, 11);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.RightToLeft = RightToLeft.No;
            this.cmbCurrency.Size = new Size(174, 27);
            this.cmbCurrency.TabIndex = 5;
            //
            // btnShowChart
            //
            this.btnShowChart.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            this.btnShowChart.Location = new Point(28, 49);
            this.btnShowChart.Name = "btnShowChart";
            this.btnShowChart.Size = new Size(244, 36);
            this.btnShowChart.TabIndex = 6;
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.Click += new EventHandler(this.btnShowChart_Click);
            //
            // panelChartContainer
            //
            this.panelChartContainer.Controls.Add(this.chartHistory);
            this.panelChartContainer.Dock = DockStyle.Fill;
            this.panelChartContainer.Name = "panelChartContainer";
            this.panelChartContainer.Padding = new Padding(28, 8, 28, 6);
            //
            // chartHistory
            //
            this.chartHistory.BackColor = Color.White;
            this.chartHistory.BorderlineColor = AppTheme.BorderColor;
            this.chartHistory.BorderlineDashStyle = ChartDashStyle.Solid;
            this.chartHistory.BorderlineWidth = 1;
            chartArea.BackColor = Color.White;
            chartArea.AxisX.MajorGrid.Enabled = false;
            chartArea.AxisX.LineColor = Color.FromArgb(130, 145, 160);
            chartArea.AxisX.LabelStyle.Font = AppTheme.SmallFont;
            chartArea.AxisX.LabelStyle.ForeColor = AppTheme.TextSecondary;
            chartArea.AxisX.Title = "التاريخ";
            chartArea.AxisX.TitleFont = AppTheme.SmallFont;
            chartArea.AxisX.TitleForeColor = AppTheme.TextSecondary;
            chartArea.AxisY.MajorGrid.LineColor = Color.FromArgb(228, 234, 240);
            chartArea.AxisY.LineColor = Color.FromArgb(130, 145, 160);
            chartArea.AxisY.LabelStyle.Font = AppTheme.SmallFont;
            chartArea.AxisY.LabelStyle.ForeColor = AppTheme.TextSecondary;
            chartArea.AxisY.Title = "لكل دولار أمريكي";
            chartArea.AxisY.TitleFont = AppTheme.SmallFont;
            chartArea.AxisY.TitleForeColor = AppTheme.TextSecondary;
            this.chartHistory.ChartAreas.Add(chartArea);
            this.chartHistory.Dock = DockStyle.Fill;
            this.chartHistory.Name = "chartHistory";
            this.chartHistory.RightToLeft = RightToLeft.No;
            series.BorderWidth = 3;
            series.ChartArea = "MainArea";
            series.ChartType = SeriesChartType.Line;
            series.Color = AppTheme.PrimaryButton;
            series.MarkerColor = AppTheme.SidebarBackground;
            series.MarkerSize = 8;
            series.MarkerStyle = MarkerStyle.Circle;
            series.ToolTip = "#VALX : #VALY{0.0000}";
            this.chartHistory.Series.Add(series);
            this.chartHistory.TabIndex = 0;
            //
            // panelFooter
            //
            this.panelFooter.Controls.Add(this.lblStats);
            this.panelFooter.Dock = DockStyle.Bottom;
            this.panelFooter.Height = 46;
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Padding = new Padding(28, 4, 28, 12);
            //
            // lblStats
            //
            this.lblStats.Dock = DockStyle.Fill;
            this.lblStats.Font = AppTheme.BodyFont;
            this.lblStats.ForeColor = AppTheme.TextSecondary;
            this.lblStats.Name = "lblStats";
            this.lblStats.Text = "";
            this.lblStats.TextAlign = ContentAlignment.MiddleCenter;
            //
            // HistoryForm
            //
            this.AutoScaleDimensions = new SizeF(7F, 17F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 560);
            this.Controls.Add(this.panelChartContainer);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelFilters);
            this.Controls.Add(this.panelHeader);
            this.Name = "HistoryForm";
            this.Text = "التحليل التاريخي";
            this.panelHeader.ResumeLayout(false);
            this.panelFilters.ResumeLayout(false);
            this.panelChartContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
