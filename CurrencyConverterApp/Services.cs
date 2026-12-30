using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System;

namespace CurrencyConverterApp.Interfaces
{
    public interface IAuthService
    {
        bool Authenticate(string username, string password);
    }
}

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateLoader
    {
        ExchangeRateSnapshot Load(string filePath);
    }
}

namespace CurrencyConverterApp.Interfaces
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, out decimal unitRate);
    }
}

namespace CurrencyConverterApp.Interfaces
{
    public interface IFavoriteService
    {
        bool Add(string fromCurrency, string toCurrency);
        bool Remove(string fromCurrency, string toCurrency);
        bool Contains(string fromCurrency, string toCurrency);
        void Clear();
        IReadOnlyList<Tuple<string, string>> GetAll();
    }
}

namespace CurrencyConverterApp.Services
{
    public class AuthService : IAuthService
    {
        private readonly string _expectedUsername;
        private readonly string _expectedPassword;

        public AuthService(string expectedUsername = "Admin", string expectedPassword = "123")
        {
            _expectedUsername = expectedUsername;
            _expectedPassword = expectedPassword;
        }

        public bool Authenticate(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            return string.Equals(username.Trim(), _expectedUsername, StringComparison.Ordinal) &&
                   string.Equals(password, _expectedPassword, StringComparison.Ordinal);
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public abstract class RateLoaderBase : IRateLoader
    {
        public ExchangeRateSnapshot Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("مسار الملف غير صالح.");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"الملف غير موجود: {Path.GetFileName(filePath)}", filePath);
            }

            string content = File.ReadAllText(filePath, Encoding.UTF8);
            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidDataException($"الملف فارغ: {Path.GetFileName(filePath)}");
            }

