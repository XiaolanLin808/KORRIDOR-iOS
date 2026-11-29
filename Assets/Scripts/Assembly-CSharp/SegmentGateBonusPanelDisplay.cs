using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SegmentGateBonusPanelDisplay : MonoBehaviour
{
	[SerializeField]
	private TextMeshPro tm;

	[SerializeField]
	private DiegeticItemDisplay diegeticItemDisplay;

	[SerializeField]
	private MeshRenderer mr;

	[SerializeField]
	private SpriteRenderer sr_rune;

	private string itemID;

	public void Display(string _itemID)
	{
		itemID = _itemID;
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		mr.gameObject.SetActive(value: true);
		mr.material.SetColor("_Color", itemConfig.color);
		diegeticItemDisplay.gameObject.SetActive(value: false);
		if (itemID.Contains("rune"))
		{
			tm.text = itemConfig.ItemNameTranslated();
			if (Data.saveFile.alwaysShowRuneDescriptions)
			{
				tm.text += "\n<size=55%>" + R.ItemDescription(itemID) + "</size>";
			}
			diegeticItemDisplay.spinning = false;
		}
		else
		{
			tm.text = R.ItemDescription(itemID);
			diegeticItemDisplay.spinning = true;
		}
		diegeticItemDisplay.gameObject.SetActive(value: true);
		sr_rune.gameObject.SetActive(value: false);
		if (diegeticItemDisplay != null)
		{
			diegeticItemDisplay.Display(R.ItemConfigByID(itemID));
		}
	}

	public void FadeOut(float speed = 0.15f)
	{
		((Graphic)tm).DOFade(0f, speed);
		mr.gameObject.SetActive(value: false);
		if (diegeticItemDisplay != null)
		{
			diegeticItemDisplay.gameObject.SetActive(value: false);
		}
	}

	public void FadeIn()
	{
		((Graphic)tm).DOFade(1f, 0.5f);
		mr.gameObject.SetActive(value: true);
		if (diegeticItemDisplay != null)
		{
			diegeticItemDisplay.gameObject.SetActive(value: true);
		}
	}
}
