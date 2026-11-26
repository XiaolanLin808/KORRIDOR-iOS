using TMPro;
using UnityEngine;

public class FixedTextTranslator : FixedTextTranslator_UI
{
	[SerializeField]
	private TextMeshPro tm_3D;

	public override void GetText()
	{
		if (!tm_3D)
		{
			tm_3D = GetComponent<TextMeshPro>();
		}
		if (tm_3D != null)
		{
			baseFontAsset = tm_3D.font;
			key = ((overrideKey == "") ? tm_3D.text : overrideKey);
			baseFontSize = tm_3D.fontSize;
		}
		else
		{
			Debug.LogError(base.name + " has no text! (Parent: )" + base.transform.parent.name);
		}
	}

	public override void SetText(string text)
	{
		if (R.init && (bool)tm_3D)
		{
			tm_3D.text = text;
		}
	}

	public override void SetFontSize(float fontSize)
	{
		if (R.init && (bool)tm_3D)
		{
			tm_3D.fontSize = fontSize;
		}
	}

	public override void SetFont(TMP_FontAsset font)
	{
		if (R.init && (bool)tm_3D)
		{
			tm_3D.font = font;
		}
	}
}
