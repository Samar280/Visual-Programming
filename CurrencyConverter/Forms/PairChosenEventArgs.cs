using System;

namespace CurrencyConverter.Forms
{
    /// <summary>يرث EventArgs لنقل الزوج المختار إلى الشاشة الرئيسية.</summary>
    public class PairChosenEventArgs : EventArgs
    {
        public PairChosenEventArgs(string from, string to)
        {
            From = from;
            To = to;
        }

        public string From { get; private set; }
        public string To { get; private set; }
    }
}
