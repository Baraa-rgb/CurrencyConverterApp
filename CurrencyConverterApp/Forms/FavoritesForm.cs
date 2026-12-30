using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Helpers;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : BasePageForm
    {
        private readonly IFavoriteService _favoriteService;

        public event Action<string, string> PairSelected;

        public FavoritesForm(IFavoriteService favoriteService)
        {
            if (favoriteService == null)
            {
                throw new ArgumentNullException(nameof(favoriteService));
            }

            _favoriteService = favoriteService;
            InitializeComponent();
            AppTheme.StylePrimaryButton(btnUsePair);
            AppTheme.StyleSecondaryButton(btnDelete);
            AppTheme.StyleDataGridView(dgvFavorites);
            RefreshPageData();
        }

        public override void RefreshPageData()
        {
            IReadOnlyList<Tuple<string, string>> pairs = _favoriteService.GetAll();
            var items = new List<FavoritePairItem>(pairs.Count);

            foreach (var pair in pairs)
            {
                items.Add(new FavoritePairItem(pair.Item1, pair.Item2));
            }

            dgvFavorites.DataSource = null;
            dgvFavorites.DataSource = items;

            if (items.Count == 0)
            {
                lblHint.Text = "لا توجد أزواج مفضلة حالياً. أضف أزواجاً من شاشة تحويل العملات.";
            }
            else
            {
                lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
            }
        }

        private FavoritePairItem GetSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
            {
                return null;
            }

            return dgvFavorites.CurrentRow.DataBoundItem as FavoritePairItem;
        }

        private void UseSelectedPair()
        {
            FavoritePairItem selected = GetSelectedPair();
            if (selected == null)
            {
                MessageBox.Show(
                    "يرجى اختيار زوج عملات من الجدول أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var handler = PairSelected;
            if (handler != null)
            {
                handler(selected.FromCurrency, selected.ToCurrency);
            }
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FavoritePairItem selected = GetSelectedPair();
            if (selected == null)
            {
                MessageBox.Show(
                    "يرجى اختيار الزوج المراد حذفه من الجدول أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            _favoriteService.Remove(selected.FromCurrency, selected.ToCurrency);
            RefreshPageData();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // تجاهل النقر المزدوج على رؤوس الأعمدة أو خارج الصفوف
            if (e.RowIndex < 0)
            {
                return;
            }

            var pair = dgvFavorites.Rows[e.RowIndex].DataBoundItem as FavoritePairItem;
            if (pair == null)
            {
                return;
            }

            var handler = PairSelected;
            if (handler != null)
            {
                handler(pair.FromCurrency, pair.ToCurrency);
            }
        }
    }
}
