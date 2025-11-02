using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace ClientApp.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        [ObservableProperty]
        private string email = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [RelayCommand]
        private async Task LoginAsync()
        {
            // ТУТ можна додати реальний виклик API для перевірки email/password
            bool success = !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);

            if (success)
            {
                // Навігація через Shell
                await Shell.Current.GoToAsync("items");
            }
            else
            {
                await App.Current.MainPage.DisplayAlert("Error", "Invalid credentials", "OK");
            }
        }
    }
}

