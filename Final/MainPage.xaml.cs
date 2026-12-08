
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Final
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
            itemList.ItemsSource = items;
        }

        List<string> items =
        [
            "Stephen Curry",
            "Brandin Podziemski",
            "Gui Santos",
            "Yaxel Lendeborg",
            "Draymond Green"
        ];

        private async void OnItemSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count > 0) // How we check if the input is null or not
            {
                string picked = e.CurrentSelection[0].ToString();
                //get the first and only element from the selection list 

                itemList.SelectedItem = null;
                // Clear the selection so that the user can select the same item again if they want to
                if (picked == "Stephen Curry")
                {
                    await Shell.Current.GoToAsync("Curry");
                }
                else if (picked == "Brandin Podziemski")
                {
                    await Shell.Current.GoToAsync("Podz");
                }
                else if (picked == "Yaxel Lendeborg")
                {
                    await Shell.Current.GoToAsync("Yaxel");
                }
                else if (picked == "Gui Santos")
                {
                    await Shell.Current.GoToAsync("Santos");
                }
                else if (picked == "Draymond Green")
                {
                    await Shell.Current.GoToAsync("Green");
                }
            }
        }
       
    }
}

