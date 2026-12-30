using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>أرشيف الأسعار مرتب زمنياً في الذاكرة.</summary>
    public class RateArchive
    {
        private readonly SortedList<DateTime, ExchangeRateSnapshot> _snapshots =
            new SortedList<DateTime, ExchangeRateSnapshot>();
        private readonly IRateReader _reader;

        public RateArchive(IRateReader reader)
        {
            _reader = reader;
        }

        public IList<DateTime> Dates
        {
            get { return _snapshots.Keys.ToList(); }
        }

        /// <summary>أحدث يوم متاح، أو null إذا كان الأرشيف فارغاً.</summary>
        public ExchangeRateSnapshot Latest
        {
            get { return _snapshots.Count == 0 ? null : _snapshots.Values[_snapshots.Count - 1]; }
        }

        public ExchangeRateSnapshot Get(DateTime date)
        {
            ExchangeRateSnapshot snapshot;
            return _snapshots.TryGetValue(date.Date, out snapshot) ? snapshot : null;
        }

        public IEnumerable<ExchangeRateSnapshot> Between(DateTime from, DateTime to)
        {
            return _snapshots.Values.Where(s => s.Date >= from.Date && s.Date <= to.Date);
        }

        public IList<string> AllCodes()
        {
            return _snapshots.Values.SelectMany(s => s.Codes).Distinct().ToList();
        }

        /// <summary>
        /// يستورد الملفات الصالحة ويعيد رسائل الأخطاء للملفات المرفوضة.
        /// ملف بتاريخ موجود مسبقاً يحل محل القديم.
        /// </summary>
        public List<string> Import(IEnumerable<string> paths)
        {
            List<string> errors = new List<string>();
            foreach (string path in paths)
            {
                try
                {
                    ExchangeRateSnapshot snapshot = _reader.Read(path);
                    _snapshots[snapshot.Date] = snapshot;
                }
                catch (Exception ex)
                {
                    errors.Add(Path.GetFileName(path) + ": " + ex.Message);
                }
            }
            return errors;
        }

        public List<string> LoadFolder(string folder)
        {
            try
            {
                if (!Directory.Exists(folder))
                    return new List<string> { "مجلد البيانات Data غير موجود." };
                return Import(Directory.GetFiles(folder, "*.json"));
            }
            catch (Exception ex)
            {
                return new List<string> { "تعذرت قراءة مجلد البيانات: " + ex.Message };
            }
        }
    }
}
