using System.Collections;
using DG.Tweening;
using UnityEngine;

public class OpponentBehavior_Boss : OpponentBehavior
{
	[SerializeField]
	private BossSpawner impSpawner;

	public OpponentAnimation_Boss bossAnimation;

	public int animationPhase;

	public float phase2Time;

	public float phase3Time;

	[SerializeField]
	private float killPlayerDistance;

	private bool killingPlayer;

	public int coweringStage;

	private float pendulumT;

	public GameObject smallPortal;

	private float count;

	public override void Setup()
	{
		base.Setup();
		if (impSpawner != null)
		{
			impSpawner.Setup();
		}
		bossAnimation = animation as OpponentAnimation_Boss;
		if (R.InTutorial())
		{
			untargetable = true;
		}
		else
		{
			blocksBullets = true;
		}
		if (animation.anim != null)
		{
			animation.anim.SetFloat("IdleBlend", 1f);
		}
		animationPhase = 0;
		killingPlayer = false;
		if ((bool)smallPortal)
		{
			smallPortal.gameObject.SetActive(value: false);
		}
	}

	private IEnumerator SmallPortalCoroutine()
	{
		yield return new WaitForSeconds(2f);
		smallPortal.gameObject.SetActive(value: true);
		smallPortal.transform.localScale = Vector3.one;
		smallPortal.transform.DOScale(new Vector3(1.2f, 2f, 1f), 20f);
	}

	public override void BehaviorUpdate()
	{
		if (MainManager.I.bossT > 0f)
		{
			if (animationPhase <= 0)
			{
				if (MainManager.I.bossT <= phase2Time)
				{
					animationPhase = 1;
					bossAnimation.StartPhase2();
					if ((bool)smallPortal)
					{
						StartCoroutine(SmallPortalCoroutine());
					}
				}
			}
			else if (animationPhase <= 1 && MainManager.I.bossT <= phase3Time)
			{
				animationPhase = 2;
				bossAnimation.StartPhase3();
			}
			if (MainManager.I.IsFinalBossSecondPhase())
			{
				pendulumT -= Time.deltaTime;
				count += Time.deltaTime;
				if (pendulumT <= 0f)
				{
					pendulumT += 1.25f;
					float x = PlayerMovement.I.transform.position.x;
					CameraMovement.I.ShakeCamera(0.01f, 21f - count);
					if (x < -1f)
					{
						animation.anim.SetTrigger("pendulum1");
					}
					else if (x < 0f)
					{
						animation.anim.SetTrigger("pendulum2");
					}
					else if (x < 1f)
					{
						animation.anim.SetTrigger("pendulum3");
					}
					else
					{
						animation.anim.SetTrigger("pendulum4");
					}
				}
			}
		}
		base.BehaviorUpdate();
		if (!killingPlayer && base.transform.position.z < killPlayerDistance)
		{
			killingPlayer = true;
			bossAnimation.KillPlayer();
		}
		_ = MainManager.I.currentBoss != null;
	}

	public override void HandleBulletCollision(BulletBehavior bullet, float damage, float delay)
	{
		if (coweringStage > 0)
		{
			switch (coweringStage)
			{
			case 1:
				if (bullet.transform.position.x > -1f)
				{
					return;
				}
				break;
			case 2:
				if (bullet.transform.position.x < 1f)
				{
					return;
				}
				break;
			case 3:
				if (bullet.transform.position.x < -1f || bullet.transform.position.x > 1f)
				{
					return;
				}
				break;
			}
		}
		base.HandleBulletCollision(bullet, damage, delay);
	}

	public override bool CheckDeath()
	{
		if (dead)
		{
			return false;
		}
		if (health.displayedHP <= 0f && MainManager.I.IsFinalBossFirstPhase())
		{
			MainManager.I.IncreaseBossKillCount();
			health.SetMaxHP();
			return false;
		}
		if (health.displayedHP <= 0f && MainManager.I.bossT > 0f)
		{
			MainManager.I.IncreaseBossKillCount();
			SoundManager.PlaySound("BossLoot");
			health.SetMaxHP();
			return false;
		}
		if (R.gs.instantKillBoss && health.displayedHP < health.maxHp)
		{
			health.HideHealthTM();
			Die();
			return true;
		}
		return base.CheckDeath();
	}

	public override void Die()
	{
		if (dead)
		{
			return;
		}
		dead = true;
		if ((bool)smallPortal)
		{
			smallPortal.gameObject.SetActive(value: false);
		}
		if (persistentEffects.Count > 0)
		{
			for (int i = 0; i < persistentEffects.Count; i++)
			{
				persistentEffects[i].Repool();
			}
		}
		persistentEffects.Clear();
		if (pool.config.deathSound != "")
		{
			SoundManager.PlaySound(pool.config.deathSound);
		}
		if (!(Data.saveFile.currentGameSave.hp <= 0f))
		{
			Player.GainGold(pool.config.moneyGiven);
			if (pool.config.moneyGiven > 20f)
			{
				FXManager.PlayTextMessage("textMessage_gold", base.transform.position, null, "+" + pool.config.moneyGiven + " gold", R.graphic.moneyColor, 4f);
			}
			MainManager.I.OnBossKilled();
			Analytics.GetKillData(base.transform.position.z, pool);
			Player.OnBossKilled();
			if (impSpawner != null)
			{
				impSpawner.KillAllOpponents();
			}
			bossAnimation.Die();
		}
	}

	public void StartFight()
	{
		health.ForceHealthDisplay();
		blocksBullets = false;
		untargetable = false;
		if (animation.anim != null)
		{
			shaker.shookTransform = animation.anim.transform;
		}
		Analytics.BossFightIsStarted(pool.config.type == OpponentType.boss);
	}

	public void Stun(float duration)
	{
		MainManager.I.currentBossImpSpawner.KillAllOpponents();
		MainManager.I.currentBossImpSpawner.StopSpawning();
		MainManager.I.currentBossImpSpawner.stunDelay = duration;
	}
}
