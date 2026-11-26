using System.Collections;
using DG.Tweening;
using UnityEngine;

public class ForgivenessManager : MonoBehaviour
{
	public static ForgivenessManager I;

	private bool startedChoice;

	[SerializeField]
	private Light spotLight;

	[SerializeField]
	private GameObject buttons;

	[SerializeField]
	private Transform scrollTransform;

	[SerializeField]
	private MeshRenderer mr;

	[SerializeField]
	private GameObject scrollParent;

	[SerializeField]
	private GameObject[] babies;

	[SerializeField]
	private GameObject thankyou;

	public bool walking;

	private void Awake()
	{
		I = this;
	}

	private void Start()
	{
		spotLight.gameObject.SetActive(value: false);
		buttons.SetActive(value: false);
		scrollParent.SetActive(value: false);
		for (int i = 0; i < babies.Length; i++)
		{
			babies[i].SetActive(value: false);
		}
		thankyou.SetActive(value: false);
	}

	public void StartChoice()
	{
		StartCoroutine(StartChoiceCoroutine());
		SoundManager.PlaySound("Discovery");
	}

	private IEnumerator StartChoiceCoroutine()
	{
		walking = true;
		PlayerMovement.I.moveDelta = 0f;
		PlayerAnimation.I.walkBlend = 0.5f;
		PlayerMovement.I.transform.DOMove(new Vector3(0f, 0f, 20.35f), 6.5f).OnComplete(() =>
		{
			walking = false;
		});
		yield return new WaitForSeconds(5f);
		SoundManager.PlaySound("RevealBaby");
		babies[Data.saveFile.currentGameSave.currentLevel].SetActive(value: true);
		startedChoice = true;
		spotLight.gameObject.SetActive(value: true);
		buttons.SetActive(value: true);
	}

	public void ClickForgive()
	{
		buttons.SetActive(value: false);
		thankyou.SetActive(value: true);
		if (!Data.saveFile.currentGameSave.bossScrolls.Contains(Data.saveFile.currentGameSave.currentLevel))
		{
			SoundManager.PlaySound("PutDown_Paper");
			scrollParent.SetActive(value: true);
			scrollTransform.transform.DOLocalMoveZ(-4f, 1.3f);
			scrollTransform.transform.DOLocalRotate(new Vector3(-350f, 0f, 0f), 1.3f);
			scrollTransform.transform.localScale = Vector3.zero;
			scrollTransform.transform.DOScale(Vector3.one, 0.4f);
		}
		else
		{
			MainManager.I.GoToCatacombs();
		}
	}

	public void ClickSlay()
	{
		buttons.SetActive(value: false);
		StartCoroutine(SlayCoroutine());
	}

	private IEnumerator SlayCoroutine()
	{
		if (Player.SilverBulletDamage() > 0f)
		{
			PlayerWeapon.I.silverBulletCount = 3;
			if (Player.HasMegaSilverBullet())
			{
				PlayerWeapon.I.megaSilverBulletCount = 3;
			}
		}
		if (Player.HolyBulletDamage() > 0f)
		{
			Player.holyBullets = 1;
		}
		PlayerWeapon.I.Fire();
		PlayerSounds.I.ShotSound(overridePlay: true);
		yield return new WaitForSeconds(0.05f);
		babies[Data.saveFile.currentGameSave.currentLevel].SetActive(value: false);
		BloodsplatManager.RequestSplat(babies[Data.saveFile.currentGameSave.currentLevel].transform.position, R.CurrentLevelConfig().segmentSpawnParameters[0].segments[0].bossImpParameters.opponent);
		SoundManager.PlaySoundAtPosition("FleshExplosion", babies[Data.saveFile.currentGameSave.currentLevel].transform.position);
		SoundManager.PlaySoundAtPosition("KillBaby", babies[Data.saveFile.currentGameSave.currentLevel].transform.position);
		yield return new WaitForSeconds(0.25f);
		Player.GainGold(100f);
		FXManager.PlayFX("Sell_Gold", babies[Data.saveFile.currentGameSave.currentLevel].transform.position);
		FXManager.PlayTextMessage("textMessage_gold", babies[Data.saveFile.currentGameSave.currentLevel].transform.position + new Vector3(0f, 0.3f, 0f), null, "+100g", R.graphic.moneyColor, 6f);
		SoundManager.PlaySound("Sell_Gold");
		yield return new WaitForSeconds(1.3f);
		spotLight.DOIntensity(0f, 1f);
		MainManager.I.GoToCatacombs();
	}

	public void ClickScroll()
	{
		if (startedChoice)
		{
			scrollParent.SetActive(value: false);
			StartCoroutine(CollectScrollCoroutine());
		}
	}

	private IEnumerator CollectScrollCoroutine()
	{
		startedChoice = false;
		Data.saveFile.currentGameSave.bossScrolls.Add(Data.saveFile.currentGameSave.currentLevel);
		SoundManager.PlaySound("Collect_Paper");
		yield return new WaitForSeconds(0.66f);
		MainManager.I.GoToCatacombs();
	}
}
