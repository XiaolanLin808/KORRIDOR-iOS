public class Sentence
{
	private string _sentence;

	private string _colorCode;

	private Style _style;

	public Sentence(string sentence, Style style, string colorCode)
	{
		_sentence = sentence;
		_style = style;
		_colorCode = colorCode;
	}

	public string GetStylizedSentence()
	{
		string text = "";
		string text2 = "";
		string text3 = "<#" + _colorCode + ">";
		string text4 = "</color>";
		switch (_style)
		{
		case Style.BOLD:
			text = "<b>";
			text2 = "</b>";
			break;
		case Style.ITALIC:
			text = "<i>";
			text2 = "</i>";
			break;
		}
		return text3 + text + _sentence + text2 + text4;
	}
}
