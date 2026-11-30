namespace ShoppingList.Views;

public partial class ListPage : ContentPage
{
	public ListPage(ViewModels.ListViewModel listViewModel)
	{
		InitializeComponent();
		BindingContext = listViewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.ListViewModel listViewModel)
        {
            listViewModel.OnAppearing();
        }
    }
}