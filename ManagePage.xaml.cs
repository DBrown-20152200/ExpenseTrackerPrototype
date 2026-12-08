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

    private void CategoriesListView_ItemTapped(object sender, ItemTappedEventArgs e)
    {
        // Toggle item for deletion
    }

    private void DeleteCategoryButton_Clicked(object sender, EventArgs e)
    {
        // Delete selected categories
    }

    private void NewCategoryButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new NewCategory());
    }

    private void NumberButton_Clicked(object sender, EventArgs e)
    {
        // Enter new budget via numpad
    }

    private void DecimalPoint_Clicked(object sender, EventArgs e)
    {
        // Seperate function for decimal point
    }

    private void BackspaceButton_Clicked(object sender, EventArgs e)
    {
        // Backspace function for numpad
    }

    private void EnterButton_Clicked(object sender, EventArgs e)
    {
        // Enter new budget and update budget amount on MainPage
        ManageScrollView.ScrollToAsync(0, 0, true);
    }
}