using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    /// <summary>واجهة برمجية لأي قارئ ملفات أسعار.</summary>
    public interface IRateReader
    {
        ExchangeRateSnapshot Read(string path);
    }
}
