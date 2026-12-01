using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ShoppingList.Models
{
    public partial class Recipe : ObservableObject
    {
        public string Name { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        [ObservableProperty]
        private ObservableCollection<ShoppingItem> _items = [];

        public Recipe() {}

        [JsonConstructor]
        public Recipe(string name, string content, ObservableCollection<ShoppingItem> items)
        {
            Name = name;
            Content = content;
            Items = items;
        }
    }
}
