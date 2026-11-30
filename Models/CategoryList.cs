using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class CategoryList : ObservableObject
    {
        [JsonRequired]
        public string Title { get; set; } = string.Empty;

        [ObservableProperty]
        [property: JsonRequired]
        private ObservableCollection<ShoppingItem> _items = [];

        [JsonConstructor]
        public CategoryList(string title, ObservableCollection<ShoppingItem> items)
        {
            Title = title;
            Items = items;
        }

        public void SortByBought()
        {
            Items = new(Items.OrderBy(item => item.IsBought));
        }
    }
}
