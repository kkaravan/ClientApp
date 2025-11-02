using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;

namespace ClientApp.ViewModels
{
    public partial class ActionViewModel : ObservableObject
    {
        [ObservableProperty]
        private string actionName = string.Empty;

        [RelayCommand]
        private async Task SubmitActionAsync()
        {
            await App.Current.MainPage.DisplayAlert("Submitted", $"Action '{ActionName}' submitted", "OK");
        }
    }
}

