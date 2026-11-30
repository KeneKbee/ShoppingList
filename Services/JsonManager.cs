using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Storage;

namespace ShoppingList.Services
{
    class JsonManager
    {
        private static readonly JsonSerializerOptions _options = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
        private static readonly string _productsFilepath = Path.Join(FileSystem.Current.AppDataDirectory, "products.json");
        private static readonly string _categoriesFilepath = Path.Join(FileSystem.Current.AppDataDirectory, "categories.json");
        private static readonly string _recipesFilepath = Path.Join(FileSystem.Current.AppDataDirectory, "recipes.json");
        private static readonly string _shoppingListFilepath = Path.Join(FileSystem.Current.AppDataDirectory, "shoppingList.json");

        public static void SaveProducts(IReadOnlyList<Models.Product> products) => Save(products, _productsFilepath);
        public static void SaveCategories(IReadOnlyList<string> categories) => Save(categories, _categoriesFilepath);
        public static void SaveRecipes(IReadOnlyList<Models.Recipe> recipes) => Save(recipes, _recipesFilepath);
        public static void SaveShoppingList(IReadOnlyList<Models.CategoryList> shoppingList) => Save(shoppingList, _shoppingListFilepath);

        public static List<Models.Product> ReadProducts()
        {
            if(!File.Exists(_productsFilepath)) File.WriteAllText(_productsFilepath, "[\r\n  {\r\n    \"Name\": \"Egg\",\r\n    \"Price\": 2,\r\n    \"Category\": \"Dairy\",\r\n    \"Unit\": \"PC/S\"\r\n  },\r\n  {\r\n    \"Name\": \"Cucumber\",\r\n    \"Price\": 3,\r\n    \"Category\": \"Vegetable\",\r\n    \"Unit\": \"PC/S\"\r\n  },\r\n  {\r\n    \"Name\": \"Bell Pepper\",\r\n    \"Price\": 5,\r\n    \"Category\": \"Vegetable\",\r\n    \"Unit\": \"PC/S\"\r\n  },\r\n  {\r\n    \"Name\": \"Cabbage\",\r\n    \"Price\": 7,\r\n    \"Category\": \"Vegetable\",\r\n    \"Unit\": \"PC/S\"\r\n  },\r\n  {\r\n    \"Name\": \"Chicken\",\r\n    \"Price\": 15,\r\n    \"Category\": \"Meat\",\r\n    \"Unit\": \"KG\"\r\n  }\r\n]");

            return Read<Models.Product>(_productsFilepath);
        }

        public static List<string> ReadCategories()
        {
            if (!File.Exists(_categoriesFilepath)) File.WriteAllText(_categoriesFilepath, "[\r\n  \"Meat\",\r\n  \"Vegetable\",\r\n  \"Dairy\"\r\n]");

            return Read<string>(_categoriesFilepath);
        }

