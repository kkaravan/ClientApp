using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ClientApp.ViewModels
{
    public partial class ItemsViewModel : ObservableObject
    {
        public ObservableCollection<string> Items { get; } = new ObservableCollection<string>
        {
            "Item 1",
            "Item 2",
            "Item 3"
        };

        [RelayCommand]
        private async Task GoToActionAsync()
        {
            await Shell.Current.GoToAsync("action");
        }
    }
}

