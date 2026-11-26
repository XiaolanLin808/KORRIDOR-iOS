using UnityEngine;

public class ItemPickerUI : MonoBehaviour
{
	public static ItemPickerUI I;

	public GameObject parent;

	public int credits_gem;

	public int credits_rune;

	public int credits_permanentRunes;

	public int credits_blessing;

	private void Awake()
	{
		I = this;
		Hide();
	}

	public void StartPicking()
	{
		parent.SetActive(value: true);
		credits_permanentRunes = R.gs.customStart_stage;
		credits_gem = 0;
		credits_rune = 0;
		if ((bool)MainManager.I)
		{
			int customStart_segment = R.gs.customStart_segment;
			if (R.gs.customStart_segment > 5)
			{
				credits_gem += Mathf.RoundToInt((float)R.gs.CurrentCustomStartConfig().customStart_priestCreditsPerStage * (float)R.gs.customStart_segment / 33f);
			}
			else if (R.gs.customStart_segment > 2)
			{
				credits_gem += Mathf.RoundToInt((float)R.gs.customStart_segment / 2f);
			}
			for (int i = 0; i < R.ls.runeSegments.Length; i++)
			{
				if (R.gs.customStart_segment > R.ls.runeSegments[i])
				{
					credits_rune++;
				}
			}
			int num = customStart_segment - credits_rune;
			if (R.gs.customStart_segment > 10)
			{
				num--;
			}
			if (R.gs.customStart_segment > 22)
			{
				num--;
			}
			credits_gem += num;
		}
		credits_gem += Data.saveFile.currentGameSave.currentStage * (30 - R.ls.runeSegments.Length);
		credits_gem += Data.saveFile.currentGameSave.currentStage * R.gs.CurrentCustomStartConfig().customStart_priestCreditsPerStage;
		if (R.gs.customStart_stage > 5)
		{
			for (int j = 0; j < R.gs.customStart_stage - 5; j++)
			{
				credits_rune += 6;
			}
		}
		if ((bool)MainManager.I && R.gs.CurrentCustomStartConfig().customStart_trinketsPerStage > 0)
		{
			credits_gem -= 5 * R.gs.customStart_stage;
		}
		int num2 = 0;
		for (int k = 0; k < credits_permanentRunes; k++)
		{
			Player.GetItem(R.ls.runeItemPool.ConfigByID(R.gs.CurrentCustomStartConfig().customStart_runes[num2]).ItemId + "-permanent");
			num2++;
			if (num2 > R.gs.CurrentCustomStartConfig().customStart_runes.Length - 1)
			{
				num2 = 0;
			}
		}
		for (int l = 0; l < 5; l++)
		{
			int num3 = Mathf.RoundToInt((float)credits_gem * R.gs.CurrentCustomStartConfig().customStart_gemProportions[l]);
			for (int m = 0; m < num3; m++)
			{
				Player.GetItem(R.ls.gemItemPool.items[l].ItemId);
			}
		}
		num2 = 0;
		for (int n = 0; n < credits_rune; n++)
		{
			Player.GetItem(R.gs.CurrentCustomStartConfig().customStart_runes[num2]);
			num2++;
			if (num2 > R.gs.CurrentCustomStartConfig().customStart_runes.Length - 1)
			{
				num2 = 0;
			}
		}
		int num4 = R.gs.CurrentCustomStartConfig().customStart_goldPerLevel * R.gs.customStart_stage;
		int num5 = R.gs.customStart_stage;
		if (!MainManager.I)
		{
			num5--;
		}
		num5 *= R.gs.CurrentCustomStartConfig().customStart_trinketsPerStage;
		int num6 = 0;
		for (int num7 = 0; num7 < num5; num7++)
		{
			for (int num8 = 0; num8 < R.ls.shops.Length; num8++)
			{
				for (int num9 = 0; num9 < R.ls.shops[num8].offeredItems.Length; num9++)
				{
					if (R.ls.shops[num8].offeredItems[num9].ItemId == R.gs.CurrentCustomStartConfig().customStart_trinkets[num6])
					{
						Player.GetItem(R.ls.shops[num8].offeredItems[num9].ItemId);
						num4 -= R.ls.shops[num8].offeredItems[num9].price;
						break;
					}
				}
			}
			num6++;
			if (num6 >= R.gs.CurrentCustomStartConfig().customStart_trinkets.Length)
			{
				num6 = 0;
			}
		}
		int num10 = 0;
		num10 += R.gs.CurrentCustomStartConfig().customStart_marksPerLevel * Data.saveFile.currentGameSave.currentStage;
		if ((bool)MainManager.I)
		{
			num4 += Mathf.RoundToInt((float)R.gs.CurrentCustomStartConfig().customStart_goldPerLevel * (float)R.gs.customStart_segment / 33f);
			num10 += Mathf.RoundToInt((float)R.gs.CurrentCustomStartConfig().customStart_marksPerLevel * (float)R.gs.customStart_segment / 33f);
			MainManager.I.Play();
		}
		Player.GainMark(num10);
		Player.GainGold(num4);
		Player.GainHP(Player.MaxHP());
		PlayerWeapon.I.RefreshSideCannons();
		Data.Save();
		Player.CalculateTotalAmounts();
		Hide();
	}

	private void Hide()
	{
		parent.SetActive(value: false);
	}
}
