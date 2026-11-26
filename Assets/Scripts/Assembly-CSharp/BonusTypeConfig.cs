using UnityEngine;

[CreateAssetMenu(fileName = "BonusTypeConfig_", menuName = "Configs/Bonus Type", order = 13)]
public class BonusTypeConfig : ScriptableObject
{
	public BonusType type;

	public bool hideValue;

	public bool cannotBeNegative;

	public bool flip;

	public bool canBePlural;

	public bool noPlus;

	public string DescriptionFromCurrentLanguage()
	{
		return R.TranslationFromKey(type.ToString());
	}
}
