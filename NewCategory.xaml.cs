using System.Collections.ObjectModel;

namespace ExpenseTrackerPrototype;

public partial class NewCategory : ContentPage
{
	public NewCategory()
	{
		InitializeComponent();
        ObservableCollection<string> categories = new ObservableCollection<string> { "Bills", "Groceries", "Entertainment", "Fuel", "Vacation" };
        CategoriesListView.ItemsSource = categories;
    }
}