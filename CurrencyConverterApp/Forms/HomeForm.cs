using System;
using System.Globalization;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HomeForm : BasePageForm
    {
        private readonly RateArchiveService _archiveService;

        public HomeForm(RateArchiveService archiveService)
        {
            _archiveService = archiveService;
            InitializeComponent();
            RefreshPageData();
        }

        public override void RefreshPageData()
        {
            if (_archiveService == null || !_archiveService.HasData)
            {
                lblStatus.Text = "لا توجد ملفات أسعار محمّلة حالياً. يمكنك الاستيراد من شاشة أسعار العملات.";
                return;
            }

            DateTime? latest = _archiveService.GetLatestDate();
            string latestText = latest.HasValue
                ? latest.Value.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture)
                : "-";

            lblStatus.Text = $"عدد الأيام المتاحة: {_archiveService.DaysCount}   |   أحدث تاريخ للأسعار: \u200E{latestText}\u200E";
        }
    }
}
