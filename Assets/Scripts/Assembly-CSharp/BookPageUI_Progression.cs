using System.Collections;
using UnityEngine;

public class BookPageUI_Progression : BookPageUI
{
	[SerializeField]
	private Color unknownColor;

	[SerializeField]
	private Color unknownColor_icon;

	private Color[] lineColors;

	private Color[] frameColors;

	private string[] names;

	[SerializeField]
	private GameObject demoContent;

	[SerializeField]
	private RevealedContent[] revealedContent;

	private int blockID = -1;

	private bool typeDemo = true;

	public bool FullyRevealed()
	{
		return revealedContent[revealedContent.Length - 1].stage == 2;
	}

	public override void DisplayUpdate()
	{
		base.DisplayUpdate();
		if (FullyRevealed())
		{
			return;
		}
		for (int i = 0; i < revealedContent.Length; i++)
		{
			if (revealedContent[i].stage == 2 && i < revealedContent.Length - 1)
			{
				if (blockID == i + 1)
				{
					break;
				}
				if (revealedContent[i + 1].stage == 0)
				{
					StartCoroutine(WaitThenSetAvailable(i + 1));
				}
			}
		}
	}

	private IEnumerator WaitThenSetAvailable(int id)
	{
		blockID = id;
		yield return new WaitForSeconds((float)revealedContent[id - 1].tm_revealed.text.Length * TextTyper.I.typingSpeed + 0.05f);
		revealedContent[id].SetAvailable();
		blockID = -1;
	}

	public override void Display()
	{
		base.Display();
		TextTyper.I.CancelTypeOperations();
		if ((bool)MenuManager.I)
		{
			if (MenuManager.I.waitingForTutorialBookClosing && typeDemo)
			{
				typeDemo = false;
				for (int i = 0; i < revealedContent.Length; i++)
				{
					if (i == 0)
					{
						revealedContent[i].SetAvailable();
					}
					else
					{
						revealedContent[i].SetHidden();
					}
				}
			}
			else
			{
				for (int j = 0; j < revealedContent.Length; j++)
				{
					revealedContent[j].SetRevealed();
				}
			}
		}
		else
		{
			for (int k = 0; k < revealedContent.Length; k++)
			{
				revealedContent[k].SetRevealed();
			}
		}
	}
}
