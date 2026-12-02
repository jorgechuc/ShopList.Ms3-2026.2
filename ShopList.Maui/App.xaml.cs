using Microsoft.Extensions.DependencyInjection;
using ShopList.Maui.Data;

namespace ShopList.Maui
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            InitializeDb();
        }

        private async void InitializeDb()
        {
            await AppSQLiteDatabase.InitializeDatabaseAsync();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}