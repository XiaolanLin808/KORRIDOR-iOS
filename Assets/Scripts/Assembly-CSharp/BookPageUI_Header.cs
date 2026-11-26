using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookPageUI_Header : BookPageUI
{
	[SerializeField]
	private TextMeshProUGUI tm_triviaTitle;

	[SerializeField]
	private Image image_cover;

	[SerializeField]
	private TextMeshProUGUI tm_pageCount;

	[SerializeField]
	private Image image_frame;

	public void DisplayHeader(string title, Sprite sprite, Color color)
	{
		Display();
		tm_triviaTitle.text = title;
		image_cover.sprite = sprite;
		image_frame.color = color;
	}
}
