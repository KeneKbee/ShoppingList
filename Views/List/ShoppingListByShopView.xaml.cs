using System.Collections.ObjectModel;

namespace ShoppingList.Views.List;

public partial class ShoppingListByShopView : ContentView
{
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(nameof(Items),
                                                                                    typeof(IEnumerable<Models.ShoppingItem>),
                                                                                    typeof(ShoppingListByShopView));

    public IEnumerable<Models.ShoppingItem> Items
    {
        get => (IEnumerable<Models.ShoppingItem>)GetValue(ShoppingListByShopView.ItemsProperty);
        set => SetValue(ShoppingListByShopView.ItemsProperty, value);
    }

    public ShoppingListByShopView()
	{
		InitializeComponent();
	}
}