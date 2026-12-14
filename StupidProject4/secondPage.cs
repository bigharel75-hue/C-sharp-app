namespace StupidProject4;

public partial class secondPage : ContentPage
{

	public secondPage()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
	}

	private async void switchScreen(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("..");//from stack overflow: https://stackoverflow.com/questions/78176646/how-to-change-pages-in-maui
	}
}
