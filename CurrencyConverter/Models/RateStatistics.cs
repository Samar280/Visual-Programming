namespace CurrencyConverter.Models
{
    /// <summary>إحصاءات الفترة المختارة.</summary>
    public class RateStatistics
    {
        public RateStatistics(int days, decimal minimum, decimal maximum, decimal average)
        {
            Days = days;
            Minimum = minimum;
            Maximum = maximum;
            Average = average;
        }

        public int Days { get; private set; }
        public decimal Minimum { get; private set; }
        public decimal Maximum { get; private set; }
        public decimal Average { get; private set; }
    }
}
