using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private const int SidebarExpandedWidth = 220;
        private const int SidebarCollapsedWidth = 58;

        private readonly RateArchiveService _archiveService;
        private readonly IFavoriteService _favoriteService;

        private readonly HomeForm _homeForm;
        private readonly RatesForm _ratesForm;
        private readonly ConverterForm _converterForm;
        private readonly FavoritesForm _favoritesForm;
        private readonly HistoryForm _historyForm;

        private readonly List<Button> _navButtons;
        private readonly Dictionary<Button, Tuple<string, string>> _buttonLabels;

        private BasePageForm _activePage;
        private Button _activeButton;
        private bool _isSidebarExpanded = true;

        public event EventHandler LogoutRequested;

        public MainForm(
            RateArchiveService archiveService,
            ICurrencyConverter converterService,
            IFavoriteService favoriteService,
            HistoryAnalysisService historyService)
        {
            if (archiveService == null) throw new ArgumentNullException(nameof(archiveService));
            if (converterService == null) throw new ArgumentNullException(nameof(converterService));
            if (favoriteService == null) throw new ArgumentNullException(nameof(favoriteService));
            if (historyService == null) throw new ArgumentNullException(nameof(historyService));

            _archiveService = archiveService;
            _favoriteService = favoriteService;

            InitializeComponent();
            ConfigureSidebarButtons();

            _homeForm = new HomeForm(_archiveService);
            _ratesForm = new RatesForm(_archiveService);
            _converterForm = new ConverterForm(_archiveService, converterService, _favoriteService);
            _favoritesForm = new FavoritesForm(_favoriteService);
            _historyForm = new HistoryForm(_archiveService, historyService);

            _favoritesForm.PairSelected += OnFavoritePairSelected;
            _archiveService.ArchiveChanged += OnArchiveChanged;

            _navButtons = new List<Button>
            {
                btnHome,
                btnRates,
                btnConverter,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            // (النص الكامل عند التوسيع، الرمز المختصر عند الطي)
            _buttonLabels = new Dictionary<Button, Tuple<string, string>>
            {
                { btnToggleMenu, Tuple.Create("القائمة", "☰") },
                { btnHome, Tuple.Create("الرئيسية", "⌂") },
                { btnRates, Tuple.Create("أسعار العملات", "$") },
                { btnConverter, Tuple.Create("تحويل العملات", "⇄") },
                { btnFavorites, Tuple.Create("المفضلة", "★") },
                { btnHistory, Tuple.Create("التحليل التاريخي", "↗") },
                { btnLogout, Tuple.Create("تسجيل الخروج", "↩") }
            };

            ApplySidebarToolTips();
            panelSidebar.PerformLayout();
            ShowPage(_homeForm, btnHome);
            this.Load += (s, e) => HighlightActiveButton(_activeButton);
        }

        private void ConfigureSidebarButtons()
        {
            Button[] allButtons =
            {
                btnToggleMenu,
                btnHome,
                btnRates,
                btnConverter,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            foreach (Button btn in allButtons)
            {
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = AppTheme.SidebarBackground;
                btn.ForeColor = Color.White;
                btn.Font = AppTheme.SidebarFont;
                btn.Padding = new Padding(10, 0, 18, 0);
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Cursor = Cursors.Hand;
                btn.UseVisualStyleBackColor = false;
                btn.Paint += SidebarButton_Paint;
            }

            btnToggleMenu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        }

        private void ApplySidebarToolTips()
        {
            foreach (var entry in _buttonLabels)
            {
                sidebarToolTip.SetToolTip(entry.Key, entry.Value.Item1);
            }
        }

        private void OnArchiveChanged(object sender, EventArgs e)
        {
            // تحديث بيانات الصفحة النشطة والصفحات الأخرى عند استيراد ملفات JSON جديدة
            _homeForm.RefreshPageData();
            _converterForm.RefreshPageData();
            _historyForm.RefreshPageData();
        }

        private void OnFavoritePairSelected(string fromCurrency, string toCurrency)
        {
            _converterForm.SetPair(fromCurrency, toCurrency);
            ShowPage(_converterForm, btnConverter);
        }

        private void ShowPage(BasePageForm page, Button navButton)
        {
            if (page == null)
            {
                return;
            }

            if (_activePage != page)
            {
                panelContent.SuspendLayout();
                try
                {
                    if (_activePage != null)
                    {
                        _activePage.Hide();
                        panelContent.Controls.Remove(_activePage);
                    }

                    page.TopLevel = false;
                    page.FormBorderStyle = FormBorderStyle.None;
                    page.Dock = DockStyle.Fill;
                    panelContent.Controls.Add(page);
                    page.Show();
                    _activePage = page;
                }
                finally
                {
                    panelContent.ResumeLayout(true);
                }
            }

            // استدعاء متعدد الأشكال لتحديث بيانات الشاشة المعروضة
            page.RefreshPageData();
            HighlightActiveButton(navButton);
        }

        private void HighlightActiveButton(Button activeButton)
        {
            _activeButton = activeButton;

            foreach (Button btn in _navButtons)
            {
                btn.BackColor = btn == activeButton
                    ? AppTheme.SidebarActive
                    : AppTheme.SidebarBackground;
                btn.Invalidate();
            }
        }

        private void SidebarButton_Paint(object sender, PaintEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn == _activeButton)
            {
                using (var brush = new SolidBrush(AppTheme.SidebarIndicator))
                {
                    e.Graphics.FillRectangle(brush, btn.Width - 6, 0, 6, btn.Height);
                }
            }
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            _isSidebarExpanded = !_isSidebarExpanded;
            panelSidebar.SuspendLayout();
            try
            {
                panelSidebar.Width = _isSidebarExpanded ? SidebarExpandedWidth : SidebarCollapsedWidth;

                foreach (var entry in _buttonLabels)
                {
                    Button btn = entry.Key;
                    btn.Text = _isSidebarExpanded ? entry.Value.Item1 : entry.Value.Item2;
                    btn.TextAlign = _isSidebarExpanded
                        ? ContentAlignment.MiddleLeft
                        : ContentAlignment.MiddleCenter;
                    btn.Padding = _isSidebarExpanded
                        ? new Padding(10, 0, 18, 0)
                        : new Padding(0);
                }

                HighlightActiveButton(_activeButton);
            }
            finally
            {
                panelSidebar.ResumeLayout(true);
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPage(_homeForm, btnHome);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            ShowPage(_ratesForm, btnRates);
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            ShowPage(_converterForm, btnConverter);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            ShowPage(_favoritesForm, btnFavorites);
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPage(_historyForm, btnHistory);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "هل تريد تسجيل الخروج؟ سيتم مسح قائمة المفضلة المؤقتة.",
                "تأكيد تسجيل الخروج",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            _favoriteService.Clear();

            var handler = LogoutRequested;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }

            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _archiveService.ArchiveChanged -= OnArchiveChanged;
            _favoritesForm.PairSelected -= OnFavoritePairSelected;

            _homeForm.Dispose();
            _ratesForm.Dispose();
            _converterForm.Dispose();
            _favoritesForm.Dispose();
            _historyForm.Dispose();

            base.OnFormClosed(e);
        }
    }
}
