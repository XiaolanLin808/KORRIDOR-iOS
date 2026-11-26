using UnityEngine;

[CreateAssetMenu(fileName = "ShopOfferingConfig_", menuName = "Configs/Shop", order = 12)]
public class ShopConfig : ScriptableObject
{
	public string shopName;

	public ItemConfig[] offeredItems;

	public bool requireGemsToMakeOffers;

	public bool requireMarksToMakeOffers;

	public int offeringAmount;

	public bool mark;
}
