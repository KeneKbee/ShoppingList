using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShoppingList.Views.Partials;

public partial class ProductView : ContentView
{
    public static readonly BindableProperty SaveCommandProperty = BindableProperty.Create(nameof(SaveCommand),
                                                                                          typeof(ICommand),
                                                                                          typeof(ProductView));

    public ICommand SaveCommand
    {
        get => (ICommand)GetValue(SaveCommandProperty);
        set => SetValue(SaveCommandProperty, value);
    }

    public ProductView()
	{
		InitializeComponent();
	}
}