using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class TrollExplosion : FX
{
	public float range;

	public float[] damageToPlayerPerStage;

	public TrollExplosionEffect effect;

	public OpponentConfig spawnedOpponent;

	public int strength;

	[SerializeField]
	private bool retrigger;

	[SerializeField]
	private float retriggerDelay;

	[SerializeField]
	private VisualEffect retriggerEffect;

	[SerializeField]
	private string soundPlayed;

	public bool priestExplosion;

	public override void Play()
	{
		base.Play();
		if (soundPlayed != "")
		{
			SoundManager.PlaySoundAtPosition(soundPlayed, base.transform.position);
		}
		if (effect == TrollExplosionEffect.fire)
		{
			FXManager.PlayFX("FireGround_Large", base.transform.position);
		}
		else if (effect == TrollExplosionEffect.trollPlague)
		{
			FXManager.PlayFX("PlagueGround", base.transform.position);
		}
		else if (effect == TrollExplosionEffect.potFire)
		{
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < 2; j++)
				{
					OpponentsManager.I.SpawnOpponent(spawnedOpponent, base.transform.position.x + (float)i - 0.5f, base.transform.position.z + (float)j - 1.5f, MainManager.I.currentSegment);
				}
			}
		}
		else if (effect == TrollExplosionEffect.oil)
		{
			FXManager.PlayFX("OilGround", base.transform.position);
		}
		else if (effect == TrollExplosionEffect.plague)
		{
			SoundManager.PlaySoundAtPosition("PlagueExplosion", base.transform.position);
		}
		ApplyEffectToOpponentsInRange();
		if (retrigger)
		{
			VfxCompat.Play(retriggerEffect);
			StartCoroutine(RetriggerCoroutine());
		}
	}

	private IEnumerator RetriggerCoroutine()
	{
		yield return new WaitForSeconds(retriggerDelay);
		VfxCompat.Play(vfx);
		ApplyEffectToOpponentsInRange(retriggering: true);
		ApplyEffetToPlayer();
		if (soundPlayed != "")
		{
			SoundManager.PlaySoundAtPosition(soundPlayed, base.transform.position);
		}
	}

	private void ApplyEffectToOpponentsInRange(bool retriggering = false)
	{
		for (int num = OpponentsManager.I.validOpponentsForBullets.Count - 1; num >= 0; num--)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[num];
			if (opponentBehavior.pool.config.type != OpponentType.boss)
			{
				float num2 = Vector3.Distance(base.transform.position, opponentBehavior.transform.position);
				float num3 = ((effect == TrollExplosionEffect.plague) ? Player.PlagueRange() : range);
				if (num2 < num3)
				{
					switch (effect)
					{
					case TrollExplosionEffect.kill:
						if (opponentBehavior.health.hp > 0f)
						{
							opponentBehavior.touchedByExplosion = true;
							DamageType type = ((retrigger || priestExplosion) ? DamageType.echo : DamageType.troll);
							opponentBehavior.HandleNonBulletDamage(type, opponentBehavior.health.maxHp);
							if (retriggering)
							{
								Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.echoKills);
							}
						}
						break;
					case TrollExplosionEffect.buff:
						opponentBehavior.touchedByExplosion = true;
						opponentBehavior.HandleNonBulletDamage(DamageType.fire, opponentBehavior.health.hp / 2f);
						opponentBehavior.Buff();
						break;
					case TrollExplosionEffect.fire:
					{
						opponentBehavior.touchedByExplosion = true;
						opponentBehavior.HandleNonBulletDamage(DamageType.fire, opponentBehavior.health.hp / 2f);
						for (int i = 0; i < 50 * Data.saveFile.currentGameSave.currentStage; i++)
						{
							opponentBehavior.health.fireStacks.Add(6);
						}
						if (opponentBehavior.pool.config.type == OpponentType.priest)
						{
							Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.priestsTouchedWithTroll);
						}
						break;
					}
					case TrollExplosionEffect.plague:
						opponentBehavior.health.plagueStacks.Add(strength);
						opponentBehavior.HandleNonBulletDamage(DamageType.plague, Player.PlagueDamage() * (float)strength);
						break;
					case TrollExplosionEffect.trollPlague:
						opponentBehavior.HandleNonBulletDamage(DamageType.plague, opponentBehavior.health.hp / 2f);
						opponentBehavior.health.plagueStacks.Add(strength);
						break;
					case TrollExplosionEffect.oil:
						opponentBehavior.touchedByExplosion = true;
						opponentBehavior.HandleNonBulletDamage(DamageType.bile, opponentBehavior.health.hp / 2f);
						break;
					}
				}
			}
		}
		if ((bool)CameraMovement.I && effect != TrollExplosionEffect.plague)
		{
			CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_troll, R.graphic.shakeDuration_troll);
		}
	}

	public void ApplyEffetToPlayer()
	{
		if (Vector3.Distance(base.transform.position, PlayerMovement.I.transform.position) < range)
		{
			if (Data.saveFile.currentGameSave.currentStage >= damageToPlayerPerStage.Length)
			{
				Player.TakeDamage(damageToPlayerPerStage[damageToPlayerPerStage.Length - 1]);
			}
			else
			{
				Player.TakeDamage(damageToPlayerPerStage[Data.saveFile.currentGameSave.currentStage]);
			}
		}
	}
}
