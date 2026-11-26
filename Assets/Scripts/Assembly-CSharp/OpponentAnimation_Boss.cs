using System.Collections;
using DG.Tweening;
using UnityEngine;

public class OpponentAnimation_Boss : OpponentAnimation
{
	public Transform chairParent;

	public float loweringSpeed;

	[SerializeField]
	private AnimationCurve loweringCurve;

	[SerializeField]
	private float deathPos;

	public float deathSpeed;

	[SerializeField]
	private float deathShakeStrength;

	[SerializeField]
	private GameObject portal;

	[SerializeField]
	private GameObject secondaryBoss;

	[SerializeField]
	private Animator secondaryBossAnim;

	private Vector3 secondaryBossBasePosition;

	[SerializeField]
	private float secondaryBossEnterSpeed;

	[SerializeField]
	private GameObject primaryBossParent;

	[SerializeField]
	private float switchShakeStrength;

	[SerializeField]
	private float switchShakeDuration;

	[SerializeField]
	private bool switchesToSecondaryDuringCharge;

	[SerializeField]
	private Color secondaryBossColor;

	public bool secondPhaseCharge;

	private void Awake()
	{
		if ((bool)secondaryBoss)
		{
			secondaryBossBasePosition = secondaryBoss.transform.localPosition;
		}
	}

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		StartSummon();
		chairParent.transform.localPosition = new Vector3(0f, 0f, 20f);
		chairParent.transform.DOLocalMoveZ(0f, 1f);
		portal.SetActive(value: true);
		portal.transform.localScale = Vector3.zero;
		portal.transform.DOScale(Vector3.one, 0.3f);
		if ((bool)secondaryBoss && switchesToSecondaryDuringCharge)
		{
			secondaryBossAnim.SetTrigger("startIdle");
		}
		if (Data.saveFile.currentGameSave.currentLevel == 3)
		{
			anim.SetTrigger("pietaIdle");
		}
		else
		{
			anim.SetTrigger("startSummon");
		}
	}

	public void StartFightAnimation()
	{
		portal.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
		if (R.InTutorial())
		{
			anim.SetTrigger("enter");
		}
	}

	public void StrikeSpitFire(int slot)
	{
		secondaryBossAnim.SetFloat("SpitFireBlend", 1f / 3f * (float)slot);
		secondaryBossAnim.SetTrigger("strikeSpit");
	}

	public void SmallSummon(int id)
	{
		anim.SetFloat("SmallSummonBlend", (float)id * 0.2f);
		anim.SetTrigger("smallSummon");
	}

	public void StartSummon()
	{
		if ((bool)anim)
		{
			anim.SetTrigger("startSummon");
		}
	}

	public void SummonLeft()
	{
		if ((bool)anim)
		{
			anim.SetTrigger("summonLeft");
		}
	}

	public void SummonRight()
	{
		if ((bool)anim)
		{
			anim.SetTrigger("summonRight");
		}
	}

	public void SummonCenter()
	{
		if ((bool)anim)
		{
			anim.SetTrigger("summonCenter");
		}
	}

	public void EndSummon()
	{
		if ((bool)anim)
		{
			anim.ResetTrigger("summonLeft");
			anim.ResetTrigger("summonCenter");
			anim.ResetTrigger("summonRight");
			anim.ResetTrigger("startSummon");
			anim.SetTrigger("endSummon");
		}
	}

	public void StartPhase2()
	{
		if ((bool)secondaryBoss && switchesToSecondaryDuringCharge)
		{
			TakeSecondaryBoss();
		}
		else if (secondPhaseCharge)
		{
			StartCharge();
		}
		else if ((bool)secondaryBoss)
		{
			StartCoroutine(JoanFallThenDisappear());
		}
	}

	private IEnumerator JoanFallThenDisappear()
	{
		secondaryBossAnim.SetTrigger("fall");
		yield return new WaitForSeconds(0.8f);
		secondaryBoss.gameObject.SetActive(value: false);
	}

	public void StartPhase3()
	{
		if (secondPhaseCharge)
		{
			EndCharge();
		}
		else
		{
			StartCharge();
		}
	}

	public void TakeSecondaryBoss()
	{
		secondaryBossAnim.SetTrigger("fall");
		anim.SetTrigger("catch");
		EndSummon();
	}

	public void Puke()
	{
		anim.SetTrigger("puke");
		secondaryBossAnim.SetTrigger("puke");
	}

	public void SpitFire(int slot)
	{
		StartCoroutine(SpitFireCoroutine(slot));
	}

	private IEnumerator SpitFireCoroutine(int slot)
	{
		yield return new WaitForSeconds(0.2f);
		anim.SetTrigger("spitFire_Amaury");
		anim.SetFloat("SpitFireBlend", 0.2f * (float)slot);
		secondaryBossAnim.SetTrigger("spitFire_Simon");
		secondaryBossAnim.SetFloat("SpitFireBlend", 0.2f * (float)slot);
	}

	public void StartCharge()
	{
		if (!anim)
		{
			return;
		}
		if ((bool)secondaryBoss)
		{
			if (switchesToSecondaryDuringCharge)
			{
				StartCoroutine(SecondBossShortCharge());
				behavior.health.hpTM.DOColor(secondaryBossColor, 0.3f);
				CameraMovement.I.ShakeCamera(switchShakeStrength, switchShakeDuration);
			}
			else
			{
				StartCoroutine(MainBossShortCharge());
			}
		}
		else
		{
			anim.SetTrigger("charge");
		}
	}

	public void EndCharge()
	{
		if ((bool)anim)
		{
			if (switchesToSecondaryDuringCharge)
			{
				secondaryBossAnim.SetTrigger("endCharge");
			}
			else
			{
				anim.SetTrigger("endCharge");
			}
		}
	}

	private IEnumerator MainBossShortCharge()
	{
		anim.SetTrigger("drop");
		yield return new WaitForSeconds(3f);
		anim.SetTrigger("endCharge");
	}

	private IEnumerator SecondBossShortCharge()
	{
		anim.SetTrigger("flee");
		secondaryBossAnim.SetFloat("ChargeBlend", 1f);
		secondaryBossAnim.SetTrigger("charge");
		yield return new WaitForSeconds(4f);
		secondaryBossAnim.SetTrigger("endCharge");
	}

	public void ExpulseThrone()
	{
		if (R.InTutorial())
		{
			chairParent.DOLocalMoveY(deathPos, deathSpeed).OnComplete(() =>
			{
			});
		}
		else
		{
			chairParent.DOLocalMoveZ(deathPos, deathSpeed).OnComplete(() =>
			{
			});
		}
		behavior.shaker.Shake(deathSpeed, deathShakeStrength);
	}

	public void Finisher()
	{
		if ((bool)anim)
		{
			if (switchesToSecondaryDuringCharge)
			{
				secondaryBossAnim.SetTrigger("finisher");
			}
			else
			{
				anim.SetTrigger("finisher");
			}
		}
	}

	public void KillPlayer()
	{
		anim.SetTrigger("endFinisher_fail");
	}

	public void Die()
	{
		if (R.InTutorial())
		{
			FXManager.PlayFX("TutorialBossDeath", base.transform.position);
		}
		if (switchesToSecondaryDuringCharge)
		{
			secondaryBossAnim.SetTrigger("success");
		}
		else
		{
			anim.SetTrigger("success");
		}
	}

	public void StrikeLeft()
	{
		if ((bool)anim)
		{
			if (switchesToSecondaryDuringCharge)
			{
				secondaryBossAnim.SetTrigger("strikeLeft");
			}
			else
			{
				anim.SetTrigger("strikeLeft");
			}
		}
	}

	public void StrikeCenter()
	{
		if ((bool)anim)
		{
			if (switchesToSecondaryDuringCharge)
			{
				secondaryBossAnim.SetTrigger("strikeCenter");
			}
			else
			{
				anim.SetTrigger("strikeCenter");
			}
		}
	}

	public void StrikeRight()
	{
		if ((bool)anim)
		{
			if (switchesToSecondaryDuringCharge)
			{
				secondaryBossAnim.SetTrigger("strikeRight");
			}
			else
			{
				anim.SetTrigger("strikeRight");
			}
		}
	}

	public void CowerRight()
	{
		anim.SetTrigger("cowerRight");
	}

	public void CowerLeft()
	{
		anim.SetTrigger("cowerLeft");
	}

	public void CowerCenter()
	{
		anim.SetTrigger("cowerCenter");
	}
}
