using System.Collections.ObjectModel;

namespace ExpenseTrackerPrototype;

public partial class ManagePage : ContentPage
{
	public ManagePage()
	{
		InitializeComponent();

        ObservableCollection<string> categories = new ObservableCollection<string> {"Bills", "Groceries", "Entertainment", "Fuel", "Vacation"};
        CategoriesListView.ItemsSource = categories;
    }

    private void DeleteCategoryButton_Clicked(object sender, EventArgs e)
    {

    }

    private void NewCategoryButton_Clicked(object sender, EventArgs e)
    {

    }
}