        public static List<Models.Recipe> ReadRecipes()
        {
            if (!File.Exists(_recipesFilepath)) File.WriteAllText(_recipesFilepath, "[\r\n  {\r\n    \"Name\": \"Hardboiled Egg\",\r\n    \"Content\": \"Want to have an EGGSPLOSION\\u2122 of flavor? If so then you can try this recipe!\\r\\rInstructions:\\r1. Prepare a pot with boiling water\\r2. Put the EGG\\u2122 in the pot for 8 minutes\\r3. Put the EGG\\u2122 in the ice bath\\r4. Enjoy EGG\\u2122\",\r\n    \"Items\": [\r\n      {\r\n        \"ShoppingProduct\": {\r\n          \"Name\": \"Egg\",\r\n          \"Price\": 2,\r\n          \"Category\": \"Dairy\",\r\n          \"Unit\": \"PC/S\"\r\n        },\r\n        \"Shop\": \"\",\r\n        \"IsOptional\": false,\r\n        \"Quantity\": 1,\r\n        \"IsBought\": false\r\n      }\r\n    ]\r\n  },\r\n  {\r\n    \"Name\": \"Salad\",\r\n    \"Content\": \"Instructions:\\r1. Wash your vegetables and meat with water\\r2. Cut up your vegetables however you like\\r(3). Cut your chicken into cubes and fry it for 8 minutes\\r4. Mix everything in a bowl\",\r\n    \"Items\": [\r\n      {\r\n        \"ShoppingProduct\": {\r\n          \"Name\": \"Cucumber\",\r\n          \"Price\": 3,\r\n          \"Category\": \"Vegetable\",\r\n          \"Unit\": \"PC/S\"\r\n        },\r\n        \"Shop\": \"\",\r\n        \"IsOptional\": false,\r\n        \"Quantity\": 1,\r\n        \"IsBought\": false\r\n      },\r\n      {\r\n        \"ShoppingProduct\": {\r\n          \"Name\": \"Bell Pepper\",\r\n          \"Price\": 5,\r\n          \"Category\": \"Vegetable\",\r\n          \"Unit\": \"PC/S\"\r\n        },\r\n        \"Shop\": \"\",\r\n        \"IsOptional\": false,\r\n        \"Quantity\": 2,\r\n        \"IsBought\": false\r\n      },\r\n      {\r\n        \"ShoppingProduct\": {\r\n          \"Name\": \"Cabbage\",\r\n          \"Price\": 7,\r\n          \"Category\": \"Vegetable\",\r\n          \"Unit\": \"PC/S\"\r\n        },\r\n        \"Shop\": \"\",\r\n        \"IsOptional\": false,\r\n        \"Quantity\": 1,\r\n        \"IsBought\": false\r\n      },\r\n      {\r\n        \"ShoppingProduct\": {\r\n          \"Name\": \"Chicken\",\r\n          \"Price\": 15,\r\n          \"Category\": \"Meat\",\r\n          \"Unit\": \"KG\"\r\n        },\r\n        \"Shop\": \"\",\r\n        \"IsOptional\": true,\r\n        \"Quantity\": 0.5,\r\n        \"IsBought\": false\r\n      }\r\n    ]\r\n  }\r\n]");

            return Read<Models.Recipe>(_recipesFilepath);
        }

        public static List<Models.CategoryList> ReadShoppingList()
        {
            if (!File.Exists(_shoppingListFilepath)) File.WriteAllText(_shoppingListFilepath, "[]");

            return Read<Models.CategoryList>(_shoppingListFilepath);
        }

        public static void AddProduct(Models.Product product)
        {
            List<Models.Product> products = ReadProducts();
            products.Add(product);
            SaveProducts(products);
        }

        public static void AddCategory(string category)
        {
            List<string> categories = ReadCategories();
            categories.Add(category);
            SaveCategories(categories);
        }

        public static void AddRecipe(Models.Recipe recipe)
        {
            List<Models.Recipe> recipes = ReadRecipes();
            recipes.Add(recipe);
            SaveRecipes(recipes);
        }

        public static void AddShoppingItem(Models.ShoppingItem shoppingItem)
        {
            List<Models.CategoryList> shoppingList = ReadShoppingList();
            string categoryName = shoppingItem.ShoppingProduct.Category;
            
            Models.CategoryList? existingCategory = shoppingList.FirstOrDefault(category => category.Title.ToLower() == categoryName.ToLower());

            if(existingCategory != null)
            {
                existingCategory.Items.Add(shoppingItem);
                existingCategory.SortByBought();
            }
            else
            {
                if (!ReadCategories().Any(name => name.ToLower() == categoryName.ToLower())) AddCategory(categoryName);
                shoppingList.Add(new Models.CategoryList(categoryName, [shoppingItem]));
            }

            SaveShoppingList(shoppingList);
        }

        public static string GetShoppingListJson()
        {
            return File.ReadAllText(_shoppingListFilepath);
        }

        public static bool ImportShoppingList(string filepath)
        {

            try
            {
                string json = File.ReadAllText(filepath);
                List<Models.CategoryList> items = JsonSerializer.Deserialize<List<Models.CategoryList>>(json);
                File.WriteAllText(_shoppingListFilepath, json);
                return true;
            }
            catch (JsonException)
            {
                return false;
            }
        }

        private static void Save<T>(IReadOnlyList<T> data, string filepath)
        {
            string json = JsonSerializer.Serialize(data, _options);
            File.WriteAllText(filepath, json);
        }

        private static List<T> Read<T>(string filepath)
        {
            string json = File.ReadAllText(filepath);
            return JsonSerializer.Deserialize<List<T>>(json, _options);
        }
    }
}
