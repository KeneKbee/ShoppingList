using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ShoppingList.ViewModels
{
    public partial class ListViewModel : ObservableObject
    {
        public string[] SortOptions => ["Category", "Name", "Quantity"];

        [ObservableProperty]
        private ObservableCollection<Models.CategoryList> _shoppingList = [];

        [ObservableProperty]
        private bool _isShoppingListActive = true;

        [ObservableProperty]
        private bool _isToShopActive = false;

        [ObservableProperty]
        private bool _isShoppingListByShopActive = false;

        [ObservableProperty]
        private string _selectedSortOption = "Category";

        [ObservableProperty]
        private string _shopFilter = "";

        partial void OnSelectedSortOptionChanged(string value)
        {
            OnPropertyChanged(nameof(SortedShoppingList));
            OnPropertyChanged(nameof(AllShoppingItems));
            OnPropertyChanged(nameof(ShoppingItemsByShop));
        }

        partial void OnShoppingListChanged(ObservableCollection<Models.CategoryList> value)
        {
            OnPropertyChanged(nameof(SortedShoppingList));
            OnPropertyChanged(nameof(AllShoppingItems));
            OnPropertyChanged(nameof(ShoppingItemsByShop));
        }

        partial void OnShopFilterChanged(string value)
        {
            OnPropertyChanged(nameof(ShoppingItemsByShop));
        }

        public IEnumerable<Models.CategoryList> SortedShoppingList
        {
            get
            {
                if (ShoppingList is null) return [];

                if (SelectedSortOption == "Category")
                {
                    return ShoppingList.OrderBy(category => category.Title);
                }
                else if (SelectedSortOption == "Name")
                {
                    return ShoppingList.Select(category => new Models.CategoryList(category.Title,new ObservableCollection<Models.ShoppingItem>(category.Items.OrderBy(item => item.IsBought).ThenBy(item => item.ShoppingProduct.Name))));
                }
                else if (SelectedSortOption == "Quantity")
                {
                    return ShoppingList.Select(category => new Models.CategoryList(category.Title, new ObservableCollection<Models.ShoppingItem>(category.Items.OrderBy(item => item.IsBought).ThenByDescending(item => item.Quantity))));
                }
                else
                {
                    return [];
                }
            }
        }
        public IEnumerable<Models.ShoppingItem> AllShoppingItems
        {
            get
            {
                if (ShoppingList is null) return [];

                IEnumerable<Models.ShoppingItem> items = ShoppingList.SelectMany(category => category.Items);
                if (SelectedSortOption == "Category")
                {
                    return items.OrderBy(item => item.ShoppingProduct.Category);
                }
                else if (SelectedSortOption == "Name")
                {
                    return items.OrderBy(item => item.ShoppingProduct.Name);
                }
                else if (SelectedSortOption == "Quantity")
                {
                    return items.OrderByDescending(item => item.Quantity);
                }
                else
                {
                    return [];
                }
            }
        }

        public IEnumerable<Models.ShoppingItem> ShoppingItemsByShop => AllShoppingItems.Where(item => item.Shop.ToLower().StartsWith(ShopFilter.Trim().ToLower()));

        public ListViewModel()
        {
            ShoppingList = new ObservableCollection<Models.CategoryList>(Services.JsonManager.ReadShoppingList());
        }

        public void OnAppearing()
        {
            ShoppingList = new ObservableCollection<Models.CategoryList>(Services.JsonManager.ReadShoppingList());
        }

        private void RefreshLists()
        {
            OnPropertyChanged(nameof(SortedShoppingList));
            OnPropertyChanged(nameof(AllShoppingItems));
            OnPropertyChanged(nameof(ShoppingItemsByShop));
        }

        [RelayCommand]
        private void SelectTab(string tab)
        {
            IsShoppingListActive = false;
            IsToShopActive = false;
            IsShoppingListByShopActive= false;

            switch (tab.ToLower())
            {
                case "shoppinglist": IsShoppingListActive = true; break;
                case "toshop": IsToShopActive = true; break;
                case "shoppinglistbyshop": IsShoppingListByShopActive = true; break;
                default: break;
            }
        }

        [RelayCommand]
        private void SaveList()
        {
            Services.JsonManager.SaveShoppingList(ShoppingList);
        }

        [RelayCommand]
        private async Task AddItem()
        {
            await Shell.Current.GoToAsync(nameof(Views.AddShoppingItemPage));
        }

        [RelayCommand]
        private async Task Export()
        {
            string content = Services.JsonManager.GetShoppingListJson();
            using MemoryStream stream = new(Encoding.Default.GetBytes(content));
            await FileSaver.SaveAsync("shoppingList.json", stream);
        }

        [RelayCommand]
        private async Task Import()
        {
            PickOptions pickOptions = new()
            {
                PickerTitle = "Select a json file",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, [".json"] },
                    { DevicePlatform.Android, ["application/json"] },
                    { DevicePlatform.iOS, ["public.json"] },
                    { DevicePlatform.macOS, ["json"] },
                })
            };

            FileResult? fileResult = await FilePicker.Default.PickAsync(pickOptions);
            if (fileResult == null) return;

            bool didImport = Services.JsonManager.ImportShoppingList(fileResult.FullPath);
            if(!didImport)
            {
                await Shell.Current.DisplayAlert("Error", $"Error has occured while importing {fileResult.FileName}", "OK");
            }

            ShoppingList = new ObservableCollection<Models.CategoryList>(Services.JsonManager.ReadShoppingList());
        }

        [RelayCommand]
        private void Clear()
        {
            ShoppingList.Clear();
            Services.JsonManager.SaveShoppingList(ShoppingList);

            RefreshLists();
        }

        [RelayCommand]
        private void IncrementItemQuantity(Models.ShoppingItem item)
        {
            item.Quantity++;
            Services.JsonManager.SaveShoppingList(ShoppingList);

            if(SelectedSortOption == "Quantity")
            {
                RefreshLists();
            }
        }

        [RelayCommand]
        private void DecrementItemQuantity(Models.ShoppingItem item)
        {
            if (item.Quantity-1 < 0) return;

            item.Quantity--;
            Services.JsonManager.SaveShoppingList(ShoppingList);

            if (SelectedSortOption == "Quantity")
            {
                RefreshLists();
            }
        }

        [RelayCommand]
        private void BuyItem(Models.ShoppingItem item)
        {
            item.IsBought = true;
            Models.CategoryList? itemCategory = ShoppingList.FirstOrDefault(category => category.Title.ToLower() == item.ShoppingProduct.Category.ToLower());

            if(itemCategory == null) return;

            itemCategory.SortByBought();
            Services.JsonManager.SaveShoppingList(ShoppingList);

            RefreshLists();
        }

        [RelayCommand]
        private void DeleteItem(Models.ShoppingItem item)
        {
            Models.CategoryList? itemCategory = ShoppingList.First(category => category.Title.ToLower() == item.ShoppingProduct.Category.ToLower());
            if(itemCategory == null) return;

            itemCategory.Items.Remove(item);
            if (itemCategory.Items.Count == 0) ShoppingList.Remove(itemCategory);
            Services.JsonManager.SaveShoppingList(ShoppingList);

            RefreshLists();
        }
    }
}
