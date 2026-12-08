namespace ExpenseTrackerPrototype;

public partial class NewPurchase : ContentPage
{
	public NewPurchase()
	{
		InitializeComponent();
	}

    private void NumberButton_Clicked(object sender, EventArgs e)
    {

    }

    private void DecimalPoint_Clicked(object sender, EventArgs e)
    {

    }

    private void BackspaceButton_Clicked(object sender, EventArgs e)
    {

    }

    private void EnterButton_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}