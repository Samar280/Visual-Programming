using System;
using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>أزواج التحويل المفضلة: في الذاكرة فقط.</summary>
    public class FavoritesManager
    {
        private readonly List<Tuple<string, string>> _pairs = new List<Tuple<string, string>>();

        public IList<Tuple<string, string>> Pairs
        {
            get { return _pairs.AsReadOnly(); }
        }

        /// <summary>يعيد false إذا كان الزوج موجوداً.</summary>
        public bool Add(string from, string to)
        {
            Tuple<string, string> pair = Tuple.Create(from, to);
            if (_pairs.Contains(pair))
                return false;
            _pairs.Add(pair);
            return true;
        }

        public bool Remove(Tuple<string, string> pair)
        {
            return _pairs.Remove(pair);
        }

        public void Clear()
        {
            _pairs.Clear();
        }
    }
}
