using System.Collections.ObjectModel;
using System.Text.Json;
using System.IO;

namespace Final;


public partial class Curry : ContentPage
{
    public Curry()
    {
        InitializeComponent();
        BindingContext = this;
    }
    
    int next = 0;
    private void UpdateCountLabel()
    {
        GameCountLabel.Text = newList.userList.Count.ToString();
    }
    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (newList.userList.Count > 0)
            newList.userList.RemoveAt(newList.userList.Count - 1);

        UpdateCountLabel();

        newList.RemoveLast();
    }


    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(PointsEntry.Text, out int points) ||

            !int.TryParse(AssistsEntry.Text, out int assists) ||

            !int.TryParse(ReboundsEntry.Text, out int rebounds))

        {

            ErrorLabel.Text = "Please enter valid numbers in all fields.";

            return;

        }



        if (points < 0 || assists < 0 || rebounds < 0)

        {

            ErrorLabel.Text = "Stats cannot be negative.";
            return;

        }
       if (string.IsNullOrWhiteSpace(OpponentEntry.Text))
        {
            ErrorLabel.Text = "Opponent field cannot be empty.";
            return;
        }
       if (OpponentEntry.Text.Length > 20)
        {
            ErrorLabel.Text = "Opponent name is too long. Please enter a shorter name.";
            return;
        }


        StatSheet q = new StatSheet
        {
            PlayerName = "Stephen Curry",
            Opponent = (OpponentEntry.Text),
            Points = int.Parse(PointsEntry.Text),
            Assists = int.Parse(AssistsEntry.Text),
            Rebounds = int.Parse(ReboundsEntry.Text)
        };
        newList.userList.Add(q);
        next++;

        ErrorLabel.IsVisible = false;

        PointsEntry.Text = "";

        AssistsEntry.Text = "";

        ReboundsEntry.Text = "";

        OpponentEntry.Text = "";

        newList.Save();


    }
}