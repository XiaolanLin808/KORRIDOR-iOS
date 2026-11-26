using UnityEngine;

[CreateAssetMenu(fileName = "ItemConfig_", menuName = "Configs/Item", order = 4)]
public class ItemConfig : ScriptableObject
{
	public string itemName;

	public Bonus[] bonuses;

	public ItemType type;

	public ItemRequirement requirement;

	public Color color;

	public bool unlockable;

	public bool rare;

	public Sprite sprite;

	public Mesh mesh;

	public Vector3 meshOffset;

	public Vector3 meshRotation;

	public Material material;

	public Texture2D mask;

	public Color gateColor;

	public string associatedRune;

	public string ItemId;

	public string soundName;

	public string putDownSoundName;

	public string requiredTrivia;

	[Header("Shops")]
	public int price;

	public int sellPrice;

	public Currency currency;

	public int offeringAmount;

	[HideInInspector]
	public int hash;

	public string ItemNameTranslated()
	{
		if (type == ItemType.rune)
		{
			return R.TranslationFromKey("RuneName_" + itemName);
		}
		if (type == ItemType.trinket)
		{
			return R.TranslationFromKey(ItemId);
		}
		return R.TranslationFromKey(itemName);
	}

	public string ItemDetails()
	{
		string text = "";
		string text2 = R.TranslationFromKey(ItemId, returnError: false);
		bool flag = false;
		bool flag2 = false;
		if (text2 != "")
		{
			text = text + text2 + "\n\n";
		}
		for (int i = 0; i < bonuses.Length; i++)
		{
			if (bonuses[i].type.ToString().Contains("blood") && !flag)
			{
				flag = true;
				text = text + R.TranslationFromKey("blooddescription") + "\n\n";
			}
			else if (bonuses[i].type.ToString().Contains("holy") && !flag2)
			{
				flag2 = true;
				text = text + R.TranslationFromKey("holydescription") + "\n\n";
			}
			else if (bonuses[i].type == BonusType.weight)
			{
				text += R.TranslationFromKey("weightdescription");
			}
		}
		return text;
	}
}
