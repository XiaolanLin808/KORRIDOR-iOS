using UnityEngine;

public class CatacombsUniqueObject : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private CatacombsUniqueObjectName objectName;

	[SerializeField]
	private string soundName;

	[SerializeField]
	private string FXName;

	[SerializeField]
	private string message;

	[SerializeField]
	private bool plus;

	private void Update()
	{
		if (R.gs.openCatacombs)
		{
			parent.SetActive(value: false);
		}
		else
		{
			parent.SetActive(!Data.saveFile.obtainedUniqueObjects.Contains(objectName) && !Data.saveFile.usedUniqueObjects.Contains(objectName));
		}
	}

	public void Click()
	{
		if (!parent.activeInHierarchy)
		{
			return;
		}
		if (FXName != "")
		{
			FXManager.PlayFX(FXName, parent.transform.position);
		}
		if (soundName != "")
		{
			SoundManager.PlaySound(soundName);
		}
		if (message != "")
		{
			if (plus)
			{
				MessageUI.I.DisplayCatacombsMessage("+" + R.TranslationFromKey(message));
			}
			else
			{
				MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey(message));
			}
		}
		SoundManager.PlaySound("Discovery");
		switch (objectName)
		{
		case CatacombsUniqueObjectName.rerollBowl_rome:
		case CatacombsUniqueObjectName.rerollBowl_malta:
		case CatacombsUniqueObjectName.rerollBowl_clermont:
			Data.saveFile.usedUniqueObjects.Add(objectName);
			Data.saveFile.currentGameSave.rerolls++;
			Data.Save();
			break;
		case CatacombsUniqueObjectName.bed:
			Data.saveFile.usedUniqueObjects.Add(objectName);
			Data.Save();
			break;
		default:
			Data.saveFile.obtainedUniqueObjects.Add(objectName);
			Data.Save();
			break;
		}
	}
}
