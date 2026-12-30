using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : BasePageForm
    {
        private readonly RateArchiveService _archiveService;
        private readonly ICurrencyConverter _converterService;
        private readonly IFavoriteService _favoriteService;
        private bool _isUpdatingControls;

        public ConverterForm(
            RateArchiveService archiveService,
            ICurrencyConverter converterService,
            IFavoriteService favoriteService)
        {
            if (archiveService == null) throw new ArgumentNullException(nameof(archiveService));
            if (converterService == null) throw new ArgumentNullException(nameof(converterService));
            if (favoriteService == null) throw new ArgumentNullException(nameof(favoriteService));

            _archiveService = archiveService;
            _converterService = converterService;
            _favoriteService = favoriteService;

            InitializeComponent();
            AppTheme.StylePrimaryButton(btnSwap);
            AppTheme.StylePrimaryButton(btnConvert);
            AppTheme.StyleSecondaryButton(btnAddFavorite);
            LoadCurrencies(null, null);
        }

        public override void RefreshPageData()
        {
            string prevFrom = cmbFrom.SelectedItem as string;
            string prevTo = cmbTo.SelectedItem as string;
            LoadCurrencies(prevFrom, prevTo);
        }

        public void SetPair(string fromCurrency, string toCurrency)
        {
            LoadCurrencies(fromCurrency, toCurrency);
            PerformConversion(false);
        }

        private void LoadCurrencies(string preferredFrom, string preferredTo)
        {
            _isUpdatingControls = true;
            try
            {
                cmbFrom.Items.Clear();
                cmbTo.Items.Clear();

                ExchangeRateSnapshot latest = _archiveService.GetLatestSnapshot();
                if (latest == null)
                {
                    lblLatestDate.Text = "أحدث تاريخ للأسعار: غير متوفر";
                    txtResult.Text = string.Empty;
                    lblUnitRate.Text = "-";
                    lblValidation.Text = "لا توجد ملفات أسعار محمّلة حالياً.";
                    return;
                }

                string dateText = latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                lblLatestDate.Text = $"أحدث تاريخ للأسعار: \u200E{dateText}\u200E";

                var codes = new List<string>(latest.Rates.Keys);
                foreach (string code in codes)
                {
                    cmbFrom.Items.Add(code);
                    cmbTo.Items.Add(code);
                }

                string fromTarget = !string.IsNullOrWhiteSpace(preferredFrom) && codes.Contains(preferredFrom)
                    ? preferredFrom
                    : (codes.Contains("USD") ? "USD" : codes[0]);

                string toTarget = !string.IsNullOrWhiteSpace(preferredTo) && codes.Contains(preferredTo)
                    ? preferredTo
                    : (codes.Contains("ILS") ? "ILS" : (codes.Count > 1 ? codes[1] : codes[0]));

                cmbFrom.SelectedItem = fromTarget;
                cmbTo.SelectedItem = toTarget;
            }
            finally
            {
                _isUpdatingControls = false;
            }

            PerformConversion(false);
        }

        private bool TryParseAmount(out decimal amount, out string errorMessage)
        {
            amount = 0m;
            errorMessage = null;

            string raw = txtAmount.Text == null ? string.Empty : txtAmount.Text.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                errorMessage = "يرجى إدخال المبلغ المطلوب تحويله.";
                return false;
            }

            // منع تفسير الفاصلة (,) كفاصل آلاف مثل 1,5 -> 15
            var styles = NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite |
                         NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            bool parsed = decimal.TryParse(raw, styles, CultureInfo.InvariantCulture, out amount);

            if (!parsed)
            {
                errorMessage = "يرجى إدخال قيمة رقمية صالحة للمبلغ.";
                return false;
            }

            if (amount < 0m)
            {
                errorMessage = "المبلغ لا يمكن أن يكون قيمة سالبة.";
                return false;
            }

            return true;
        }

        private void PerformConversion(bool showMessageOnError)
        {
            if (_isUpdatingControls)
            {
                return;
            }

            lblValidation.Text = string.Empty;

            if (!_archiveService.HasData)
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = "-";
                lblValidation.Text = "لا توجد أسعار صرف متاحة حالياً.";
                if (showMessageOnError)
                {
                    MessageBox.Show(lblValidation.Text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            string fromCode = cmbFrom.SelectedItem as string;
            string toCode = cmbTo.SelectedItem as string;
            if (string.IsNullOrEmpty(fromCode) || string.IsNullOrEmpty(toCode))
            {
                return;
            }

            decimal amount;
            string validationError;
            if (!TryParseAmount(out amount, out validationError))
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = "-";
                lblValidation.Text = validationError;
                if (showMessageOnError)
                {
                    MessageBox.Show(validationError, "مدخل غير صالح", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAmount.Focus();
                }
                return;
            }

            try
            {
                decimal unitRate;
                decimal converted = _converterService.Convert(amount, fromCode, toCode, out unitRate);

                txtResult.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "{0:0.0000} {1}",
                    converted,
                    toCode);

                lblUnitRate.Text = string.Format(
                    CultureInfo.InvariantCulture,
                    "1 {0} = {1:0.000000} {2}",
                    fromCode,
                    unitRate,
                    toCode);
            }
            catch (Exception ex)
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = "-";
                lblValidation.Text = ex.Message;
                if (showMessageOnError)
                {
                    MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void OnInputChanged(object sender, EventArgs e)
        {
            PerformConversion(false);
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            PerformConversion(true);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            _isUpdatingControls = true;
            try
            {
                object temp = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = temp;
            }
            finally
            {
                _isUpdatingControls = false;
            }

            PerformConversion(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string fromCode = cmbFrom.SelectedItem as string;
            string toCode = cmbTo.SelectedItem as string;

            if (string.IsNullOrEmpty(fromCode) || string.IsNullOrEmpty(toCode))
            {
                MessageBox.Show(
                    "يرجى اختيار العملتين أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (_favoriteService.Add(fromCode, toCode))
            {
                MessageBox.Show(
                    $"تمت إضافة الزوج ({fromCode} ← {toCode}) إلى المفضلة.",
                    "تمت الإضافة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    $"الزوج ({fromCode} ← {toCode}) موجود مسبقاً في المفضلة.",
                    "زوج مكرر",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
