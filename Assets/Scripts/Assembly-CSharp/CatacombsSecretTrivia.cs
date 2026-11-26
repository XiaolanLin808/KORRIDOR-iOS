using UnityEngine;

public class CatacombsSecretTrivia : MonoBehaviour
{
	[SerializeField]
	private string triviaID;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private string soundName;

	private void Update()
	{
		parent.SetActive(!Data.saveFile.unlockedTrivia.Contains(triviaID));
	}

	public void Click()
	{
		if (!Data.saveFile.unlockedTrivia.Contains(triviaID))
		{
			Data.saveFile.unlockedTrivia.Add(triviaID);
			if (soundName != "")
			{
				SoundManager.PlaySound(soundName);
			}
			MessageUI.I.BookNotification();
			Data.Save();
		}
	}
}
