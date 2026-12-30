using System;
using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>أسعار يوم واحد (محتوى ملف JSON واحد بعد التحقق منه).</summary>
    public class ExchangeRateSnapshot
    {
        // التغليف: القاموس خاص ولا يمكن تعديله من خارج الصنف
        private readonly Dictionary<string, decimal> _rates;

        public ExchangeRateSnapshot(DateTime date, IDictionary<string, decimal> rates)
        {
            Date = date.Date;
            _rates = new Dictionary<string, decimal>(rates, StringComparer.OrdinalIgnoreCase);
        }

        public DateTime Date { get; private set; }

        public int Count
        {
            get { return _rates.Count; }
        }

        public IEnumerable<string> Codes
        {
            get { return _rates.Keys; }
        }

        public bool TryGetRate(string code, out decimal rate)
        {
            rate = 0m;
            return code != null && _rates.TryGetValue(code, out rate);
        }

        public decimal GetRate(string code)
        {
            decimal rate;
            if (!TryGetRate(code, out rate))
                throw new KeyNotFoundException("العملة " + code + " غير متوفرة في أسعار هذا اليوم.");
            return rate;
        }
    }
}
