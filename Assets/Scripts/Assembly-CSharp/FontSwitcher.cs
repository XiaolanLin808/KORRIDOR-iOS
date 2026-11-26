public class FontSwitcher : FixedTextTranslator
{
	public override void Refresh()
	{
		if (R.init)
		{
			RefreshFont();
		}
	}
}
