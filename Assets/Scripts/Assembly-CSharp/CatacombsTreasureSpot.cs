using UnityEngine;

public class CatacombsTreasureSpot : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private DiegeticItemDisplay itemDisplay;

	[SerializeField]
	private GameObject markParent;

	[SerializeField]
	private GameObject goldenParent;

	[SerializeField]
	private GameObject rerollParent;

	[SerializeField]
	private string requiredTrivia;

	public void TreasureSpotUpdate()
	{
		if (!Data.saveFile.currentGameSave.treasuresGenerated || !base.transform.parent.gameObject.activeInHierarchy)
		{
			return;
		}
		if (SpotData().obtained || SpotData().treasure == CatacombsTreasure.none)
		{
			parent.SetActive(value: false);
			return;
		}
		if (SpotData().treasure == CatacombsTreasure.gem_holy && !Player.HasHoly())
		{
			parent.SetActive(value: false);
			return;
		}
		if (SpotData().treasure == CatacombsTreasure.golden && !Data.saveFile.unlockedTrivia.Contains("A4"))
		{
			parent.SetActive(value: false);
			return;
		}
		if (requiredTrivia != "" && !Data.saveFile.drawnTrivia.Contains(requiredTrivia))
		{
			parent.SetActive(value: false);
			return;
		}
		parent.SetActive(value: true);
		itemDisplay.gameObject.SetActive(value: false);
		markParent.SetActive(value: false);
		rerollParent.SetActive(value: false);
		goldenParent.SetActive(value: false);
		switch (SpotData().treasure)
		{
		case CatacombsTreasure.gem_damage:
			itemDisplay.gameObject.SetActive(value: true);
			itemDisplay.Display(R.ls.gemItemPool.items[0]);
			break;
		case CatacombsTreasure.gem_reload:
			itemDisplay.gameObject.SetActive(value: true);
			itemDisplay.Display(R.ls.gemItemPool.items[1]);
			break;
		case CatacombsTreasure.gem_regen:
			itemDisplay.gameObject.SetActive(value: true);
			itemDisplay.Display(R.ls.gemItemPool.items[2]);
			break;
		case CatacombsTreasure.gem_armor:
			itemDisplay.gameObject.SetActive(value: true);
			itemDisplay.Display(R.ls.gemItemPool.items[3]);
			break;
		case CatacombsTreasure.gem_holy:
			itemDisplay.gameObject.SetActive(value: true);
			itemDisplay.Display(R.ls.gemItemPool.items[4]);
			break;
		case CatacombsTreasure.mark:
			markParent.SetActive(value: true);
			PlayerAnimation.I.PickupItem();
			break;
		case CatacombsTreasure.reroll:
			rerollParent.SetActive(value: true);
			PlayerAnimation.I.PickupItem();
			break;
		case CatacombsTreasure.golden:
			goldenParent.SetActive(value: true);
			PlayerAnimation.I.PickupItem();
			break;
		case CatacombsTreasure.lore:
			break;
		}
	}

	public void Hover()
	{
	}

	public void StopHovering()
	{
	}

	public void Click()
	{
		if (!SpotData().obtained && SpotData().treasure != CatacombsTreasure.none)
		{
			TryObtain();
		}
	}

	private void TryObtain()
	{
		if (!SpotData().obtained && SpotData().treasure != CatacombsTreasure.none && (SpotData().treasure != CatacombsTreasure.gem_holy || Player.HasHoly()))
		{
			if (requiredTrivia != "")
			{
				Data.saveFile.unlockedTrivia.Contains(requiredTrivia);
			}
			SpotData().obtained = true;
			switch (SpotData().treasure)
			{
			case CatacombsTreasure.gem_armor:
				Player.GetItem("gem_armor");
				PlayerDisplay.I.CatacombsGemFeedback(3, 1);
				Analytics.CheckLootedCatacombTreasure("Gem");
				break;
			case CatacombsTreasure.gem_damage:
				Player.GetItem("gem_damage");
				PlayerDisplay.I.CatacombsGemFeedback(0, 1);
				Analytics.CheckLootedCatacombTreasure("Gem");
				break;
			case CatacombsTreasure.gem_holy:
				Player.GetItem("gem_holy");
				Analytics.CheckLootedCatacombTreasure("Gem");
				PlayerDisplay.I.CatacombsGemFeedback(4, 1);
				break;
			case CatacombsTreasure.gem_regen:
				Player.GetItem("gem_regen");
				Analytics.CheckLootedCatacombTreasure("Gem");
				PlayerDisplay.I.CatacombsGemFeedback(2, 1);
				break;
			case CatacombsTreasure.gem_reload:
				Player.GetItem("gem_reload");
				PlayerDisplay.I.CatacombsGemFeedback(1, 1);
				Analytics.CheckLootedCatacombTreasure("Gem");
				break;
			case CatacombsTreasure.mark:
				MessageUI.I.DisplayCatacombsMessage("+" + R.TranslationFromKey("1 seal!"));
				Player.GainMark(1);
				Analytics.CheckLootedCatacombTreasure("Mark");
				SoundManager.PlaySound("Mark");
				break;
			case CatacombsTreasure.reroll:
				MessageUI.I.DisplayCatacombsMessage("+" + R.TranslationFromKey("1 reroll!"));
				Data.saveFile.currentGameSave.rerolls++;
				Analytics.CheckLootedCatacombTreasure("Reroll");
				SoundManager.PlaySound("GetReroll");
				break;
			case CatacombsTreasure.golden:
				MessageUI.I.DisplayCatacombsMessage("+" + R.TranslationFromKey("1 guilded imp value!"));
				Data.saveFile.currentGameSave.permanentGoldenImpBonus++;
				SoundManager.PlaySound("Sell_Gold");
				break;
			}
			Data.Save();
		}
	}

	private CatacombsTreasureSpotData SpotData()
	{
		for (int i = 0; i < Data.saveFile.currentGameSave.treasureSpotData.Count; i++)
		{
			if (Data.saveFile.currentGameSave.treasureSpotData[i].uniqueID == base.gameObject.name)
			{
				return Data.saveFile.currentGameSave.treasureSpotData[i];
			}
		}
		Debug.LogError("Aberration paradoxale");
		return null;
	}
}
