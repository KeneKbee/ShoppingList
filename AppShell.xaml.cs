namespace ShoppingList
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Views.AddShoppingItemPage), typeof(Views.AddShoppingItemPage));
        }
    }
}
