using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextTyper : MonoBehaviour
{
	public static TextTyper I;

	private List<TextMeshProUGUI> typingTexts = new List<TextMeshProUGUI>();

	private List<TextMeshProUGUI> typingTexts_fast = new List<TextMeshProUGUI>();

	private float typingT;

	public float typingSpeed;

	private void Awake()
	{
		if (I != null)
		{
			Debug.Log("Two typers");
		}
		I = this;
	}

	public void TypeText(TextMeshProUGUI tm)
	{
		TypeText(tm.text, tm);
	}

	public void TypeText(string text, TextMeshProUGUI tm, bool fast = false)
	{
		tm.text = text;
		tm.maxVisibleCharacters = 0;
		if (fast)
		{
			if (!typingTexts_fast.Contains(tm))
			{
				typingTexts.Add(tm);
			}
		}
		else if (!typingTexts.Contains(tm))
		{
			typingTexts.Add(tm);
		}
	}

	public void CancelTypeOperations()
	{
		for (int num = typingTexts.Count - 1; num >= 0; num--)
		{
			typingTexts[num].maxVisibleCharacters = 0;
		}
		typingTexts.Clear();
		for (int num2 = typingTexts.Count - 1; num2 >= 0; num2--)
		{
			typingTexts_fast[num2].maxVisibleCharacters = 0;
		}
		typingTexts_fast.Clear();
	}

	private void Update()
	{
		typingT += Time.deltaTime;
		while (typingT >= typingSpeed)
		{
			typingT -= typingSpeed;
			for (int num = typingTexts.Count - 1; num >= 0; num--)
			{
				typingTexts[num].maxVisibleCharacters++;
				if (typingTexts[num].maxVisibleCharacters >= typingTexts[num].text.Length)
				{
					typingTexts.RemoveAt(num);
				}
			}
			for (int num2 = typingTexts_fast.Count - 1; num2 >= 0; num2--)
			{
				typingTexts_fast[num2].maxVisibleCharacters += 2;
				if (typingTexts_fast[num2].maxVisibleCharacters >= typingTexts_fast[num2].text.Length)
				{
					typingTexts_fast[num2].maxVisibleCharacters = typingTexts_fast[num2].text.Length;
					typingTexts_fast.RemoveAt(num2);
				}
			}
		}
	}
}
