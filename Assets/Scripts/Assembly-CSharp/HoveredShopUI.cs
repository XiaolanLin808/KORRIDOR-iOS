using UnityEngine;

public class HoveredShopUI : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private string prefixSentence;

	[SerializeField]
	private string unitSentence;

	public void DisplayMessage()
	{
		if (!CatacombsManager.I.currentInteractionManager.deployed)
		{
			int requirementCount = ((CatacombsInteractionManager_Shop)CatacombsManager.I.currentInteractionManager).requirementCount;
			string text = "";
			text = ((Data.saveFile.language != Language.russian) ? (R.TranslationFromKey(prefixSentence) + " " + (5 - requirementCount) + " " + R.TranslationFromKey(unitSentence)) : ((!(unitSentence == "Seals...")) ? ("Принесите " + (5 - requirementCount) + " Самоцветы…") : ("Принесите " + (5 - requirementCount) + " Печати…")));
			MessageUI.I.DisplayPersistentCatacombMessage(text);
			if (unitSentence == "Seals...")
			{
				HealthUI.I.BlinkMark();
			}
			else
			{
				ItemsUI.I.Blink();
			}
		}
	}

	public void UndisplayMessage()
	{
		if (!CatacombsManager.I.currentInteractionManager.deployed)
		{
			MessageUI.I.UndisplayPersistentCatacombMessage();
		}
	}
}
