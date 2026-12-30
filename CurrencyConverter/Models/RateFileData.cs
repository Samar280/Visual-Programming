using System.Collections.Generic;

namespace CurrencyConverter.Models
{
    /// <summary>الكائن الذي يُحوَّل إليه نص JSON مباشرة (أسماء الخصائص مطابقة لحقول الملف).</summary>
    public class RateFileData
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }
}
