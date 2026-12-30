namespace CurrencyConverter.Services
{
    public interface IAuthService
    {
        bool Validate(string userName, string password);
    }
}
