namespace Astronomy;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OpenAstronomy_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AstronomicalBodiesPage");
    }
}