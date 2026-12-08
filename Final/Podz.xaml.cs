using System.Collections.ObjectModel;
namespace Final;

public partial class Podz : ContentPage
{
    public Podz()
    {
        InitializeComponent();
        BindingContext = this;
    }
    public ObservableCollection<StatSheet> Games { get; } = new ObservableCollection<StatSheet>();
    int next = 0;
    private void UpdateCountLabel()
    {
        GameCountLabel.Text = Games.Count.ToString();
    }
    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (Games.Count > 0)
            Games.RemoveAt(Games.Count - 1);

        UpdateCountLabel();
    }


    private void OnSaveClicked(object sender, EventArgs e)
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



        newList.userList.Add(new StatSheet

        {

            PlayerName = "Brandin Podziemski ",

            Points = points,

            Assists = assists,

            Rebounds = rebounds

        });

        StatSheet q = new StatSheet
        {
            PlayerName = "Brandin Podziemski ",
            Opponent = (OpponentEntry.Text),
            Points = int.Parse(PointsEntry.Text),
            Assists = int.Parse(AssistsEntry.Text),
            Rebounds = int.Parse(ReboundsEntry.Text)
        };
        Games.Add(q);
        next++;

        ErrorLabel.IsVisible = false;




        PointsEntry.Text = "";

        AssistsEntry.Text = "";

        ReboundsEntry.Text = "";

        OpponentEntry.Text = "";



        DisplayAlertAsync("Success", "Brandin Podziemski 's stats have been added.", "OK");


    }
}