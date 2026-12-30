using System.Collections.Generic;

namespace CurrencyConverter.Services
{
    /// <summary>يجمع الخدمات المشتركة بين الشاشات.</summary>
    public class AppServices
    {
        public AppServices(string dataFolder)
        {
            Archive = new RateArchive(new JsonRateFileReader());
            Converter = new UsdBasedConverter();
            Favorites = new FavoritesManager();
            History = new HistoryAnalyzer(Archive);
            Auth = new SimpleAuthService();
            LoadErrors = Archive.LoadFolder(dataFolder);
        }

        public RateArchive Archive { get; private set; }
        public ICurrencyConverter Converter { get; private set; }
        public FavoritesManager Favorites { get; private set; }
        public HistoryAnalyzer History { get; private set; }
        public IAuthService Auth { get; private set; }
        public List<string> LoadErrors { get; private set; }
    }
}
