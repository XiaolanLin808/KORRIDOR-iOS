using UnityEngine;

public class CatacombsPathUnlocker : MonoBehaviour
{
	private Animator anim;

	[SerializeField]
	private CatacombsUniqueObjectName associatedObject;

	[SerializeField]
	private string[] soundNames;

	private bool open;

	private void Start()
	{
		anim = GetComponent<Animator>();
		if (Data.saveFile.usedUniqueObjects.Contains(associatedObject) || R.gs.openCatacombs)
		{
			Open(instant: true);
		}
		else
		{
			Close();
		}
	}

	private void Update()
	{
		if (Data.saveFile.usedUniqueObjects.Contains(associatedObject) || R.gs.openCatacombs)
		{
			if (!open)
			{
				Open(instant: false);
			}
		}
		else if (open)
		{
			Close();
		}
		anim.SetBool("open", open);
	}

	public void Click()
	{
		if (open || Data.saveFile.usedUniqueObjects.Contains(associatedObject))
		{
			return;
		}
		switch (associatedObject)
		{
		case CatacombsUniqueObjectName.key_romeLyon:
		{
			Data.saveFile.usedUniqueObjects.Add(associatedObject);
			MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("Path unlocked!"));
			Analytics.CheckOpenedPassage("lyon");
			for (int j = 0; j < soundNames.Length; j++)
			{
				SoundManager.PlaySound(soundNames[j]);
			}
			Data.Save();
			break;
		}
		case CatacombsUniqueObjectName.key_carcassonneLisbon:
		{
			Data.saveFile.usedUniqueObjects.Add(associatedObject);
			MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("Path unlocked!"));
			Analytics.CheckOpenedPassage("lisbon");
			for (int i = 0; i < soundNames.Length; i++)
			{
				SoundManager.PlaySound(soundNames[i]);
			}
			Data.Save();
			break;
		}
		case CatacombsUniqueObjectName.key_clermontParis:
			break;
		}
	}

	private void Open(bool instant)
	{
		if (instant)
		{
			anim.speed = 100f;
		}
		else
		{
			anim.speed = 1f;
		}
		open = true;
	}

	private void Close()
	{
		anim.speed = 1f;
		open = false;
	}
}
