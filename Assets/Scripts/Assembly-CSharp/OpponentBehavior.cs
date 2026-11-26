using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpponentBehavior : MonoBehaviour
{
	public Shaker shaker;

	public OpponentHealth health;

	public OpponentMovement movement;

	public OpponentAnimation animation;

	[HideInInspector]
	public OpponentPool pool;

	[HideInInspector]
	public float bulletRange_width;

	[HideInInspector]
	public float bulletRange_length;

	public bool preventMovement;

	public bool untargetable;

	public bool blocksDamage;

	public bool blocksBullets;

	public bool touchedByExplosion;

	public bool absorbsBullet;

	private Vector3 typeOffset;

	public int segmentID;

	public int incrementID;

	public int slotID;

	public bool buffed;

	public bool dead;

	public bool focusTarget;

	private bool blockDeathSound;

	private DamageType lastDamageType;

	private int lastDamageDirection;

	public float stunT;

	public bool hasBloodBat;

	public bool inserted;

	[SerializeField]
	private Vector3 damageFeedbackOffset;

	public float holyHammerDamageSuffered;

	public float shadowHammerDamageSuffered;

	public List<BulletDamageData> bulletDamageQueue = new List<BulletDamageData>();

	public List<FX_PersistentEffect> persistentEffects = new List<FX_PersistentEffect>();

	public bool deathSequencePlaying;

	private FX currentEcho;

	public float forceDeathT;

	public virtual void Setup()
	{
		health.Setup(this);
		movement.Setup(this);
		animation.Setup(this);
		preventMovement = false;
		blockDeathSound = false;
		currentEcho = null;
		hasBloodBat = false;
		deathSequencePlaying = false;
		inserted = false;
		dead = false;
		touchedByExplosion = false;
		buffed = false;
		bulletRange_width = 0.5f * (float)CurrentSize() * R.SpawnSlotSize() + 0.1f;
		bulletRange_length = 0.5f * R.SpawnIncrementLength();
		bulletDamageQueue.Clear();
		forceDeathT = 0f;
		focusTarget = false;
		holyHammerDamageSuffered = 0f;
		shadowHammerDamageSuffered = 0f;
		if (persistentEffects.Count > 0)
		{
			for (int i = 0; i < persistentEffects.Count; i++)
			{
				persistentEffects[i].Repool();
			}
		}
		persistentEffects.Clear();
		typeOffset = Vector3.zero;
		switch (pool.config.type)
		{
		case OpponentType.priest:
			typeOffset = new Vector3(0f, 0f, 0.6f);
			break;
		case OpponentType.troll:
			typeOffset = new Vector3(0f, 0f, 0.85f);
			break;
		case OpponentType.imp:
			typeOffset = new Vector3(0f, 0f, 0.05f);
			break;
		case OpponentType.goldenImp:
		case OpponentType.grunt:
		case OpponentType.other:
			typeOffset = new Vector3(0f, 0f, 0.3f);
			break;
		case OpponentType.markImp:
			typeOffset = new Vector3(0f, 0f, 0.15f);
			break;
		case OpponentType.boss:
			typeOffset = new Vector3(0f, 0f, 3f);
			break;
		case OpponentType.bossImp:
			typeOffset = new Vector3(0f, 0f, 0.25f);
			break;
		case OpponentType.flea:
			typeOffset = new Vector3(0f, 0f, 0.03f);
			break;
		}
	}

	public virtual void BehaviorUpdate()
	{
		if (MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss || MainManager.I.gameState == GameState.cinematic)
		{
			if (!preventMovement)
			{
				movement.MoveUpdate();
				movement.BoundUpdate();
			}
			HandleBulletDamageQueue();
			health.EffectUpdate();
			health.HealthDisplayUpdate();
			CheckDeath();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!dead && other.tag == "Player")
		{
			HandlePlayerCollision();
		}
	}

	public void DamageFeedback(float _amount, DamageType type, Vector3 pos)
	{
		Vector2 vector = Random.insideUnitCircle * Random.Range(0f, R.player.maxDamageFeedbackOffset);
		vector.y += Random.Range(0f, 0.4f);
		Color color = R.graphic.damageColorByType[(int)type];
		if (_amount > 0f)
		{
			float num = (_amount - (float)((Data.saveFile.currentGameSave.currentStage + 1) * 6)) / (60f * (float)(Data.saveFile.currentGameSave.currentStage + 1));
			if (num > 2f)
			{
				num = 2f;
			}
			float num2 = 0.15f;
			if (_amount > Player.Damage() * 10f)
			{
				num2 = 0.5f;
			}
			float num3 = num2 * (_amount / Player.Damage() - 1f);
			if (num3 > 4f)
			{
				num3 = 4f;
			}
			float num4 = 3.25f + num3 + num;
			float num5 = 0f;
			if (base.transform.position.z < 7f)
			{
				num5 += (7f - base.transform.position.z) / 2f;
			}
			if (base.transform.position.z < 3f)
			{
				num5 += (3f - base.transform.position.z) / 2f;
			}
			if (num4 > 6.66f)
			{
				num4 = 6.66f;
			}
			if (_amount >= 250f && type == DamageType.plague)
			{
				num4 = 2.8f;
				num3 = 1.5f;
			}
			num4 -= num5;
			if (_amount > Player.Damage())
			{
				vector.y += num3 / 7f + 0.3f;
			}
			if (_amount > Player.Damage() * 2f && _amount > 20f)
			{
				FXManager.PlayTextMessage("textMessage_Damage_Large", (Vector3)vector + pos + damageFeedbackOffset, null, "-" + Mathf.RoundToInt(_amount), color, num4);
			}
			else
			{
				FXManager.PlayTextMessage("textMessage_Damage", (Vector3)vector + pos + damageFeedbackOffset, null, "-" + Mathf.RoundToInt(_amount), color, num4);
			}
		}
	}

	public virtual void HandleBulletCollision(BulletBehavior bullet, float damage, float distance)
	{
		if (!blocksDamage)
		{
			float da = 0f;
			if (!blocksBullets)
			{
				da = health.TakeDamage(damage, _contact: false);
			}
			bulletDamageQueue.Add(new BulletDamageData(bullet, da, distance));
		}
	}

	private void HandleBulletDamageQueue()
	{
		for (int num = bulletDamageQueue.Count - 1; num >= 0; num--)
		{
			bulletDamageQueue[num].ElapseDelay(movement.lastMove.z);
			if (bulletDamageQueue[num].distance <= 0f)
			{
				HandleBulletDamage(bulletDamageQueue[num]);
				bulletDamageQueue.RemoveAt(num);
			}
		}
		health.RefreshHealthAmountDisplay();
	}

	private void HandleBulletDamage(BulletDamageData data)
	{
		if (!blocksBullets && data.damage > 0f)
		{
			TryScar(data.bullet.fromSide ? 2 : 4);
			health.displayedHP -= data.damage;
			health.ExtraDamageEffect();
			if (health.displayedHP < 0f)
			{
				health.displayedHP = 0f;
			}
			if (Player.FireDamage() > 0f)
			{
				health.fireStacks.Add(data.bullet.fromSide ? 3 : 6);
			}
			if (Player.PlagueDamage() > 0f)
			{
				health.plagueStacks.Add(data.bullet.fromSide ? 3 : 6);
			}
			if (Player.EchoDamageMultiplier() > 0f)
			{
				float num = 0.875f;
				if (Player.epiphanyT > 0f || MainManager.I.bossT > 0f)
				{
					num /= 2f;
				}
				health.echoStacks.Add(new Vector2(num, data.damage * Player.EchoDamageMultiplier()));
				if (!currentEcho)
				{
					currentEcho = FXManager.PlayParentedFX("Echo", base.transform.position, base.transform);
				}
			}
			if (Player.LightningBounces() > 0)
			{
				OpponentsManager.I.ChainLightning(this, data.damage, Player.LightningBounces());
				SoundManager.PlaySoundAtPosition("Impact_Lightning", base.transform.position);
			}
			if (Player.FocusDamage() > 0f && focusTarget)
			{
				Vector3 position = new Vector3(data.bullet.transform.position.x, data.bullet.transform.position.y, base.transform.position.z);
				HandleNonBulletDamage(DamageType.focus, Player.FocusDamage(), data.bullet.fromSide);
				FXManager.PlayFX("FocusImpact", position);
				SoundManager.PlaySoundAtPosition("Impact_Focus", base.transform.position);
			}
			if (data.damage > 0f)
			{
				lastDamageType = DamageType.bullet;
				if (data.bullet.shadow)
				{
					lastDamageType = DamageType.shadow;
				}
			}
			if (data.bullet.holy && (bool)CameraMovement.I)
			{
				CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_holyBullet, R.graphic.shakeDuration_holyBullet);
			}
			lastDamageDirection = 1;
		}
		if (health.displayedHP > 0f && !blocksBullets)
		{
			shaker.StopAllShakes();
			shaker.Shake(R.player.impactShakeDuration, R.player.impactShakeStrength);
		}
		else if (data.bullet.holy)
		{
			Analytics.KilledByHolyBullet(pool);
		}
		if (!(data.bullet != null))
		{
			return;
		}
		data.bullet.handledOpponentsCount++;
		Vector3 vector = new Vector3(data.bullet.transform.position.x, data.bullet.transform.position.y, base.transform.position.z) - (data.bullet.fromSide ? Vector3.zero : typeOffset);
		data.bullet.HitFeedback(vector);
		if (!blocksBullets)
		{
			if (data.bullet.shadow)
			{
				DamageFeedback(data.damage, DamageType.shadow, vector);
			}
			else
			{
				DamageFeedback(data.damage, DamageType.bullet, vector);
			}
		}
	}

	public void HandleNonBulletDamage(DamageType type, float damage, bool fromSide = false)
	{
		if (blocksDamage)
		{
			return;
		}
		switch (type)
		{
		case DamageType.scar:
			FXManager.PlayFX("Scar", base.transform.position);
			break;
		case DamageType.fire:
			TryScar(1);
			break;
		case DamageType.plague:
			TryScar(1);
			if (Player.PlagueHeals())
			{
				Player.GainHP(damage);
			}
			break;
		case DamageType.bile:
		case DamageType.focus:
		case DamageType.echo:
		case DamageType.bloodbat:
		case DamageType.shadow:
			TryScar(1);
			TryAddFire(1);
			TryAddPlague(1);
			break;
		case DamageType.revenge:
		case DamageType.lightning:
			TryScar(2);
			TryAddFire(3);
			TryAddPlague(3);
			break;
		case DamageType.laser:
			TryScar(fromSide ? 2 : 4);
			TryAddFire(fromSide ? 3 : 6);
			TryAddPlague(fromSide ? 3 : 6);
			break;
		case DamageType.holyHammer:
		case DamageType.holyBash:
			TryScar(16);
			TryAddFire(6);
			TryAddPlague(6);
			if (Player.LightningBounces() > 0)
			{
				OpponentsManager.I.ChainLightning(this, damage, Player.LightningBounces());
			}
			break;
		}
		if (Player.EchoDamageMultiplier() > 0f && type != DamageType.echo)
		{
			float num = 0.875f;
			if (Player.epiphanyT > 0f || MainManager.I.bossT > 0f)
			{
				num /= 2f;
			}
			health.echoStacks.Add(new Vector2(num, damage * Player.EchoDamageMultiplier()));
			if (!currentEcho)
			{
				currentEcho = FXManager.PlayParentedFX("Echo", base.transform.position, base.transform);
			}
		}
		health.TakeDamage(damage, _contact: false);
		DamageFeedback(damage, type, base.transform.position);
		health.displayedHP -= damage;
		health.ExtraDamageEffect();
		health.RefreshHealthAmountDisplay();
		lastDamageType = type;
		lastDamageDirection = 1;
		if (health.displayedHP > 0f)
		{
			shaker.StopAllShakes();
			shaker.Shake(R.player.impactShakeDuration, R.player.impactShakeStrength);
			return;
		}
		health.displayedHP = 0f;
		if (type == DamageType.revenge)
		{
			Analytics.GetRevengeKillData(pool);
		}
		if (type != DamageType.focus && Player.FocusDamage() > 0f)
		{
			HandleNonBulletDamage(DamageType.focus, Player.FocusDamage(), fromSide);
		}
	}

	public virtual void HandleLaserDamage(PlayerLaser laser)
	{
		if (!blocksDamage)
		{
			FXManager.PlayFX("HolyBulletImpact_Small", new Vector3(laser.transform.position.x, 0.5f, base.transform.position.z - (float)pool.config.size));
			HandleNonBulletDamage(laser.shadow ? DamageType.shadow : DamageType.laser, laser.damage, laser.fromSide);
			if (Player.LightningBounces() > 0)
			{
				OpponentsManager.I.ChainLightning(this, laser.damage, Player.LightningBounces());
			}
			if (laser.holy && (bool)CameraMovement.I)
			{
				CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_holyBullet, R.graphic.shakeDuration_holyBullet);
			}
		}
	}

	public virtual void HandlePlayerCollision()
	{
		if (!untargetable)
		{
			Analytics.LastDamageToPlayer(pool, (int)health.hp, this);
			float x = base.transform.position.x - PlayerMovement.I.transform.position.x;
			float y = base.transform.position.z - PlayerMovement.I.transform.position.z;
			PlayerAnimation.I.StrikeAnim(new Vector2(x, y));
			lastDamageDirection = 1;
			if (PlayerMovement.I.moveDelta > 0f)
			{
				lastDamageDirection = 2;
			}
			else if (PlayerMovement.I.moveDelta < 0f)
			{
				lastDamageDirection = 0;
			}
			else if (PlayerMovement.I.transform.position.x < base.transform.position.x - 0.1f)
			{
				lastDamageDirection = 2;
			}
			else if (PlayerMovement.I.transform.position.x > base.transform.position.x + 0.1f)
			{
				lastDamageDirection = 0;
			}
			if (Player.Armor() >= health.hp)
			{
				PlayerSounds.I.StrikeSound_ArmorAbsorbed();
			}
			else
			{
				PlayerSounds.I.StrikeSound();
			}
			float num = health.hp;
			if (Data.saveFile.currentGameSave.hp + Player.Armor() < num)
			{
				num = Data.saveFile.currentGameSave.hp + Player.Armor() + 1f;
			}
			Player.TakeDamage(num, ignoreArmor: false, this);
			float num2 = health.TakeDamage(num, _contact: true);
			health.displayedHP -= num2;
			if (num2 > 0f)
			{
				lastDamageType = DamageType.melee;
			}
			if (health.displayedHP < 0f)
			{
				health.displayedHP = 0f;
			}
			health.RefreshHealthAmountDisplay();
			if (R.InTutorial() && HealthUI.I.tm_hpTutorial.text == R.TranslationFromKey("health"))
			{
				LevelManager.I.TryRemoveTutorialRestart();
				MusicManager.I.TryStartMusic();
				HealthUI.I.tm_hpTutorial.text = R.TranslationFromKey("regenerating");
			}
		}
	}

	public virtual bool CheckDeath()
	{
		if (health.displayedHP <= 0f)
		{
			health.HideHealthTM();
			Die();
			return true;
		}
		if (health.hp < 0f)
		{
			if (forceDeathT <= 0f)
			{
				forceDeathT = 4f;
			}
			else
			{
				forceDeathT -= Time.deltaTime;
				if (forceDeathT <= 0f)
				{
					forceDeathT = 0f;
					health.HideHealthTM();
					Die();
					return true;
				}
			}
		}
		return false;
	}

	public virtual void Die()
	{
		if (dead)
		{
			return;
		}
		dead = true;
		float num = pool.config.moneyGiven;
		if ((pool.config.type != OpponentType.imp && pool.config.type != OpponentType.bossImp) || Player.ImpsDropGold())
		{
			float num2 = 1f;
			if (pool.config.type == OpponentType.goldenImp)
			{
				num2 = 1.4f;
				num += (float)(Data.saveFile.currentGameSave.goldenImpsBonus + Data.saveFile.currentGameSave.permanentGoldenImpBonus + Player.GoldenImpInitialValue());
				Data.saveFile.currentGameSave.goldenImpsBonus++;
				Analytics.AddGoldFromGoldenImp(num);
				if (Player.GoldenImpsSpread())
				{
					OpponentsManager.I.SpreadImp(pool.config);
				}
				if (num > 24f && !R.InTutorial())
				{
					Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.highValueGoldenImpKilled);
				}
				if (buffed)
				{
					Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.buffedGoldenImps);
				}
			}
			if (num > 0f)
			{
				if (buffed)
				{
					num *= 2f;
				}
				Player.GainGold(num);
				num *= Player.GoldMultiplier();
				if (pool.config.type == OpponentType.goldenImp || num > 3f || (touchedByExplosion && num > 0f) || MainManager.I.showingGold)
				{
					FXManager.PlayTextMessage("textMessage_gold", base.transform.position + new Vector3(0f, 0.3f, 0f), null, "+" + num + "g", R.graphic.moneyColor, 5f * num2);
				}
				else
				{
					FXManager.PlayTextMessage("textMessage_gold", base.transform.position, null, "+" + num, R.graphic.moneyColor, 2.5f);
				}
			}
		}
		if (InBloodlustRange())
		{
			Player.TryStartBloodlust();
		}
		if (Player.epiphanyT <= 0f && (health.plagueStacks.Count > 0 || lastDamageType == DamageType.plague))
		{
			TrollExplosion obj = FXManager.PrepareFX("Explosion_Plague", base.transform.position) as TrollExplosion;
			obj.strength = health.plagueStacks.Count;
			obj.Play();
		}
		switch (pool.config.type)
		{
		case OpponentType.bossImp:
			if (!R.InTutorial() && MainManager.I.currentBoss == null)
			{
				Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.bossImpKilledOutsideBoss);
			}
			break;
		case OpponentType.priest:
			if (Player.PriestsExplode())
			{
				FXManager.PlayFX("Explosion_Priest", base.transform.position);
			}
			break;
		case OpponentType.troll:
			if (Player.TrollsHeal() > 0f && pool.config.opponentName.Contains("Troll"))
			{
				Player.GainHP(Player.TrollsHeal());
			}
			if (Data.saveFile.currentGameSave.currentLevel == 3 && base.transform.position.z > 15f)
			{
				Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.trollsKilledAt15meters);
			}
			break;
		case OpponentType.grunt:
			if (Player.DivineShield())
			{
				PlayerEffects.I.TriggerDivineShield();
			}
			break;
		case OpponentType.markImp:
			if (Player.MarkImpsSpread())
			{
				OpponentsManager.I.SpreadImp(pool.config);
			}
			break;
		case OpponentType.other:
			if (Data.saveFile.currentGameSave.currentLevel == 4)
			{
				if (base.transform.position.z > 18f)
				{
					Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.centaursKilledBeforeProjectile);
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 3 && pool.config.name == "RollingJoan" && Data.saveFile.drawnTrivia.Contains("E6"))
			{
				Player.GainGold(400f);
				FXManager.PlayTextMessage("textMessage_gold", base.transform.position + new Vector3(0f, 0.3f, 0f), null, "+400g", R.graphic.moneyColor, 4f);
			}
			break;
		case OpponentType.flea:
			if (num > 0f && inserted)
			{
				Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(num, LevelStatType.goldFromWheelbarrowFleas);
			}
			break;
		}
		if (pool.config.objectSpawnedOnDeath != null)
		{
			SpawnObjectOnDeath();
		}
		if (!R.InTutorial())
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.mobsKilled);
		}
		if (movement.preachBonus > 0f)
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.preachChargingKilled);
		}
		if (segmentID > 0 && segmentID < OpponentsManager.I.killCountPerSegment.Length)
		{
			OpponentsManager.I.killCountPerSegment[segmentID]++;
		}
		if (pool.config.deathSound != "" && !blockDeathSound && Player.epiphanyT <= 0f)
		{
			SoundManager.PlaySoundAtPosition(pool.config.deathSound, base.transform.position);
		}
		if (MainManager.I.gameState != GameState.cinematic)
		{
			Analytics.GetKillData(base.transform.position.z, pool);
		}
		TryRemoveFromActiveOpponentsList();
		if (base.gameObject.activeInHierarchy && pool.config.deathDuration > 0f && (MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss))
		{
			StartCoroutine(DeathSequence());
		}
		else
		{
			InstantDeath();
		}
	}

	public void PlayDeathFX(Vector3 offset)
	{
		for (int i = 0; i < pool.config.extraDeathFXNames.Length; i++)
		{
			FXManager.PlayFX(pool.config.extraDeathFXNames[i], base.transform.position);
		}
		if (Data.saveFile.blood)
		{
			SoundManager.PlaySoundAtPosition("FleshExplosion", base.transform.position);
			if (pool.config.bloodColor.a > 0f)
			{
				BloodsplatManager.RequestSplat(base.transform.position, pool.config);
			}
		}
	}

	public virtual GameObject SpawnObjectOnDeath()
	{
		GameObject obj = Object.Instantiate(pool.config.objectSpawnedOnDeath, null);
		Vector3 position = base.transform.position;
		position.y = 0f;
		obj.transform.position = position;
		return obj;
	}

	public bool InBloodlustRange(float mult = 1f)
	{
		return Vector3.Distance(base.transform.position, PlayerMovement.I.transform.position) <= Player.BloodlustRange() * mult;
	}

	public bool InHolyHammerRange(bool shadow = false)
	{
		if (shadow)
		{
			return Vector3.Distance(base.transform.position, ShadowDisplay.I.shadow.transform.position) <= Player.HolyHammerSize();
		}
		return Vector3.Distance(base.transform.position, PlayerMovement.I.transform.position) <= Player.HolyHammerSize();
	}

	public void TryRemoveFromActiveOpponentsList()
	{
		if (OpponentsManager.I.activeOpponents.Contains(this))
		{
			OpponentsManager.I.activeOpponents.Remove(this);
		}
	}

	public virtual void Despawn()
	{
		if (persistentEffects.Count > 0)
		{
			for (int i = 0; i < persistentEffects.Count; i++)
			{
				persistentEffects[i].Repool();
			}
		}
		persistentEffects.Clear();
		pool.Pool(this);
	}

	private void InstantDeath()
	{
		PlayDeathFX(Vector3.zero);
		Despawn();
	}

	private IEnumerator DeathSequence()
	{
		deathSequencePlaying = true;
		animation.HitReact(lastDamageDirection);
		Vector3 offset = Vector3.zero;
		switch (lastDamageDirection)
		{
		case 0:
			offset = new Vector3(-0.6f, 0f, 0.6f);
			break;
		case 1:
			offset = new Vector3(0f, 0f, 0.4f);
			break;
		case 2:
			offset = new Vector3(0.6f, 0f, 0.6f);
			break;
		}
		yield return new WaitForSeconds(0.03f);
		PlayDeathFX(offset);
		yield return new WaitForSeconds(0.2f);
		deathSequencePlaying = false;
		Despawn();
	}

	public void SendBoundAnalytics()
	{
		Analytics.EnemyCrossedTheLine(pool.config.opponentName, health.hp, health.maxHp);
	}

	public void SetUntargetable()
	{
		untargetable = true;
		health.HideHealthTM();
	}

	public void LaunchFromUnderBoss()
	{
		animation.animationDelay = 0f;
		animation.SetAnimSpeed(1f);
		untargetable = false;
		preventMovement = false;
		health.ShowHealthTM();
	}

	public virtual OpponentHealth Health(float pos = 0f)
	{
		return health;
	}

	public void Buff()
	{
		buffed = true;
		persistentEffects.Add(FXManager.PlayParentedFX("PersistentEffect_Gold", base.transform.position, base.transform) as FX_PersistentEffect);
	}

	public void TryScar(int amount)
	{
		if (!(Player.ScarDamage() <= 0f))
		{
			health.scar += amount;
			if ((float)health.scar >= 16f * Player.ScarActivationMultiplier())
			{
				SoundManager.PlaySound("Impact_Scar");
				health.scar -= Mathf.RoundToInt(16f * Player.ScarActivationMultiplier());
				HandleNonBulletDamage(DamageType.scar, Player.ScarDamage());
			}
		}
	}

	public void TryAddFire(int amount)
	{
		if (!(Player.FireDamage() <= 0f))
		{
			health.fireStacks.Add(amount);
		}
	}

	public void TryAddPlague(int amount)
	{
		if (!(Player.PlagueDamage() <= 0f))
		{
			Health().plagueStacks.Add(amount);
		}
	}

	public virtual int CurrentSize()
	{
		return pool.config.size;
	}

	public Transform GetModel()
	{
		return GetComponent<OpponentAnimation>().anim.gameObject.transform;
	}
}
