namespace StupidProject4;

public partial class MainPage : ContentPage
{
	public MainPage()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(secondPage), typeof(secondPage));
	}

	private async void switchScreen(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync(nameof(secondPage));//from stack overflow: https://stackoverflow.com/questions/78176646/how-to-change-pages-in-maui
	}
}
