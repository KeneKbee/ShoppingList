namespace ShoppingList.Views;

public partial class AddShoppingItemPage : ContentPage
{
	public AddShoppingItemPage(ViewModels.AddShoppingItemViewModel addShoppingItemViewModel)
	{
		InitializeComponent();
		BindingContext = addShoppingItemViewModel;
	}
}