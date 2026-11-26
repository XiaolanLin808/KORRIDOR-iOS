using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemsUI : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private GameObject itemDisplayTemplate;

	[SerializeField]
	private RectTransform trinketParent;

	[SerializeField]
	private RectTransform tempRuneParent;

	[SerializeField]
	private RectTransform permRuneParent;

	private List<ItemDisplayUI> itemDisplays;

	[SerializeField]
	private RectTransform gemsParent;

	[SerializeField]
	private TextMeshProUGUI tm_sell;

	[SerializeField]
	private GameObject sellParent;

	[SerializeField]
	private List<Image> images_bannedRunes;

	[SerializeField]
	private List<Image> images_favoredRunes;

	[SerializeField]
	private RectTransform bannedParent;

	[SerializeField]
	private RectTransform favoredParent;

	public static ItemsUI I;

	public float yDistance;

	public float xDistance;

	public float xDistance_gem;

	public float inventoryYDistance;

	public float saleYDistance;

	public float saleMoveSpeed;

	[SerializeField]
	private int wrappingAmount;

	[SerializeField]
	private int gemWrappingAmount;

	[SerializeField]
	private TextMeshProUGUI tm_stats;

	[SerializeField]
	private TextMeshProUGUI tm_stats_rus;

	[SerializeField]
	private GameObject statsParent;

	[SerializeField]
	private GameObject fav;

	[SerializeField]
	private GameObject ban;

	[SerializeField]
	private TextMeshProUGUI tm_level;

	[SerializeField]
	private TextMeshProUGUI tm_level_ru;

	private float hideTime;

	private bool displayed = true;

	private Vector2 lastMousPos;

	public List<string> uniqueIDs;

	public List<int> counts;

	public bool updateDisplay;

	private void Awake()
	{
		I = this;
		itemDisplayTemplate.gameObject.SetActive(value: false);
		itemDisplays = new List<ItemDisplayUI>();
		statsParent.SetActive(value: false);
	}

	public void Blink()
	{
		StartCoroutine(BlinkCoroutine());
	}

	private IEnumerator BlinkCoroutine()
	{
		for (int i = 0; i < itemDisplays.Count; i++)
		{
			if (itemDisplays[i].currentAmount > 0 && itemDisplays[i].itemID.Contains("gem"))
			{
				itemDisplays[i].SlowBlink();
				yield return new WaitForSeconds(0.1f);
			}
		}
	}

	public void Display()
	{
		displayed = true;
	}

	public void Hide()
	{
		displayed = false;
	}

	private void UpdateStats()
	{
		if (Data.saveFile.language == Language.russian)
		{
			tm_stats_rus.gameObject.SetActive(value: true);
			tm_stats.text = "";
			tm_stats.text += R.TranslationFromKey("baseDamage");
			tm_stats.text += "\n";
			tm_stats.text += R.TranslationFromKey("fireratestat");
			tm_stats.text += "\n";
			tm_stats.text += R.TranslationFromKey("weight");
			tm_stats.text += "\n";
			tm_stats.text += R.TranslationFromKey("regen");
			float num = (float)Mathf.RoundToInt(1f / Player.ReloadTime() * 100f) / 100f;
			tm_stats_rus.text = "";
			tm_stats_rus.text += Player.Damage();
			tm_stats_rus.text += "\n";
			TextMeshProUGUI textMeshProUGUI = tm_stats_rus;
			textMeshProUGUI.text = textMeshProUGUI.text + num + "/s";
			tm_stats_rus.text += "\n";
			tm_stats_rus.text += Player.TotalAmountFromBonusType(BonusType.weight);
			tm_stats_rus.text += "\n";
			tm_stats_rus.text += Mathf.RoundToInt(Player.Regen());
			if (Player.HasHoly())
			{
				tm_stats.text += "\n";
				tm_stats.text += R.TranslationFromKey("holycooldownstat");
				tm_stats_rus.text += "\n";
				tm_stats_rus.text += (float)Mathf.RoundToInt(Player.HolyCooldown() * 100f) / 100f;
			}
		}
		else
		{
			tm_stats_rus.gameObject.SetActive(value: false);
			tm_stats.text = "";
			TextMeshProUGUI textMeshProUGUI2 = tm_stats;
			textMeshProUGUI2.text = textMeshProUGUI2.text + R.TranslationFromKey("baseDamage") + ":" + Player.Damage();
			tm_stats.text += "\n";
			float num2 = (float)Mathf.RoundToInt(1f / Player.ReloadTime() * 100f) / 100f;
			TextMeshProUGUI textMeshProUGUI3 = tm_stats;
			textMeshProUGUI3.text = textMeshProUGUI3.text + R.TranslationFromKey("fireratestat") + ":" + num2 + " /s";
			tm_stats.text += "\n";
			TextMeshProUGUI textMeshProUGUI4 = tm_stats;
			textMeshProUGUI4.text = textMeshProUGUI4.text + R.TranslationFromKey("weight") + ":" + Player.TotalAmountFromBonusType(BonusType.weight);
			tm_stats.text += "\n";
			TextMeshProUGUI textMeshProUGUI5 = tm_stats;
			textMeshProUGUI5.text = textMeshProUGUI5.text + R.TranslationFromKey("regen") + ":" + Mathf.RoundToInt(Player.Regen());
			if (Player.HasHoly())
			{
				tm_stats.text += "\n";
				textMeshProUGUI3 = tm_stats;
				textMeshProUGUI3.text = textMeshProUGUI3.text + R.TranslationFromKey("holycooldownstat") + ": " + (float)Mathf.RoundToInt(Player.HolyCooldown() * 100f) / 100f + "s";
			}
		}
		statsParent.SetActive(value: false);
		if (!R.InTutorial())
		{
			if (AnyHovering() || In.TabHeld() || (Data.saveFile.alwaysDisplayInventory && Data.saveFile.playedOnce))
			{
				statsParent.SetActive(value: true);
			}
			else if ((bool)MainManager.I && MainManager.I.gameState == GameState.pause)
			{
				statsParent.SetActive(value: true);
			}
		}
	}

	public void RefreshBannedFavored()
	{
		int count = Data.saveFile.currentGameSave.bannedItems.Count;
		ban.SetActive((float)count > 0f);
		for (int i = 0; i < count; i++)
		{
			if (images_bannedRunes.Count <= i)
			{
				images_bannedRunes.Add(Object.Instantiate(images_bannedRunes[0], bannedParent.transform).GetComponent<Image>());
			}
			images_bannedRunes[i].gameObject.SetActive(value: true);
			images_bannedRunes[i].sprite = R.ItemConfigByID(Data.saveFile.currentGameSave.bannedItems[i]).sprite;
			images_bannedRunes[i].GetComponent<RectTransform>().anchoredPosition = new Vector3(-45f * (float)(i + 1), 0f);
		}
		if (images_bannedRunes.Count > count)
		{
			for (int j = count; j < images_bannedRunes.Count; j++)
			{
				images_bannedRunes[j].gameObject.SetActive(value: false);
			}
		}
		count = Data.saveFile.currentGameSave.favoredItems.Count;
		fav.SetActive((float)count > 0f);
		for (int k = 0; k < count; k++)
		{
			if (images_favoredRunes.Count <= k)
			{
				images_favoredRunes.Add(Object.Instantiate(images_favoredRunes[0], favoredParent.transform).GetComponent<Image>());
			}
			images_favoredRunes[k].gameObject.SetActive(value: true);
			images_favoredRunes[k].sprite = R.ItemConfigByID(Data.saveFile.currentGameSave.favoredItems[k]).sprite;
			images_favoredRunes[k].GetComponent<RectTransform>().anchoredPosition = new Vector3(-45f * (float)(k + 1), 0f);
		}
		if (images_favoredRunes.Count > count)
		{
			for (int l = count; l < images_favoredRunes.Count; l++)
			{
				images_favoredRunes[l].gameObject.SetActive(value: false);
			}
		}
	}

	private void Update()
	{
		if (!R.gs.enableUI)
		{
			parent.SetActive(value: false);
			return;
		}
		sellParent.SetActive(value: false);
		UpdateStats();
		tm_level.text = "";
		tm_level_ru.text = "";
		if (!R.InTutorial())
		{
			if (Data.saveFile.language == Language.russian)
			{
				tm_level.text = R.TranslationFromKey("level");
				tm_level_ru.text = (Data.saveFile.currentGameSave.currentStage + (MainManager.I ? MainManager.I.endlessLevel : 0) + 1).ToString();
			}
			else
			{
				tm_level.text = R.TranslationFromKey("level") + " " + (Data.saveFile.currentGameSave.currentStage + (MainManager.I ? MainManager.I.endlessLevel : 0) + 1);
			}
		}
		if ((bool)MainManager.I)
		{
			if (MainManager.I.gameState == GameState.pause)
			{
				parent.SetActive(value: true);
				return;
			}
			if (MainManager.I.leavingScene)
			{
				parent.gameObject.SetActive(value: false);
				return;
			}
			if (MainManager.I.gameState == GameState.boss)
			{
				parent.gameObject.SetActive(value: false);
				return;
			}
		}
		if (displayed)
		{
			if (Data.saveFile.controlMode == ControlMode.mouse)
			{
				if (!Data.saveFile.alwaysDisplayInventory)
				{
					parent.SetActive(AnyHovering());
				}
				else
				{
					parent.SetActive(value: true);
				}
			}
			else
			{
				if (lastMousPos == In.MousePosition())
				{
					hideTime += Time.deltaTime;
				}
				else
				{
					lastMousPos = In.MousePosition();
					hideTime = 0f;
				}
				if (hideTime > 4f && !Data.saveFile.alwaysDisplayInventory)
				{
					parent.SetActive(value: false);
					return;
				}
			}
			sellParent.SetActive(value: false);
			if ((bool)CatacombsManager.I && CatacombsManager.I.currentInteractionManager.deployed && CatacombsManager.I.currentInteractionManager is CatacombsInteractionManager_Shop)
			{
				sellParent.SetActive(value: true);
				tm_sell.text = "sell for " + 100f * Player.GoldMultiplier() + "g";
			}
			parent.SetActive(value: true);
			DisplayItems();
		}
		else
		{
			parent.SetActive(value: false);
		}
	}

	private bool AnyHovering()
	{
		for (int i = 0; i < itemDisplays.Count; i++)
		{
			if (itemDisplays[i].Hovering())
			{
				return true;
			}
		}
		if ((bool)CatacombsManager.I && CatacombsManager.I.currentInteractionManager is CatacombsInteractionManager_Shop && (CatacombsManager.I.currentInteractionManager as CatacombsInteractionManager_Shop).preparingSale)
		{
			return true;
		}
		return false;
	}

	public float ItemDisplayYDistance()
	{
		float num = yDistance;
		int num2 = Data.saveFile.currentGameSave.itemIDs.Count;
		while (num2 > 15)
		{
			num2 -= 3;
			num += (float)(25 - num2);
		}
		return num;
	}

	public void DisplayItems()
	{
		if (!updateDisplay)
		{
			return;
		}
		updateDisplay = false;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		int num8 = 0;
		int num9 = 0;
		uniqueIDs = new List<string>();
		counts = new List<int>();
		for (int i = 0; i < Data.saveFile.currentGameSave.itemIDs.Count; i++)
		{
			string text = Data.saveFile.currentGameSave.itemIDs[i];
			ItemConfig itemConfig = R.ItemConfigByID(Data.saveFile.currentGameSave.itemIDs[i]);
			if (uniqueIDs.Contains(text) && !text.Contains("trinket"))
			{
				counts[uniqueIDs.IndexOf(text)]++;
				continue;
			}
			uniqueIDs.Add(text);
			counts.Add(1);
			if (itemConfig.type == ItemType.trinket)
			{
				num3++;
				num5++;
				if (num5 >= 5)
				{
					num5 = 0;
					num9++;
				}
			}
		}
		num5 = 0;
		int count = uniqueIDs.Count;
		for (int j = 0; j < count; j++)
		{
			bool flag = uniqueIDs[j].Contains("permanent");
			ItemConfig itemConfig2 = R.ItemConfigByID(uniqueIDs[j]);
			if (itemDisplays.Count < count)
			{
				itemDisplays.Add(Object.Instantiate(itemDisplayTemplate, tempRuneParent.transform).GetComponent<ItemDisplayUI>());
			}
			itemDisplays[j].gameObject.SetActive(value: true);
			float num10 = 0f;
			float num11 = 0f;
			switch (itemConfig2.type)
			{
			case ItemType.gem:
				num4++;
				itemDisplays[j].parent = gemsParent.transform;
				num10 = 0f;
				switch (itemConfig2.ItemId)
				{
				case "gem_damage":
					num11 = 0f;
					break;
				case "gem_reload":
					num11 = 1f;
					break;
				case "gem_regen":
					num11 = 2f;
					break;
				case "gem_armor":
					num11 = 3f;
					break;
				case "gem_holy":
					num11 = 4f;
					break;
				}
				break;
			case ItemType.trinket:
				num11 = num5;
				num10 = num7;
				num5++;
				if (num5 >= ((num3 > 40) ? 7 : ((num3 > 20) ? 6 : 5)))
				{
					num5 = 0;
					num7++;
					num6++;
				}
				itemDisplays[j].parent = trinketParent.transform;
				break;
			case ItemType.rune:
				num11 = 0f;
				if (flag)
				{
					num10 = num;
					if (num3 > 0)
					{
						num10 += (float)num9;
					}
					num++;
					itemDisplays[j].parent = permRuneParent.transform;
				}
				else
				{
					num10 = num2;
					if (num3 > 0)
					{
						num10 += (float)num9;
					}
					num2++;
					itemDisplays[j].parent = tempRuneParent.transform;
				}
				break;
			}
			itemDisplays[j].Display(uniqueIDs[j], counts[j]);
			if (itemDisplays[j].currentAmount != counts[j])
			{
				itemDisplays[j].GainAnim();
			}
			num10 *= yDistance;
			num11 *= xDistance_gem;
			itemDisplays[j].rt.anchoredPosition = new Vector2(num11, num10);
		}
		if (itemDisplays.Count > count)
		{
			for (int k = count; k < itemDisplays.Count; k++)
			{
				itemDisplays[k].gameObject.SetActive(value: false);
			}
		}
		tempRuneParent.anchoredPosition = new Vector2(tempRuneParent.anchoredPosition.x, -175 + num8 * num7);
		permRuneParent.anchoredPosition = new Vector2(permRuneParent.anchoredPosition.x, -175 + num8 * num7);
	}
}
