using System;

namespace CurrencyConverter.Models
{
    /// <summary>نقطة واحدة في الرسم البياني: تاريخ وسعر.</summary>
    public class RatePoint
    {
        public RatePoint(DateTime date, decimal rate)
        {
            Date = date;
            Rate = rate;
        }

        public DateTime Date { get; private set; }
        public decimal Rate { get; private set; }
    }
}
