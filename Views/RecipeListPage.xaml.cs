namespace ShoppingList.Views;

public partial class RecipeListPage : ContentPage
{
	public RecipeListPage(ViewModels.RecipeListViewModel recipeListViewModel)
	{
		InitializeComponent();
		BindingContext = recipeListViewModel;
	}

    protected override void OnAppearing()
    {
        base.OnAppearing();
		if(BindingContext is ViewModels.RecipeListViewModel recipeListViewModel)
		{
			recipeListViewModel.OnAppearing();
		}
    }
}