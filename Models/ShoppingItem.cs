using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class ShoppingItem : ObservableObject
    {
        [JsonRequired]
        public Product ShoppingProduct { get; set; } = new();

        [ObservableProperty]
        [property: JsonRequired]
        private decimal _quantity = 0;

        [ObservableProperty]
        [property: JsonRequired]
        private string _shop = string.Empty;

        [JsonRequired]
        public bool IsOptional { get; set; } = false;

        [ObservableProperty]
        [property: JsonRequired]
        private bool _isBought = false;

        public ShoppingItem() {}

        [JsonConstructor]
        public ShoppingItem(Product shoppingProduct, decimal quantity, string shop, bool isOptional, bool isBought = false)
        {
            ShoppingProduct = shoppingProduct;
            Quantity = quantity;
            Shop = shop;
            IsOptional = isOptional;
            IsBought = isBought;
        }
    }
}
