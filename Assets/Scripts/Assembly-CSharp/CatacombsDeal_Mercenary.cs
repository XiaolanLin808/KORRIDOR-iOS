using TMPro;
using UnityEngine;

public class CatacombsDeal_Mercenary : CatacombsDeal
{
	public string mercenaryName = "";

	public bool bought;

	[SerializeField]
	private int price;

	[SerializeField]
	private TextMeshPro tm_price;

	[SerializeField]
	private TextMeshPro tm_name;

	[SerializeField]
	private TextMeshPro tm_description;

	[SerializeField]
	private GameObject priceParent;

	[SerializeField]
	private Transform mercenarySpot;

	private Transform mercenaryModelTransform;

	public override void Setup()
	{
		if (CatacombsManager.I.offeredMercenaries.Count >= 6)
		{
			CatacombsManager.I.offeredMercenaries.Clear();
		}
		int num = Random.Range(0, R.ls.mercenariesConfigs.Length);
		while (CatacombsManager.I.offeredMercenaries.Contains(num))
		{
			num = Random.Range(0, R.ls.mercenariesConfigs.Length);
		}
		CatacombsManager.I.offeredMercenaries.Add(num);
		mercenaryName = R.ls.mercenariesConfigs[num].opponentName;
		GameObject gameObject = Object.Instantiate(R.ls.mercenariesConfigs[num].prefab);
		mercenaryModelTransform = gameObject.GetComponent<OpponentBehavior>().GetModel();
		mercenaryModelTransform.GetComponent<Animator>().speed = 1f;
		mercenaryModelTransform.transform.parent = mercenarySpot;
		mercenaryModelTransform.transform.localPosition = Vector3.zero;
		mercenaryModelTransform.transform.localEulerAngles = Vector3.zero;
		mercenaryModelTransform.transform.localScale = Vector3.one;
		Object.Destroy(gameObject);
		string text = "";
		string text2 = "";
		for (int i = 0; i < R.gs.specialBestiaryParameters.Length; i++)
		{
			if (R.gs.specialBestiaryParameters[i].dataName == mercenaryName)
			{
				text = R.TranslationFromKey(R.gs.specialBestiaryParameters[i].opponentName);
				text2 = R.TranslationFromKey(R.gs.specialBestiaryParameters[i].opponentName + "_Description");
			}
		}
		tm_description.text = text2;
		tm_name.text = text;
		mercenaryModelTransform.gameObject.SetActive(value: false);
		priceParent.SetActive(value: false);
	}

	public override void Deploy()
	{
		mercenaryModelTransform.gameObject.SetActive(value: true);
		mercenaryModelTransform.GetComponent<Animator>().SetTrigger("setChained");
		FXManager.PlayFX("PriestSummon", mercenaryModelTransform.position);
		SoundManager.PlaySoundAtPosition("Priest_Summon", mercenaryModelTransform.position);
		tm_price.text = price + "g";
		priceParent.SetActive(value: false);
	}

	public override void MakeDeal()
	{
		if (!bought && mercenaryModelTransform.gameObject.activeInHierarchy && !((float)price > Data.saveFile.currentGameSave.gold))
		{
			SoundManager.PlaySoundAtPosition("Priest_Summon", mercenaryModelTransform.position);
			SoundManager.PlaySoundAtPosition("Sell_Gold", mercenaryModelTransform.position);
			SoundManager.PlaySound("Sell_Gold");
			SoundManager.PlaySound("BuyMercenary");
			FXManager.PlayFX("PriestSummon", mercenaryModelTransform.position);
			Player.SpendMoney(price);
			bought = true;
			mercenaryModelTransform.gameObject.SetActive(value: false);
			Data.saveFile.currentGameSave.mercenaries.Add(mercenaryName);
			Analytics.CheckUnlockedMercenaries(mercenaryName);
			Player.CalculateTotalAmounts();
			Data.Save();
		}
	}

	public override void Reroll()
	{
		if (!bought && mercenaryModelTransform.gameObject.activeInHierarchy)
		{
			Object.Destroy(mercenaryModelTransform.gameObject);
			Setup();
			Deploy();
		}
	}

	public void Hover()
	{
		if (mercenaryModelTransform.gameObject.activeInHierarchy && !bought)
		{
			priceParent.SetActive(value: true);
		}
	}

	public void StopHovering()
	{
		priceParent.SetActive(value: false);
	}
}
