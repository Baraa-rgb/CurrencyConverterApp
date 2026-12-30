using System.Windows.Forms;
using CurrencyConverterApp.Helpers;

namespace CurrencyConverterApp.Forms
{
    public class BasePageForm : Form
    {
        public BasePageForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
            BackColor = AppTheme.PageBackground;
            Font = AppTheme.BodyFont;
            FormBorderStyle = FormBorderStyle.None;
            TopLevel = false;
            DoubleBuffered = true;
        }

        public virtual void RefreshPageData()
        {
        }
    }
}
