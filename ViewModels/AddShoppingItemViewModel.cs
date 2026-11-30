using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ShoppingList.ViewModels
{
    public partial class AddShoppingItemViewModel : ObservableObject
    {
        public List<Models.Product> Products => Services.JsonManager.ReadProducts();

        [ObservableProperty]
        private Models.ShoppingItem _formShoppingItem = new();

        [RelayCommand]
        private async Task AddItem()
        {
            if (FormShoppingItem.ShoppingProduct == null || string.IsNullOrWhiteSpace(FormShoppingItem.ShoppingProduct.Name) || FormShoppingItem.Quantity <= 0) return;

            Services.JsonManager.AddShoppingItem(FormShoppingItem);
            await Shell.Current.GoToAsync("..");
        }
    }
}
