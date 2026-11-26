using System.Collections;
using UnityEngine;

public class Altar : MonoBehaviour
{
	[SerializeField]
	private ObjectRaiser raiser;

	[SerializeField]
	private MeshRenderer mr;

	public RewardDisplay rewardDisplay;

	[SerializeField]
	private GameObject fireObject;

	public GameObject tutorialGraphics;

	private bool prayed;

	private bool empty;

	private void Start()
	{
		prayed = false;
		rewardDisplay.gameObject.SetActive(value: false);
	}

	private void Update()
	{
		if (R.InTutorial() && !tutorialGraphics.activeInHierarchy && MainManager.I.currentBoss != null && MainManager.I.bossT < 2f)
		{
			tutorialGraphics.SetActive(value: true);
		}
	}

	public void SetupPrayer(Sprite sprite_item, Color color_item)
	{
		raiser.altar = this;
		mr.material = R.CurrentLevelConfig().altarBorderMaterial;
		rewardDisplay.gameObject.SetActive(value: true);
		empty = false;
		fireObject.SetActive(value: false);
		tutorialGraphics.SetActive(value: false);
		if (MainManager.I.WillUnlockItem())
		{
			rewardDisplay.Display(sprite_item, 2, color_item);
			return;
		}
		if (MainManager.I.WillUnlockBanPage())
		{
			rewardDisplay.Display(null, 3, Color.white);
			return;
		}
		empty = true;
		rewardDisplay.Display(R.graphic.sprite_altarClock, 0, Color.white);
		fireObject.SetActive(value: true);
	}

	private void Pray()
	{
		if (prayed)
		{
			return;
		}
		raiser.LowerBody();
		PlayerWeapon.I.StartAltarCoroutine();
		MainManager.I.altarRaised = false;
		if (!R.InTutorial())
		{
			SoundManager.PlaySound("EpiphanyBell");
			OpponentsManager.I.EpiphanyCharge();
			OpponentsManager.I.RefreshAllOpponentsHPDisplay();
			if (empty)
			{
				rewardDisplay.TakeAnimation();
			}
			Player.StartEpiphany();
			MainManager.I.StartEpiphany();
		}
	}

	public void Unlock()
	{
		if (!R.InTutorial())
		{
			PlayerDisplay.I.hasAureola = true;
		}
		else
		{
			MusicManager.I.StopMusic();
		}
		rewardDisplay.TakeAnimation();
		fireObject.SetActive(value: false);
		if (R.InTutorial())
		{
			MainManager.I.tutorialAcceleration = 0.6f;
			raiser.LowerBody();
			StartCoroutine(TutorialEndCoroutine());
		}
		if (!empty && (MainManager.I.currentSegment >= 15 || R.InTutorial()))
		{
			OpponentsManager.I.ResetEpiphanyCharge();
			if (MainManager.I.WillUnlockItem())
			{
				MainManager.I.TryUnlockItem();
				Data.saveFile.UnlockItems();
				SoundManager.PlaySound("UnlockItem");
			}
			else if (MainManager.I.WillUnlockBanPage())
			{
				MainManager.I.TryUnlockBanPage();
			}
		}
	}

	private IEnumerator TutorialEndCoroutine()
	{
		yield return new WaitForSeconds(1f);
		MainManager.I.BackToMenu();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			Pray();
		}
	}
}
