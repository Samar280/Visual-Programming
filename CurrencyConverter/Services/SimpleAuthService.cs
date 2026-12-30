namespace CurrencyConverter.Services
{
    /// <summary>بيانات الدخول التعليمية المحددة في وثيقة المشروع.</summary>
    public class SimpleAuthService : IAuthService
    {
        private const string UserName = "Admin";
        private const string Password = "123";

        public bool Validate(string userName, string password)
        {
            return userName == UserName && password == Password;
        }
    }
}
