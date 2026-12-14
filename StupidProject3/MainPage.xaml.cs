namespace StupidProject3;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnSliderChanged(object? sender, EventArgs e)
	{
		randomImage.Opacity = opacitySlider.Value / 100.0;
		opacitySwitch.IsToggled = randomImage.Opacity != 0;
	}
	private void OnSwitchChanged(object? sender, EventArgs e)
	{
		randomImage.Opacity = opacitySwitch.IsToggled?1:0;
		opacitySlider.Value = opacitySwitch.IsToggled?100:0;
	}
}
