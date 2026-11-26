using UnityEngine;
using UnityEngine.Events;

public class CatacombsDoor : MonoBehaviour
{
	[SerializeField]
	private CatacombsInteractionManager destination;

	[Header("Reference bool")]
	[SerializeField]
	private bool locked;

	[HideInInspector]
	private bool firstStep;

	[Header("Referenced Object")]
	[SerializeField]
	private CatacombsUniqueObjectName requiredObject;

	[Header("Unity Events")]
	[SerializeField]
	private UnityEvent OnFirstStepActive;

	[SerializeField]
	private UnityEvent OnFirstStepDeactive;

	[SerializeField]
	private UnityEvent OnNextRoom;

	[SerializeField]
	private string lockedMessage;

	[SerializeField]
	private string unlockedMessage;

	[SerializeField]
	private GameObject lockedObject;

	[SerializeField]
	private string soundName;

	[SerializeField]
	private string walkSoundName;

	[SerializeField]
	private string lockedSoundName;

	[SerializeField]
	private string unlockSoundName;

	[SerializeField]
	private string unlockSoundName2;

	[SerializeField]
	private string unlockFXName;

	[SerializeField]
	private Shaker lockedShaker;

	[SerializeField]
	private bool reverseLock;

	[SerializeField]
	private Animator anim_open;

	private bool isOpening;

	private UniversalTransformer transformer;

	private void Awake()
	{
		transformer = GetComponent<UniversalTransformer>();
	}

	public void Setup()
	{
		firstStep = false;
		OnFirstStepDeactive.Invoke();
		SetLockedObjectState();
	}

	private void SetLockedObjectState()
	{
		if ((bool)lockedObject)
		{
			if (reverseLock)
			{
				lockedObject.SetActive(!Locked());
			}
			else
			{
				lockedObject.SetActive(Locked());
			}
		}
		if ((bool)anim_open)
		{
			anim_open.SetBool("open", !Locked() && firstStep);
		}
		if (!Locked() && transformer != null)
		{
			transformer.SetToUnlockedOffset();
		}
	}

	private bool Locked()
	{
		if (R.gs.openCatacombs)
		{
			return false;
		}
		if (!locked)
		{
			return false;
		}
		return !Data.saveFile.usedUniqueObjects.Contains(requiredObject);
	}

	public void Click()
	{
		if (CatacombsManager.I.switching)
		{
			return;
		}
		if (Locked())
		{
			if (Data.saveFile.obtainedUniqueObjects.Contains(requiredObject) && requiredObject != CatacombsUniqueObjectName.none)
			{
				if (unlockedMessage != "")
				{
					MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey(unlockedMessage));
				}
				Data.saveFile.obtainedUniqueObjects.Remove(requiredObject);
				Data.saveFile.usedUniqueObjects.Add(requiredObject);
				SetLockedObjectState();
				Data.Save();
				if (unlockFXName != "")
				{
					FXManager.PlayFX(unlockFXName, base.transform.position);
				}
				if (unlockSoundName != "")
				{
					SoundManager.PlaySound(unlockSoundName);
				}
				if (unlockSoundName2 != "")
				{
					SoundManager.PlaySound(unlockSoundName2);
				}
				Analytics.CheckOpenedDoor(destination.name);
			}
			else
			{
				if (walkSoundName != "")
				{
					SoundManager.PlaySound(lockedSoundName);
				}
				if (lockedShaker != null)
				{
					lockedShaker.Shake(0.25f, 0.025f);
				}
				if (lockedMessage != "")
				{
					MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey(lockedMessage));
				}
			}
		}
		else if (firstStep)
		{
			if (walkSoundName != "")
			{
				SoundManager.PlaySound(walkSoundName);
			}
			if ((bool)NaplesShelf.I && R.HistoricalSequenceComplete() && NaplesShelf.I.placedScrolls.Count > 4)
			{
				SoundManager.PlaySound("Sleep");
				CatacombsManager.I.BackToMenu();
			}
			else if (Data.saveFile.currentGameSave.currentStage >= 5 && destination is CatacombsInteractionManager_LevelDoor)
			{
				CatacombsManager.I.GoToSorbonne();
			}
			else
			{
				OnNextRoom.Invoke();
				CatacombsManager.I.SwitchInteraction(destination);
			}
		}
		else
		{
			if (soundName != "")
			{
				SoundManager.PlaySound(soundName);
			}
			firstStep = true;
			OnFirstStepActive.Invoke();
			SetLockedObjectState();
		}
	}
}
