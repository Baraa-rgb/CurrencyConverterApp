using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : BasePageForm
    {
        private readonly RateArchiveService _archiveService;
        private readonly HistoryAnalysisService _historyService;
        private bool _datesInitialized;

        public HistoryForm(RateArchiveService archiveService, HistoryAnalysisService historyService)
        {
            if (archiveService == null) throw new ArgumentNullException(nameof(archiveService));
            if (historyService == null) throw new ArgumentNullException(nameof(historyService));

            _archiveService = archiveService;
            _historyService = historyService;
            InitializeComponent();
            AppTheme.StylePrimaryButton(btnShowChart);
            InitializeControls();
        }

        public override void RefreshPageData()
        {
            string prevCurrency = cmbCurrency.SelectedItem as string;
            LoadCurrencies(prevCurrency);

            if (!_datesInitialized)
            {
                ResetDateRangeToArchive();
            }

            if (_archiveService.HasData && cmbCurrency.SelectedItem != null)
            {
                RenderChart(false);
            }
        }

        private void InitializeControls()
        {
            LoadCurrencies(null);
            ResetDateRangeToArchive();
            RenderChart(false);
        }

        private void ResetDateRangeToArchive()
        {
            DateTime? earliest = _archiveService.GetEarliestDate();
            DateTime? latest = _archiveService.GetLatestDate();

            if (earliest.HasValue && latest.HasValue)
            {
                dtpFrom.Value = earliest.Value;
                dtpTo.Value = latest.Value;
                _datesInitialized = true;
            }
        }

        private void LoadCurrencies(string preferredCurrency)
        {
            cmbCurrency.Items.Clear();
            List<string> currencies = _archiveService.GetNonUsdCurrencies();

            foreach (string code in currencies)
            {
                cmbCurrency.Items.Add(code);
            }

            if (currencies.Count == 0)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(preferredCurrency) && currencies.Contains(preferredCurrency))
            {
                cmbCurrency.SelectedItem = preferredCurrency;
            }
            else if (currencies.Contains("ILS"))
            {
                cmbCurrency.SelectedItem = "ILS";
            }
            else
            {
                cmbCurrency.SelectedIndex = 0;
            }
        }

        private void ClearChart(string message)
        {
            chartHistory.Series["ExchangeRate"].Points.Clear();
            lblStats.Text = message;
        }

        private void RenderChart(bool showMessages)
        {
            if (!_archiveService.HasData)
            {
                ClearChart("لا توجد ملفات أسعار محمّلة حالياً.");
                if (showMessages)
                {
                    MessageBox.Show("لا توجد ملفات أسعار متاحة للتحليل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            string currency = cmbCurrency.SelectedItem as string;
            if (string.IsNullOrEmpty(currency))
            {
                ClearChart("يرجى اختيار عملة للتحليل.");
                return;
            }

            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                ClearChart("ترتيب الفترة الزمنية غير صحيح.");
                if (showMessages)
                {
                    MessageBox.Show(
                        "تاريخ البداية يجب أن يكون أسبق من أو مساوياً لتاريخ النهاية.",
                        "خطأ في الفترة الزمنية",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                HistoryStatistics stats = _historyService.Analyze(currency, fromDate, toDate);
                if (stats == null || stats.DaysCount == 0)
                {
                    ClearChart("لا توجد بيانات متاحة للعملة والفترة المحددة.");
                    if (showMessages)
                    {
                        MessageBox.Show(
                            "لا توجد بيانات متاحة للعملة والفترة الزمنية المحددة.",
                            "لا توجد بيانات",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    return;
                }

                Series series = chartHistory.Series["ExchangeRate"];
                series.Points.Clear();
                series.Name = "ExchangeRate";
                series.LegendText = currency;

                foreach (HistoryDataPoint point in stats.Points)
                {
                    int idx = series.Points.AddXY(point.ShortDateLabel, (double)point.Rate);
                    series.Points[idx].ToolTip = string.Format(
                        CultureInfo.InvariantCulture,
                        "{0:yyyy-MM-dd}: {1:0.0000} {2}",
                        point.Date,
                        point.Rate,
                        currency);
                }

                ChartArea area = chartHistory.ChartAreas["MainArea"];
                area.AxisX.Interval = stats.DaysCount <= 12 ? 1 : 0;
                area.AxisY.Title = $"{CurrencyCatalog.GetArabicName(currency)} لكل دولار";

                double minVal = (double)stats.MinRate;
                double maxVal = (double)stats.MaxRate;
                double range = maxVal - minVal;

                // اختيار خطوة واضحة لمحور الصادات حتى يظهر تغير السعر بوضوح
                double step;
                if (range <= 0.01) step = 0.005;
                else if (range <= 0.08) step = 0.01;
                else if (range <= 0.3) step = 0.05;
                else if (range <= 1.0) step = 0.1;
                else if (range <= 5.0) step = 0.5;
                else step = 1.0;

                double axisMin = Math.Max(0.0, Math.Floor((minVal - step * 0.5) / step) * step);
                double axisMax = Math.Ceiling((maxVal + step * 0.5) / step) * step;

                if (axisMax <= axisMin)
                {
                    axisMax = axisMin + step * 2.0;
                }

                area.AxisY.Interval = step;
                area.AxisY.Minimum = axisMin;
                area.AxisY.Maximum = axisMax;
                area.AxisY.LabelStyle.Format = step < 0.01 ? "0.000" : "0.00";
                area.RecalculateAxesScale();

                lblStats.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "عدد الأيام: {0}   |   أدنى سعر: {1:0.0000}   |   أعلى سعر: {2:0.0000}   |   المتوسط الحسابي: {3:0.0000}",
                    stats.DaysCount,
                    stats.MinRate,
                    stats.MaxRate,
                    stats.AverageRate);
            }
            catch (Exception ex)
            {
                ClearChart("حدث خطأ أثناء إنشاء الرسم البياني.");
                if (showMessages)
                {
                    MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            RenderChart(true);
        }
    }
}
