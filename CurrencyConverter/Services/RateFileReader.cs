using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>
    /// صنف مجرد: يحدد خطوات قراءة الملف والتحقق منه،
    /// ويترك تحليل الصيغة (Parse) للأصناف الوارثة.
    /// </summary>
    public abstract class RateFileReader : IRateReader
    {
        public ExchangeRateSnapshot Read(string path)
        {
            string text = File.ReadAllText(path);
            RateFileData data = Parse(text);
            return Validate(data);
        }

        protected abstract RateFileData Parse(string text);

        private static ExchangeRateSnapshot Validate(RateFileData data)
        {
            if (data == null)
                throw new InvalidDataException("الملف فارغ.");

            DateTime date;
            if (!DateTime.TryParseExact(data.date, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out date))
                throw new InvalidDataException("التاريخ غير صحيح، الصيغة المطلوبة yyyy-MM-dd.");

            if (data.@base != "USD")
                throw new InvalidDataException("العملة المرجعية يجب أن تكون USD.");

            if (data.rates == null || data.rates.Count == 0)
                throw new InvalidDataException("لا توجد أسعار في الملف.");

            foreach (KeyValuePair<string, decimal> pair in data.rates)
            {
                if (pair.Value <= 0m)
                    throw new InvalidDataException("سعر العملة " + pair.Key + " يجب أن يكون موجباً.");
            }

            decimal usd;
            if (!data.rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new InvalidDataException("يجب أن يتوفر الدولار USD بسعر 1.");

            return new ExchangeRateSnapshot(date, data.rates);
        }
    }
}
