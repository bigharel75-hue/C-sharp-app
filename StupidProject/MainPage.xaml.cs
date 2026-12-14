namespace ProjectName;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}
	private void addCounter(object? sender, EventArgs e)
	{
		count++;
		CounterLable.Text = count.ToString();
	}
	private void subCounter(object? sender, EventArgs e)
	{
		count--;
		CounterLable.Text = count.ToString();
	}
}
