using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IAuthService authService = new AuthService("Admin", "123");
            IRateLoader rateLoader = new JsonRateLoader();
            RateArchiveService archiveService = new RateArchiveService(rateLoader);

            // تحميل ملفات JSON المرفقة عند بدء التشغيل من مجلد Data بجانب الملف التنفيذي
            string dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            ImportResult startupResult = archiveService.LoadFromDirectory(dataDirectory);

            if (startupResult.Errors.Count > 0)
            {
                var message = new StringBuilder();
                message.AppendLine("حدثت ملاحظات أثناء تحميل بعض ملفات أسعار الصرف المرفقة:");
                foreach (string error in startupResult.Errors)
                {
                    message.AppendLine("• " + error);
                }

                MessageBox.Show(
                    message.ToString(),
                    "تنبيه تحميل البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            ICurrencyConverter converterService = new CurrencyConverterService(archiveService);
            HistoryAnalysisService historyService = new HistoryAnalysisService(archiveService);

            while (true)
            {
                using (var loginForm = new LoginForm(authService))
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                // المفضلة تُنشأ لكل جلسة داخل الذاكرة فقط وتُمسح عند تسجيل الخروج أو إغلاق البرنامج
                IFavoriteService favoriteService = new FavoriteService();
                bool logoutRequested = false;

                using (var mainForm = new MainForm(archiveService, converterService, favoriteService, historyService))
                {
                    mainForm.LogoutRequested += (s, e) => { logoutRequested = true; };
                    Application.Run(mainForm);
                }

                favoriteService.Clear();

                if (!logoutRequested)
                {
                    break;
                }
            }
        }
    }
}
