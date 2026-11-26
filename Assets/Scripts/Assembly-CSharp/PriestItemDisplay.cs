using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PriestItemDisplay : MonoBehaviour
{
	[SerializeField]
	private SkinnedMeshRenderer[] skinnedMrs;

	[SerializeField]
	private MeshRenderer[] mrs;

	[SerializeField]
	private TextMeshPro bonusTM;

	[SerializeField]
	private DiegeticItemDisplay diegeticItemDisplay;

	[SerializeField]
	private DiegeticItemDisplay diegeticItemDisplay_secondGem;

	public bool twoGems;

	public void Hide()
	{
		((Graphic)bonusTM).DOFade(0f, 0f);
		diegeticItemDisplay.gameObject.SetActive(value: false);
		diegeticItemDisplay_secondGem.gameObject.SetActive(value: false);
	}

	public void RefreshDisplay(string itemID)
	{
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		for (int i = 0; i < skinnedMrs.Length; i++)
		{
			skinnedMrs[i].materials[0].SetColor("_Color", itemConfig.color);
		}
		for (int j = 0; j < mrs.Length; j++)
		{
			mrs[j].materials[0].color = itemConfig.color;
		}
		if (itemConfig.ItemId.Contains("rune"))
		{
			bonusTM.text = itemConfig.ItemNameTranslated();
		}
		else
		{
			bonusTM.text = R.ItemDescription(itemConfig.ItemId, (!twoGems) ? 1 : 2);
		}
		diegeticItemDisplay.Display(itemConfig);
		if (diegeticItemDisplay_secondGem != null)
		{
			diegeticItemDisplay_secondGem.Display(itemConfig);
		}
	}

	public void ShowGem()
	{
		diegeticItemDisplay.gameObject.SetActive(value: true);
		if (diegeticItemDisplay_secondGem != null)
		{
			diegeticItemDisplay_secondGem.gameObject.SetActive(twoGems);
		}
	}

	public void ShowDescription()
	{
		((Graphic)bonusTM).DOFade(1f, R.gs.fadeInfoSpeed);
	}
}
