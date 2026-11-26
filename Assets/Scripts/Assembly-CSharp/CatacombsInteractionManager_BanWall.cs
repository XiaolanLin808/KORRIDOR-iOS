using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CatacombsInteractionManager_BanWall : CatacombsInteractionManager
{
	[SerializeField]
	private BanPage[] pickers;

	public List<ItemConfig> configs;

	public override void InteractionUpdate()
	{
		if (!deployed)
		{
			Deploy();
		}
	}

	private void Deploy()
	{
		deployed = true;
		List<int> list = new List<int>();
		int num = 0;
		for (int i = 0; i < R.ls.runeItemPool.items.Length; i++)
		{
			if (!Data.saveFile.currentGameSave.bannedItems.Contains(R.ls.runeItemPool.items[i].ItemId) && !Data.saveFile.currentGameSave.itemIDs.Contains(R.ls.runeItemPool.items[i].ItemId) && !Data.saveFile.currentGameSave.favoredItems.Contains(R.ls.runeItemPool.items[i].ItemId) && (!R.ls.runeItemPool.items[i].unlockable || Data.saveFile.unlockedItems.Contains(R.ls.runeItemPool.items[i].ItemId)))
			{
				list.Add(i);
			}
		}
		List<int> list2 = list.OrderBy((int x) => Random.value).ToList();
		configs = new List<ItemConfig>();
		int num2 = 0;
		for (int num3 = 0; num3 < Data.saveFile.banPages.Length; num3++)
		{
			if (Data.saveFile.banPages[num3])
			{
				num2++;
			}
		}
		for (int num4 = 0; num4 < pickers.Length; num4++)
		{
			pickers[num4].gameObject.SetActive(value: false);
		}
		if (num2 <= 0)
		{
			return;
		}
		for (int num5 = 0; num5 < list2.Count; num5++)
		{
			configs.Add(R.ls.runeItemPool.items[list2[num5]]);
			num++;
			if (num >= num2)
			{
				break;
			}
		}
		int count = configs.Count;
		for (int num6 = 0; num6 < count; num6++)
		{
			pickers[num6].gameObject.SetActive(value: true);
			pickers[num6].SetConfig(configs[num6]);
		}
	}
}
