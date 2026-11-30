using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ShoppingList.Models
{
    public class Product
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;

        public Product() {}

        [JsonConstructor]
        public Product(string name, decimal price, string category, string unit)
        {
            Name = name;
            Price = price;
            Category = category;
            Unit = unit;
        }
    }
}
