using CurrencyConverter.Models;

namespace CurrencyConverter.Services
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string from, string to, ExchangeRateSnapshot rates);
    }
}
