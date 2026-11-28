using TMPro;
using UnityEngine;

public class FixedTextTranslator_UI : MonoBehaviour
{
	[HideInInspector]
	public TextMeshProUGUI tm;

	[HideInInspector]
	public TMP_FontAsset baseFontAsset;

	[HideInInspector]
	public string key;

	[HideInInspector]
	public float baseFontSize;

	public string overrideKey = "";

	private void Awake()
	{
		if (R.init)
		{
			GetText();
		}
	}

	public virtual void GetText()
	{
		tm = GetComponent<TextMeshProUGUI>();
		baseFontAsset = tm.font;
		key = ((overrideKey == "") ? tm.text : overrideKey);
		baseFontSize = tm.fontSize;
	}

	public virtual void SetText(string text)
	{
		tm.text = text;
	}

	public virtual void SetFontSize(float fontSize)
	{
		tm.fontSize = fontSize;
	}

	public virtual void SetFont(TMP_FontAsset font)
	{
		tm.font = font;
	}

	private void Start()
	{
		if (R.init)
		{
			Refresh();
			// SettingsUI is absent when the tutorial skips the Menu scene (same NRE in the shipped game).
			if (SettingsUI.I != null)
			{
				SettingsUI.I.OnLanguageChanged.AddListener(Refresh);
				SettingsUI.I.OnReadableChanged.AddListener(Refresh);
			}
		}
	}

	public virtual void Refresh()
	{
		if (R.init)
		{
			RefreshText();
			RefreshFont();
		}
	}

	public void RefreshText()
	{
		string text = R.TranslationFromKey(key);
		SetText(text);
	}

	public void RefreshFont()
	{
		SetFontSize(baseFontSize);
		bool readableFont = Data.saveFile.readableFont;
		switch (Data.saveFile.language)
		{
		case Language.chinese:
			SetFont(R.graphic.font_chinese);
			SetFontSize(baseFontSize * 0.9f);
			return;
		case Language.japanese:
			SetFont(R.graphic.font_japanese);
			SetFontSize(baseFontSize * 0.75f);
			return;
		case Language.korean:
			SetFont(R.graphic.font_korean);
			SetFontSize(baseFontSize * 0.75f);
			return;
		case Language.turkish:
			SetFont(R.graphic.font_turkish);
			return;
		case Language.russian:
			SetFont(R.graphic.font_russian);
			SetFontSize(baseFontSize * 0.9f);
			return;
		}
		if (readableFont)
		{
			SetFontSize(baseFontSize * 0.92f);
			SetFont(R.graphic.font_chinese);
		}
		else
		{
			SetFont(baseFontAsset);
		}
	}
}
