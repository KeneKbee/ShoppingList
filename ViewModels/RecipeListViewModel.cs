using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ShoppingList.ViewModels
{
    public partial class RecipeListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Models.Recipe> _recipes = [];

        public void OnAppearing()
        {
            Recipes = new ObservableCollection<Models.Recipe>(Services.JsonManager.ReadRecipes());
        }

        [RelayCommand]
        private async Task ImportIngridients(Models.Recipe recipe)
        {
            foreach(Models.ShoppingItem item in recipe.Items)
            {
                Services.JsonManager.AddShoppingItem(item);
            }

            await Shell.Current.GoToAsync($"///{nameof(Views.ListPage)}");
        }
    }
}
