using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : BasePageForm
    {
        private readonly RateArchiveService _archiveService;
        private bool _isLoadingDates;

        public RatesForm(RateArchiveService archiveService)
        {
            if (archiveService == null)
            {
                throw new ArgumentNullException(nameof(archiveService));
            }

            _archiveService = archiveService;
            InitializeComponent();
            AppTheme.StylePrimaryButton(btnImport);
            AppTheme.StyleDataGridView(dgvRates);
            LoadDates(null);
        }

        public override void RefreshPageData()
        {
            DateTime? currentSelection = GetSelectedDate();
            LoadDates(currentSelection);
        }

        private DateTime? GetSelectedDate()
        {
            var option = cmbDates.SelectedItem as CurrencyDateOption;
            return option == null ? (DateTime?)null : option.Date;
        }

        private void LoadDates(DateTime? preferredDate)
        {
            _isLoadingDates = true;
            try
            {
                cmbDates.Items.Clear();
                List<DateTime> dates = _archiveService.GetAvailableDatesDescending();

                if (dates.Count == 0)
                {
                    dgvRates.DataSource = null;
                    lblSummary.Text = "لا توجد أسعار صرف متاحة حالياً.";
                    return;
                }

                int selectedIndex = 0;
                for (int i = 0; i < dates.Count; i++)
                {
                    cmbDates.Items.Add(new CurrencyDateOption(dates[i]));
                    if (preferredDate.HasValue && dates[i].Date == preferredDate.Value.Date)
                    {
                        selectedIndex = i;
                    }
                }

                cmbDates.SelectedIndex = selectedIndex;
            }
            finally
            {
                _isLoadingDates = false;
            }

            DisplaySelectedDateRates();
        }

        private void DisplaySelectedDateRates()
        {
            DateTime? selectedDate = GetSelectedDate();
            if (!selectedDate.HasValue)
            {
                dgvRates.DataSource = null;
                lblSummary.Text = "لا توجد أسعار صرف متاحة حالياً.";
                return;
            }

            ExchangeRateSnapshot snapshot = _archiveService.GetSnapshot(selectedDate.Value);
            if (snapshot == null)
            {
                dgvRates.DataSource = null;
                lblSummary.Text = "تعذّر العثور على أسعار لهذا التاريخ.";
                return;
            }

            List<CurrencyRateItem> rows = snapshot.ToRateItems();
            dgvRates.DataSource = null;
            dgvRates.DataSource = rows;

            string formattedDate = snapshot.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            lblSummary.Text = $"عدد العملات: {rows.Count}   |   تاريخ البيانات: \u200E{formattedDate}\u200E";
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDates)
            {
                return;
            }

            DisplaySelectedDateRates();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات أسعار الصرف (JSON)";
                dialog.Filter = "ملفات JSON (*.json)|*.json|كل الملفات (*.*)|*.*";
                dialog.Multiselect = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                ImportResult result = _archiveService.ImportFiles(dialog.FileNames);
                var message = new StringBuilder();

                if (result.ImportedCount > 0)
                {
                    message.AppendLine($"تم استيراد/تحديث {result.ImportedCount} ملف بنجاح.");
                    LoadDates(_archiveService.GetLatestDate());
                }

                if (result.Errors.Count > 0)
                {
                    if (message.Length > 0)
                    {
                        message.AppendLine();
                    }
                    message.AppendLine("الملفات التي تعذّر استيرادها:");
                    foreach (string error in result.Errors)
                    {
                        message.AppendLine("• " + error);
                    }
                }

                MessageBoxIcon icon = result.Errors.Count > 0
                    ? (result.ImportedCount > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Error)
                    : MessageBoxIcon.Information;

                MessageBox.Show(
                    message.ToString(),
                    "نتيجة استيراد JSON",
                    MessageBoxButtons.OK,
                    icon);
            }
        }
    }
}
