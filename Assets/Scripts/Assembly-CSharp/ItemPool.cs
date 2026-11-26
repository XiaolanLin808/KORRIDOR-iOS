using UnityEngine;

[CreateAssetMenu(fileName = "ItemPoolConfig_", menuName = "Configs/Item Pool", order = 4)]
public class ItemPool : ScriptableObject
{
	public ItemConfig[] items;

	public ItemConfig ConfigByID(string itemID)
	{
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i].ItemId == itemID)
			{
				return items[i];
			}
		}
		return null;
	}
}
