using TMPro;
using UnityEngine;

public class MenuButtonUI : MonoBehaviour
{
	private TextMeshProUGUI tm;

	public bool start;

	[SerializeField]
	private GameObject highlight;

	[SerializeField]
	private GameObject undertext;

	[SerializeField]
	private TextMeshProUGUI tm_winStreak;

	[SerializeField]
	private TextMeshProUGUI tm_winStreak_ru;

	public bool underlines;

	public bool vanishes;

	private void Awake()
	{
		tm = GetComponentInChildren<TextMeshProUGUI>();
		EndHovering();
	}

	private void Start()
	{
		if (tm_winStreak != null)
		{
			tm_winStreak.text = "";
		}
		if (tm_winStreak_ru != null)
		{
			tm_winStreak_ru.text = "";
		}
	}

	private void Update()
	{
		if (start && Data.saveFile.winStreak > 0)
		{
			if (Data.saveFile.language == Language.russian)
			{
				tm_winStreak.text = R.TranslationFromKey("win streak");
				tm_winStreak_ru.text = Data.saveFile.winStreak.ToString();
			}
			else
			{
				tm_winStreak.text = R.TranslationFromKey("win streak") + ": " + Data.saveFile.winStreak;
				tm_winStreak_ru.text = "";
			}
		}
	}

	private bool Underlining()
	{
		return tm.text.Contains("<u>");
	}

	public void StartHovering()
	{
		if (underlines)
		{
			if (!Underlining() && tm != null)
			{
				tm.text = "<u>" + tm.text + "</u>";
			}
		}
		else if (tm != null)
		{
			tm.maxVisibleCharacters = 1000;
		}
		if (tm_winStreak != null)
		{
			tm_winStreak.gameObject.SetActive(value: true);
		}
		if (tm_winStreak_ru != null && Data.saveFile.language == Language.russian)
		{
			tm_winStreak_ru.gameObject.SetActive(value: true);
		}
		if (highlight != null)
		{
			highlight.SetActive(value: true);
		}
	}

	public void EndHovering()
	{
		if (underlines)
		{
			if (Underlining() && tm != null)
			{
				string text = tm.text;
				tm.text = "";
				for (int i = 3; i < text.Length - 4; i++)
				{
					tm.text += text[i];
				}
			}
		}
		else if (tm != null && vanishes)
		{
			tm.maxVisibleCharacters = 0;
		}
		if (tm_winStreak != null)
		{
			tm_winStreak.gameObject.SetActive(value: false);
		}
		if (tm_winStreak_ru != null)
		{
			tm_winStreak_ru.gameObject.SetActive(value: false);
		}
		if (highlight != null)
		{
			highlight.SetActive(value: false);
		}
	}
}
