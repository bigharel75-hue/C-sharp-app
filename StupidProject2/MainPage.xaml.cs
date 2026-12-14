namespace StupidProject2;

public partial class MainPage : ContentPage
{
	enum actions
	{
		ADD, SUB, MUL, DIV, NONE
	}
	actions action = actions.NONE;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnButtonClicked(object? sender, EventArgs e)
	{
		var senderBtn = (Button)sender!;
		if (senderBtn == deleatButton && Qdisplay.Text != "")
		{
			Qdisplay.Text = Qdisplay.Text[0..^1];
		}
		else if(senderBtn == confirmButton && Qdisplay.Text != "")
		{
			switch (action)
			{
				case actions.ADD:
					Qdisplay.Text = (int.Parse(Qdisplay.Text.Split("+")[0]) + int.Parse(Qdisplay.Text.Split("+")[1])).ToString();
					break;
				case actions.MUL:
					Qdisplay.Text = (int.Parse(Qdisplay.Text.Split("x")[0]) * int.Parse(Qdisplay.Text.Split("x")[1])).ToString();
					break;
				case actions.SUB:
					Qdisplay.Text = (int.Parse(Qdisplay.Text.Split("-")[0]) - int.Parse(Qdisplay.Text.Split("-")[1])).ToString();
					break;
				case actions.DIV:
					Qdisplay.Text = (int.Parse(Qdisplay.Text.Split("/")[0]) / int.Parse(Qdisplay.Text.Split("/")[1])).ToString();
					break;
				case actions.NONE:
					return;
			}
			action = actions.NONE;
		}
		else if (action == actions.NONE || int.TryParse(senderBtn.Text, out _))
		{
			if (senderBtn == add)
			{
				action = actions.ADD;	
			}
			else if (senderBtn == sub)
			{
				action = actions.SUB;	
			}
			else if (senderBtn == mul)
			{
				action = actions.MUL;	
			}
			else if (senderBtn == div)
			{
					action = actions.DIV;	
			}
			Qdisplay.Text += senderBtn.Text;
		}
	}
}
