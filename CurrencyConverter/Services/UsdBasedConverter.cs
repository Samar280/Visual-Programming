using System;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>الناتج = المبلغ × (سعر العملة الهدف ÷ سعر العملة المصدر).</summary>
    public class UsdBasedConverter : ICurrencyConverter
    {
        public decimal Convert(decimal amount, string from, string to, ExchangeRateSnapshot rates)
        {
            if (rates == null)
                throw new InvalidOperationException("لا توجد أسعار متاحة.");
            if (amount < 0m)
                throw new ArgumentException("المبلغ يجب ألا يكون سالباً.");

            return amount * (rates.GetRate(to) / rates.GetRate(from));
        }
    }
}