            ExchangeRateSnapshot snapshot = ParseContent(content, filePath);
            ValidateSnapshot(snapshot, filePath);
            return snapshot;
        }

        protected abstract ExchangeRateSnapshot ParseContent(string rawContent, string filePath);

        protected virtual void ValidateSnapshot(ExchangeRateSnapshot snapshot, string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            if (snapshot == null)
            {
                throw new InvalidDataException($"تعذّر قراءة البيانات من الملف: {fileName}");
            }

            if (!string.Equals(snapshot.BaseCurrency, "USD", StringComparison.Ordinal))
            {
                throw new InvalidDataException(
                    $"العملة المرجعية في الملف ({fileName}) يجب أن تكون USD، لكنها: {snapshot.BaseCurrency}");
            }

            decimal usdRate;
            if (!snapshot.TryGetRate("USD", out usdRate))
            {
                throw new InvalidDataException(
                    $"الملف ({fileName}) لا يحتوي على سعر الدولار الأمريكي (USD).");
            }

            if (usdRate != 1m)
            {
                throw new InvalidDataException(
                    $"سعر الدولار الأمريكي (USD) في الملف ({fileName}) يجب أن يساوي 1، لكنه: {usdRate}");
            }
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public class JsonRateLoader : RateLoaderBase
    {
        private class RawRateFileDto
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, object> rates { get; set; }
        }

        private readonly JavaScriptSerializer _serializer;

        public JsonRateLoader()
        {
            _serializer = new JavaScriptSerializer();
        }

        protected override ExchangeRateSnapshot ParseContent(string rawContent, string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            RawRateFileDto dto;

            try
            {
                dto = _serializer.Deserialize<RawRateFileDto>(rawContent);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException(
                    $"صيغة JSON غير صالحة في الملف ({fileName}): {ex.Message}", ex);
            }

            if (dto == null)
            {
                throw new InvalidDataException($"تعذّر تحليل محتوى الملف ({fileName}).");
            }

            DateTime parsedDate;
            if (string.IsNullOrWhiteSpace(dto.date) ||
                !DateTime.TryParseExact(
                    dto.date.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out parsedDate))
            {
                throw new InvalidDataException(
                    $"تاريخ غير صالح في الملف ({fileName}). الصيغة المطلوبة: yyyy-MM-dd.");
            }

            if (string.IsNullOrWhiteSpace(dto.@base))
            {
                throw new InvalidDataException(
                    $"حقل العملة المرجعية (base) مفقود في الملف ({fileName}).");
            }

            if (dto.rates == null || dto.rates.Count == 0)
            {
                throw new InvalidDataException(
                    $"حقل أسعار الصرف (rates) مفقود أو فارغ في الملف ({fileName}).");
            }

            var decimalRates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in dto.rates)
            {
                string code = entry.Key == null ? string.Empty : entry.Key.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(code))
                {
                    throw new InvalidDataException(
                        $"يوجد رمز عملة فارغ داخل الملف ({fileName}).");
                }

                decimal rate = ParsePositiveDecimal(entry.Value, code, fileName);
                decimalRates[code] = rate;
            }

            return new ExchangeRateSnapshot(parsedDate, dto.@base, decimalRates);
        }

        private static decimal ParsePositiveDecimal(object value, string currencyCode, string fileName)
        {
            if (value == null || value is bool)
            {
                throw new InvalidDataException(
                    $"قيمة غير صالحة للعملة ({currencyCode}) في الملف ({fileName}).");
            }

            decimal result;
            if (value is decimal)
            {
                result = (decimal)value;
            }
            else if (value is int || value is long)
            {
                result = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
            }
            else if (value is double)
            {
                result = Convert.ToDecimal((double)value, CultureInfo.InvariantCulture);
            }
            else
            {
                throw new InvalidDataException(
                    $"السعر للعملة ({currencyCode}) في الملف ({fileName}) يجب أن يكون رقماً.");
            }

            if (result <= 0m)
            {
                throw new InvalidDataException(
                    $"السعر للعملة ({currencyCode}) في الملف ({fileName}) يجب أن يكون موجباً أكبر من صفر.");
            }

            return result;
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public class ImportResult
    {
        public int ImportedCount { get; set; }
        public List<string> Errors { get; private set; }

        public ImportResult()
        {
            Errors = new List<string>();
        }
    }

    public class RateArchiveService
    {
        private readonly IRateLoader _rateLoader;
        private readonly SortedList<DateTime, ExchangeRateSnapshot> _archive;

        public event EventHandler ArchiveChanged;

        public RateArchiveService(IRateLoader rateLoader)
        {
            if (rateLoader == null)
            {
                throw new ArgumentNullException(nameof(rateLoader));
            }

            _rateLoader = rateLoader;
            _archive = new SortedList<DateTime, ExchangeRateSnapshot>();
        }

        public bool HasData
        {
            get { return _archive.Count > 0; }
        }

        public int DaysCount
        {
            get { return _archive.Count; }
        }

        public ImportResult LoadFromDirectory(string directoryPath)
        {
            var result = new ImportResult();
            if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
            {
                result.Errors.Add($"مجلد البيانات غير موجود: {directoryPath}");
                return result;
            }

            string[] files = Directory.GetFiles(directoryPath, "*.json");
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            return ImportFiles(files);
        }

        public ImportResult ImportFiles(IEnumerable<string> filePaths)
        {
            var result = new ImportResult();
            if (filePaths == null)
            {
                return result;
            }

            bool anyUpdated = false;
            foreach (string filePath in filePaths)
            {
                try
                {
                    ExchangeRateSnapshot snapshot = _rateLoader.Load(filePath);
                    _archive[snapshot.Date] = snapshot;
                    result.ImportedCount++;
                    anyUpdated = true;
                }
                catch (Exception ex)
                {
                    result.Errors.Add($"{Path.GetFileName(filePath)}: {ex.Message}");
                }
            }

            if (anyUpdated)
            {
                OnArchiveChanged();
            }

            return result;
        }

        public List<DateTime> GetAvailableDatesAscending()
        {
            return new List<DateTime>(_archive.Keys);
        }

        public List<DateTime> GetAvailableDatesDescending()
        {
            var dates = new List<DateTime>(_archive.Keys);
            dates.Reverse();
            return dates;
        }

        public ExchangeRateSnapshot GetSnapshot(DateTime date)
        {
            ExchangeRateSnapshot snapshot;
            return _archive.TryGetValue(date.Date, out snapshot) ? snapshot : null;
        }

        public ExchangeRateSnapshot GetLatestSnapshot()
        {
            if (_archive.Count == 0)
            {
                return null;
            }

            return _archive.Values[_archive.Count - 1];
        }

        public DateTime? GetEarliestDate()
        {
            if (_archive.Count == 0)
            {
                return null;
            }

            return _archive.Keys[0];
        }

        public DateTime? GetLatestDate()
        {
            if (_archive.Count == 0)
            {
                return null;
            }

            return _archive.Keys[_archive.Count - 1];
        }

        public List<string> GetNonUsdCurrencies()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var snapshot in _archive.Values)
            {
                foreach (var code in snapshot.Rates.Keys)
                {
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase))
                    {
                        set.Add(code);
                    }
                }
            }

            var list = new List<string>(set);
            list.Sort(StringComparer.OrdinalIgnoreCase);
            return list;
        }

        public List<ExchangeRateSnapshot> GetSnapshotsInRange(DateTime fromDate, DateTime toDate)
        {
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;
            var list = new List<ExchangeRateSnapshot>();

            foreach (var entry in _archive)
            {
                if (entry.Key >= start && entry.Key <= end)
                {
                    list.Add(entry.Value);
                }
            }

            return list;
        }

        protected virtual void OnArchiveChanged()
        {
            var handler = ArchiveChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverterService : ICurrencyConverter
    {
        private readonly RateArchiveService _archiveService;

        public CurrencyConverterService(RateArchiveService archiveService)
        {
            if (archiveService == null)
            {
                throw new ArgumentNullException(nameof(archiveService));
            }

            _archiveService = archiveService;
        }

        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, out decimal unitRate)
        {
            if (amount < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ يجب أن يكون قيمة غير سالبة.");
            }

            ExchangeRateSnapshot latest = _archiveService.GetLatestSnapshot();
            if (latest == null)
            {
                throw new InvalidOperationException("لا توجد أسعار صرف متاحة للتحويل حالياً.");
            }

            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                throw new ArgumentException("يرجى اختيار العملة المصدر والعملة الهدف.");
            }

            decimal fromRate;
            if (!latest.TryGetRate(fromCurrency, out fromRate))
            {
                throw new InvalidOperationException($"العملة ({fromCurrency}) غير متاحة في أحدث ملف أسعار.");
            }

            decimal toRate;
            if (!latest.TryGetRate(toCurrency, out toRate))
            {
                throw new InvalidOperationException($"العملة ({toCurrency}) غير متاحة في أحدث ملف أسعار.");
            }

            unitRate = toRate / fromRate;
            return amount * (toRate / fromRate);
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly List<Tuple<string, string>> _favorites;

        public event EventHandler FavoritesChanged;

        public FavoriteService()
        {
            _favorites = new List<Tuple<string, string>>();
        }

        public bool Add(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            if (Contains(from, to))
            {
                return false;
            }

            _favorites.Add(Tuple.Create(from, to));
            OnFavoritesChanged();
            return true;
        }

        public bool Remove(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            int index = _favorites.FindIndex(p =>
                string.Equals(p.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, to, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
            {
                return false;
            }

            _favorites.RemoveAt(index);
            OnFavoritesChanged();
            return true;
        }

        public bool Contains(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
            {
                return false;
            }

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            return _favorites.Exists(p =>
                string.Equals(p.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, to, StringComparison.OrdinalIgnoreCase));
        }

        public void Clear()
        {
            if (_favorites.Count == 0)
            {
                return;
            }

            _favorites.Clear();
            OnFavoritesChanged();
        }

        public IReadOnlyList<Tuple<string, string>> GetAll()
        {
            return new ReadOnlyCollection<Tuple<string, string>>(_favorites);
        }

        protected virtual void OnFavoritesChanged()
        {
            var handler = FavoritesChanged;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}

namespace CurrencyConverterApp.Services
{
    public class HistoryAnalysisService
    {
        private readonly RateArchiveService _archiveService;

        public HistoryAnalysisService(RateArchiveService archiveService)
        {
            if (archiveService == null)
            {
                throw new ArgumentNullException(nameof(archiveService));
            }

            _archiveService = archiveService;
        }

        public HistoryStatistics Analyze(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            if (fromDate.Date > toDate.Date)
            {
                throw new ArgumentException("تاريخ البداية يجب أن يكون أسبق من أو مساوياً لتاريخ النهاية.");
            }

            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                throw new ArgumentException("يرجى اختيار عملة للتحليل.");
            }

            string normalized = currencyCode.Trim().ToUpperInvariant();
            if (string.Equals(normalized, "USD", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("يرجى اختيار عملة أخرى غير الدولار الأمريكي (USD).");
            }

            List<ExchangeRateSnapshot> snapshots = _archiveService.GetSnapshotsInRange(fromDate, toDate);
            var points = new List<HistoryDataPoint>();

            foreach (var snapshot in snapshots)
            {
                decimal rate;
                if (snapshot.TryGetRate(normalized, out rate))
                {
                    points.Add(new HistoryDataPoint(snapshot.Date, rate));
                }
            }

            if (points.Count == 0)
            {
                return null;
            }

            decimal min = points[0].Rate;
            decimal max = points[0].Rate;
            decimal sum = 0m;

            foreach (var point in points)
            {
                if (point.Rate < min) min = point.Rate;
                if (point.Rate > max) max = point.Rate;
                sum += point.Rate;
            }

            decimal average = sum / points.Count;
            return new HistoryStatistics(normalized, points, min, max, average);
        }
    }
}
