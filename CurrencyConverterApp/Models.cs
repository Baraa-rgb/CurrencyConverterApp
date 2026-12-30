using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System;

namespace CurrencyConverterApp.Models
{
    public static class CurrencyCatalog
    {
        private static readonly Dictionary<string, string> ArabicNames =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "USD", "دولار أمريكي" },
                { "ILS", "شيكل" },
                { "JOD", "دينار أردني" },
                { "EGP", "جنيه مصري" },
                { "SAR", "ريال سعودي" },
                { "AED", "درهم إماراتي" },
                { "KWD", "دينار كويتي" },
                { "QAR", "ريال قطري" },
                { "BHD", "دينار بحريني" },
                { "OMR", "ريال عُماني" },
                { "TRY", "ليرة تركية" },
                { "EUR", "يورو" },
                { "GBP", "جنيه إسترليني" }
            };

        public static string GetArabicName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }

            string normalized = code.Trim().ToUpperInvariant();
            string name;
            return ArabicNames.TryGetValue(normalized, out name) ? name : normalized;
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class CurrencyDateOption
    {
        public DateTime Date { get; private set; }

        public CurrencyDateOption(DateTime date)
        {
            Date = date.Date;
        }

        public override string ToString()
        {
            return Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class CurrencyRateItem
    {
        public string Code { get; private set; }
        public string CurrencyName { get; private set; }
        public decimal RatePerUsd { get; private set; }

        public CurrencyRateItem(string code, string currencyName, decimal ratePerUsd)
        {
            Code = code;
            CurrencyName = currencyName;
            RatePerUsd = ratePerUsd;
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class ExchangeRateSnapshot
    {
        private readonly Dictionary<string, decimal> _rates;

        public DateTime Date { get; private set; }
        public string BaseCurrency { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get; private set; }

        public ExchangeRateSnapshot(DateTime date, string baseCurrency, IDictionary<string, decimal> rates)
        {
            if (string.IsNullOrWhiteSpace(baseCurrency))
            {
                throw new ArgumentException("العملة المرجعية مطلوبة.", nameof(baseCurrency));
            }

            if (rates == null || rates.Count == 0)
            {
                throw new ArgumentException("قاموس أسعار الصرف لا يمكن أن يكون فارغاً.", nameof(rates));
            }

            Date = date.Date;
            BaseCurrency = baseCurrency.Trim().ToUpperInvariant();
            _rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var entry in rates)
            {
                if (string.IsNullOrWhiteSpace(entry.Key))
                {
                    throw new ArgumentException("يوجد رمز عملة فارغ في البيانات.");
                }

                if (entry.Value <= 0m)
                {
                    throw new ArgumentException($"سعر الصرف للعملة {entry.Key} يجب أن يكون موجباً.");
                }

                _rates[entry.Key.Trim().ToUpperInvariant()] = entry.Value;
            }

            Rates = new ReadOnlyDictionary<string, decimal>(_rates);
        }

        public bool TryGetRate(string currencyCode, out decimal rate)
        {
            rate = 0m;
            if (string.IsNullOrWhiteSpace(currencyCode))
            {
                return false;
            }

            return _rates.TryGetValue(currencyCode.Trim().ToUpperInvariant(), out rate);
        }

        public List<CurrencyRateItem> ToRateItems()
        {
            var list = new List<CurrencyRateItem>(_rates.Count);
            foreach (var entry in _rates)
            {
                list.Add(new CurrencyRateItem(
                    entry.Key,
                    CurrencyCatalog.GetArabicName(entry.Key),
                    entry.Value));
            }

            return list;
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class FavoritePairItem
    {
        public string FromCurrency { get; private set; }
        public string ToCurrency { get; private set; }

        public FavoritePairItem(string fromCurrency, string toCurrency)
        {
            FromCurrency = fromCurrency;
            ToCurrency = toCurrency;
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class HistoryDataPoint
    {
        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }

        public HistoryDataPoint(DateTime date, decimal rate)
        {
            Date = date.Date;
            Rate = rate;
        }

        public string ShortDateLabel
        {
            get { return Date.ToString("dd-MM", CultureInfo.InvariantCulture); }
        }

        public override string ToString()
        {
            return $"{Date:yyyy-MM-dd}: {Rate:0.0000}";
        }
    }
}

namespace CurrencyConverterApp.Models
{
    public class HistoryStatistics
    {
        public string CurrencyCode { get; private set; }
        public IReadOnlyList<HistoryDataPoint> Points { get; private set; }
        public int DaysCount { get; private set; }
        public decimal MinRate { get; private set; }
        public decimal MaxRate { get; private set; }
        public decimal AverageRate { get; private set; }

        public HistoryStatistics(
            string currencyCode,
            List<HistoryDataPoint> points,
            decimal minRate,
            decimal maxRate,
            decimal averageRate)
        {
            CurrencyCode = currencyCode;
            Points = new ReadOnlyCollection<HistoryDataPoint>(points);
            DaysCount = points.Count;
            MinRate = minRate;
            MaxRate = maxRate;
            AverageRate = averageRate;
        }
    }
}
