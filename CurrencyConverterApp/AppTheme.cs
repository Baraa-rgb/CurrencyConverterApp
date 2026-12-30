using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Helpers
{
    public static class AppTheme
    {
        public static readonly Color SidebarBackground = Color.FromArgb(30, 56, 82);
        public static readonly Color SidebarHover = Color.FromArgb(40, 72, 104);
        public static readonly Color SidebarActive = Color.FromArgb(48, 114, 158);
        public static readonly Color SidebarIndicator = Color.FromArgb(120, 210, 245);

        public static readonly Color PageBackground = Color.FromArgb(245, 247, 250);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(215, 224, 232);

        public static readonly Color PrimaryButton = Color.FromArgb(36, 106, 151);
        public static readonly Color PrimaryButtonHover = Color.FromArgb(27, 84, 121);
        public static readonly Color SecondaryButton = Color.FromArgb(62, 92, 118);
        public static readonly Color DangerButton = Color.FromArgb(176, 62, 62);

        public static readonly Color TextPrimary = Color.FromArgb(30, 41, 59);
        public static readonly Color TextSecondary = Color.FromArgb(90, 105, 120);
        public static readonly Color HeaderText = Color.White;

        public static readonly Color GridHeaderBack = Color.FromArgb(30, 56, 82);
        public static readonly Color GridAlternateRow = Color.FromArgb(236, 242, 248);
        public static readonly Color GridSelectionBack = Color.FromArgb(207, 228, 247);
        public static readonly Color GridSelectionFore = Color.FromArgb(20, 40, 60);

        public static readonly Font TitleFont = new Font("Segoe UI", 17F, FontStyle.Bold);
        public static readonly Font SubtitleFont = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font BodyFont = new Font("Segoe UI", 10.5F, FontStyle.Regular);
        public static readonly Font SmallFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font SidebarFont = new Font("Segoe UI", 10.5F, FontStyle.Bold);

        public static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = PrimaryButton;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = SecondaryButton;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = CardBackground;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BorderColor;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.AutoGenerateColumns = false;
            grid.EditMode = DataGridViewEditMode.EditProgrammatically;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RightToLeft = RightToLeft.Yes;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBack;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = HeaderText;
            grid.ColumnHeadersDefaultCellStyle.Font = ButtonFont;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = GridSelectionBack;
            grid.DefaultCellStyle.SelectionForeColor = GridSelectionFore;

            grid.AlternatingRowsDefaultCellStyle.BackColor = GridAlternateRow;
            grid.RowTemplate.Height = 31;
        }
    }
}
