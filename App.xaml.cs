using Microsoft.Maui.Controls;

namespace ClientApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent(); // Обов'язково partial + XAML
            MainPage = new AppShell();
        }
    }
}





