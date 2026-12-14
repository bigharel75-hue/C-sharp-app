using Microsoft.Graphics.Canvas.Effects;

namespace mathGame;
public partial class MainPage : ContentPage
{
	Random rand = new Random();
	bool currentPlayer = false; //0 = x, 1 = O
	int firstNum = 0;
	int secondNum =0;
	enum Action{ADD, SUB, DIV, MUL};
	Action action = Action.ADD;
	private void Init()
	{
		firstNum = rand.Next(1, 101);
		secondNum = rand.Next(1, 101);
		action = (Action)rand.Next(Enum.GetValues<Action>().Length);
		if (action == Action.DIV)
		{
			firstNum = firstNum*secondNum;
		}
		else if(action == Action.DIV)
		Qdisplay.Text = firstNum.ToString() + " " + ((action == Action.ADD)?"+":((action == Action.SUB)?"-":((action == Action.DIV)?"÷":"x"))) + " " + secondNum + " = ";
		ansDisplay.Text = "";
	}
	public MainPage()
	{
		
		InitializeComponent();
		Init();
	}

	private async void OnButtonClicked(object? sender, EventArgs e)
	{
		Button btn = (Button)(sender);
		if(btn == deleatButton)
		{
			if (!String.IsNullOrEmpty(ansDisplay.Text))
			{
				ansDisplay.Text = ansDisplay.Text.Substring(0, ansDisplay.Text.Length - 1);
			}
		}
		else if(btn == confirmButton)
		{
			if ((int.Parse(ansDisplay.Text) == firstNum+secondNum && action == Action.ADD)  || (int.Parse(ansDisplay.Text) == firstNum*secondNum && action == Action.MUL) || (int.Parse(ansDisplay.Text) == firstNum-secondNum && action == Action.SUB) || (int.Parse(ansDisplay.Text) == firstNum/secondNum && action == Action.DIV))
			{
				ansDisplay.BackgroundColor = Colors.Green;
			}
			else
			{
				ansDisplay.BackgroundColor = Colors.Red;
			}
			Init();
			await Task.Delay(1000);
			ansDisplay.BackgroundColor = Colors.White;

		}
		else
		{
			if(ansDisplay.Text == "0")
			{
				ansDisplay.Text = ansDisplay.Text.Substring(0, ansDisplay.Text.Length - 1);
			}
			ansDisplay.Text += btn.Text[0];
		}
	}
}
