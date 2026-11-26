public class BookPageUI_Intro : BookPageUI
{
	public override void Display()
	{
		if (R.gs.gameMode != GameMode.demo)
		{
			base.Display();
		}
	}
}
