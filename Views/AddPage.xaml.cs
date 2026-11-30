namespace ShoppingList.Views;

public partial class AddPage : ContentPage
{
	public AddPage(ViewModels.AddViewModel addViewModel)
	{
		InitializeComponent();
		BindingContext = addViewModel;
	}
}