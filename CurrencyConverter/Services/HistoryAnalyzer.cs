using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>تحضير نقاط الرسم البياني وحساب إحصاءاتها.</summary>
    public class HistoryAnalyzer
    {
        private readonly RateArchive _archive;

        public HistoryAnalyzer(RateArchive archive)
        {
            _archive = archive;
        }

        /// <summary>الأيام المتوفرة فقط، ولا تُختلق قيم للأيام الناقصة.</summary>
        public List<RatePoint> GetPoints(string code, DateTime from, DateTime to)
        {
            List<RatePoint> points = new List<RatePoint>();
            foreach (ExchangeRateSnapshot snapshot in _archive.Between(from, to))
            {
                decimal rate;
                if (snapshot.TryGetRate(code, out rate))
                    points.Add(new RatePoint(snapshot.Date, rate));
            }
            return points;
        }

        public RateStatistics Calculate(IList<RatePoint> points)
        {
            if (points == null || points.Count == 0)
                return null;

            return new RateStatistics(points.Count, points.Min(p => p.Rate),
                                      points.Max(p => p.Rate), points.Average(p => p.Rate));
        }
    }
}
