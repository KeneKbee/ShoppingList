using System.Collections.ObjectModel;

namespace ShoppingList.Views.List;

public partial class ShoppingListView : ContentView
{
	public static readonly BindableProperty CategoryListsProperty = BindableProperty.Create(nameof(CategoryLists),
																					        typeof(IEnumerable<Models.CategoryList>),
																					        typeof(ShoppingListView));

    public IEnumerable<Models.CategoryList> CategoryLists
    {
        get => (IEnumerable<Models.CategoryList>)GetValue(ShoppingListView.CategoryListsProperty);
        set => SetValue(ShoppingListView.CategoryListsProperty, value);
    }

    public ShoppingListView()
	{
		InitializeComponent();
	}
}