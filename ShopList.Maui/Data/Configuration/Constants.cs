namespace ShopList.Maui.Data.Configuration
{
    public static class Constants
    {
        public const string DatabaseFileName = "ShopList.db3";

        public static string DatabasePath
            => Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
    }
}
