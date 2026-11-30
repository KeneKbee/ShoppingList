using System.Collections.ObjectModel;

namespace ShoppingList.Views.List;

public partial class ToShopView : ContentView
{
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(nameof(Items),
                                                                                    typeof(IEnumerable<Models.ShoppingItem>),
                                                                                    typeof(ToShopView));

    public IEnumerable<Models.ShoppingItem> Items
    {
        get => (IEnumerable<Models.ShoppingItem>)GetValue(ToShopView.ItemsProperty);
        set => SetValue(ToShopView.ItemsProperty, value);
    }


    public ToShopView()
	{
		InitializeComponent();
	}
}