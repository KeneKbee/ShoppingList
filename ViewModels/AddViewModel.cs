using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ShoppingList.ViewModels
{
    public partial class AddViewModel : ObservableObject
    {
        public string[] Units => ["PC/S", "KG", "L"];

        [ObservableProperty]
        private bool _isAddProductActive = true;
        [ObservableProperty]
        private bool _isAddCategoryActive = false;
        [ObservableProperty]
        private bool _isAddRecipeActive = false;

        [ObservableProperty]
        private Models.Product _formProduct = new();

        [ObservableProperty]
        private string _formCategoryName = string.Empty;

        [ObservableProperty]
        private Models.ShoppingItem _formShoppingItem = new();

        [ObservableProperty]
        private Models.Recipe _formRecipe = new();

        public ObservableCollection<Models.Product> Products { get; set; } = [];
        public ObservableCollection<string> Categories { get; set; } = [];

        public AddViewModel()
        {
            Products = new(Services.JsonManager.ReadProducts());
            Categories = new(Services.JsonManager.ReadCategories());
        }

        [RelayCommand]
        private void ClearProductForm()
        {
            FormProduct = new();
        }

        [RelayCommand]
        private void ClearCategoryForm()
        {
            FormCategoryName = string.Empty;
        }

        private void ClearShoppingItemForm()
        {
            FormShoppingItem = new();
        }

        [RelayCommand]
        private void ClearRecipeForm()
        {
            ClearShoppingItemForm();
            FormRecipe = new();
        }

        [RelayCommand]
        private void SelectTab(string tab)
        {
            IsAddProductActive = false;
            IsAddCategoryActive = false;
            IsAddRecipeActive = false;

            switch(tab.ToLower())
            {
                case "product": IsAddProductActive = true; break;
                case "category": IsAddCategoryActive = true; break;
                case "recipe": IsAddRecipeActive = true; break;
                default: break;
            }
            
        }

        [RelayCommand]
        private async Task AddProduct()
        {
            if (FormProduct.Name == string.Empty || FormProduct.Price <= 0 || FormProduct.Category == string.Empty || FormProduct.Unit == string.Empty) return;

            Services.JsonManager.AddProduct(FormProduct);

            Products.Clear();
            foreach(Models.Product product in Services.JsonManager.ReadProducts())
            {
                Products.Add(product);
            }
            ClearProductForm();
            await Shell.Current.DisplayAlert("Added", "Product was added!", "OK");
        }

        [RelayCommand]
        private async Task AddCategory()
        {
            if (FormCategoryName == string.Empty || Categories.Contains(FormCategoryName)) return;

            Services.JsonManager.AddCategory(FormCategoryName);
            Categories.Add(FormCategoryName);
            ClearCategoryForm();
            await Shell.Current.DisplayAlert("Added", "Category was added!", "OK");
        }

        [RelayCommand]
        private void AddItemToRecipe()
        {
            if (FormShoppingItem.ShoppingProduct == null || string.IsNullOrWhiteSpace(FormShoppingItem.ShoppingProduct.Name) || FormShoppingItem.Quantity <= 0) return;

            FormRecipe.Items.Add(FormShoppingItem);
            ClearShoppingItemForm();
        }

        [RelayCommand]
        private async Task AddRecipe()
        {
            if (FormRecipe.Name == string.Empty || FormRecipe.Content == string.Empty || FormRecipe.Items.Count == 0) return;

            Services.JsonManager.AddRecipe(FormRecipe);
            ClearRecipeForm();
            await Shell.Current.DisplayAlert("Added", "Recipe was added!", "OK");
        }
    }
}
