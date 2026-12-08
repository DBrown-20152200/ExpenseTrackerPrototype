using System.Collections.ObjectModel;

namespace ExpenseTrackerPrototype
{
    public partial class MainPage : ContentPage
    {

        public class Purchase
        {
            public string Name { get; set; }
            public string Price { get; set; }

            public Purchase(string Name, string Price)
            {
                this.Name = Name;
                this.Price = Price;
            }
        }

        public MainPage()
        {
            InitializeComponent();
            ObservableCollection<Purchase> purchases = new ObservableCollection<Purchase>();
            purchases.Add(new Purchase("Water Bill", "$125.00"));
            purchases.Add(new Purchase("Energy Bill", "$125.00"));
            purchases.Add(new Purchase("Rent", "$500.00"));
            purchases.Add(new Purchase("Fruit and Veg", "$143.55"));
            purchases.Add(new Purchase("Fuel", "$145.00"));
            purchases.Add(new Purchase("Steam", "$150.75"));
            purchases.Add(new Purchase("Milk and Steak", "$107.30"));
            PurchasesListView.ItemsSource = purchases;
        }
    }
}