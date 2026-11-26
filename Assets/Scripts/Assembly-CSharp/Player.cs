using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Player
{
	public static float holyCooldownT;

	public static bool autoHoly;

	public static int holyBullets;

	public static int holyCharges;

	public static List<float> activeHolyFervors = new List<float>();

	public static List<float> activeBloodlusts = new List<float>();

	public static List<Vector2Int> lifesteal = new List<Vector2Int>();

	public static float epiphanyT;

	public static List<ItemConfig> endlessExtraRunes = new List<ItemConfig>();

	public static List<FX_MercenaryEffect> mercenaryEffects = new List<FX_MercenaryEffect>();

	public static bool invincible;

	private static List<float> bonusTypeAmounts = new List<float>();

	private static float lifestealT;

	private static float lifestealGain;

	public static bool dead;

	public static float damageZoneDamage;

	public static float damageZoneT;

	public static DamageType lastDamageZoneType;

	public static void StartNewGame()
	{
		Data.ResetGameSave();
		Data.saveFile.currentGameSave.currentLevel = 0;
		Data.saveFile.currentGameSave.currentStage = 0;
		Data.saveFile.currentGameSave.itemIDs = new List<string>();
		Data.saveFile.currentGameSave.bannedItems = new List<string>();
		Data.saveFile.currentGameSave.favoredItems = new List<string>();
		Data.saveFile.currentGameSave.gold = 0f;
		Data.saveFile.currentGameSave.totalGold = 0;
		Data.saveFile.currentGameSave.currentCatacombsMenu = -1;
		holyCharges = 1;
		autoHoly = false;
		Data.saveFile.currentGameSave.marks = 0;
		Data.saveFile.currentGameSave.rerolls = 0;
		for (int i = 0; i < Data.saveFile.usedUniqueObjects.Count; i++)
		{
			CatacombsUniqueObjectName catacombsUniqueObjectName = Data.saveFile.usedUniqueObjects[i];
			if ((uint)(catacombsUniqueObjectName - 8) <= 2u)
			{
				Data.saveFile.currentGameSave.rerolls++;
			}
		}
		if (R.gs.openCatacombs)
		{
			Data.saveFile.currentGameSave.rerolls = 3;
		}
		Data.saveFile.currentGameSave.started = true;
		ResetGameplayValues();
		Analytics.NewGame();
	}

	public static void ResetGameplayValues()
	{
		CalculateTotalAmounts();
		epiphanyT = 0f;
		activeHolyFervors = new List<float>();
		activeBloodlusts = new List<float>();
		lifesteal = new List<Vector2Int>();
		holyBullets = 0;
		holyCharges = 1;
		dead = false;
		invincible = false;
		Data.saveFile.currentGameSave.goldenImpsBonus = 0;
		Data.saveFile.currentGameSave.currentCatacombsMenu = -1;
		endlessExtraRunes = new List<ItemConfig>();
		mercenaryEffects = new List<FX_MercenaryEffect>();
		holyCooldownT = 0f;
		damageZoneDamage = 0f;
		damageZoneT = 0f;
		if (HasHoly() && holyCharges < 1)
		{
			holyCharges = 1;
		}
		CalculateTotalAmounts();
		Data.saveFile.currentGameSave.hp = MaxHP();
	}

	public static void GetItem(string itemID)
	{
		float num = MaxHP();
		Data.saveFile.currentGameSave.itemIDs.Add(itemID);
		Analytics.AcquiredItem(itemID);
		ItemConfig itemConfig = R.ItemConfigByID(itemID);
		CalculateTotalAmounts();
		if ((bool)MainManager.I)
		{
			if (itemConfig.ItemId.Contains("holy"))
			{
				if (holyCharges < 1)
				{
					holyCharges = 1;
					holyCooldownT = 0f;
				}
				if (itemConfig.type == ItemType.gem && HolyGemBuff())
				{
					GainGold(50f);
				}
			}
			else if (itemConfig.ItemId.Contains("blood") && MainManager.I.gameState == GameState.play)
			{
				TryStartBloodlust();
			}
		}
		for (int i = 0; i < itemConfig.bonuses.Length; i++)
		{
			switch (itemConfig.bonuses[i].type)
			{
			case BonusType.regen:
			{
				float num4 = MaxHP() - Data.saveFile.currentGameSave.hp;
				if (num4 > 0f)
				{
					float num5 = Regen() * 5f;
					if (itemConfig.type == ItemType.gem && RegenGemBuff())
					{
						num5 *= 2f;
					}
					if (num5 > num4)
					{
						num5 = num4;
					}
					GainHP(num5);
					HealthUI.I.HPFeedback(num5, Color.green, positive: true);
				}
				break;
			}
			case BonusType.maxHPPerLevel:
				GainHP(itemConfig.bonuses[i].amount);
				HealthUI.I.HPFeedback(itemConfig.bonuses[i].amount, Color.green, positive: true);
				break;
			case BonusType.healthMultiplier:
			{
				if (Data.saveFile.currentGameSave.hp > MaxHP())
				{
					Data.saveFile.currentGameSave.hp = MaxHP();
					break;
				}
				float num2 = MaxHP() / num;
				float num3 = Data.saveFile.currentGameSave.hp * num2;
				if (num3 > Data.saveFile.currentGameSave.hp)
				{
					GainHP(num3 - Data.saveFile.currentGameSave.hp);
				}
				break;
			}
			case BonusType.hpPerMark:
				GainHP(itemConfig.bonuses[i].amount * (float)Data.saveFile.currentGameSave.marks);
				HealthUI.I.HPFeedback(itemConfig.bonuses[i].amount * (float)Data.saveFile.currentGameSave.marks, Color.green, positive: true);
				break;
			case BonusType.rerollPerLevel:
				Data.saveFile.currentGameSave.rerolls += Mathf.RoundToInt(itemConfig.bonuses[i].amount);
				break;
			case BonusType.armor:
				if (itemConfig.type == ItemType.gem && ArmorGemBuff())
				{
					FXManager.PlayFX("ArmorGemBuff", PlayerMovement.I.transform.position);
				}
				break;
			case BonusType.baseDamage:
				if (itemConfig.type == ItemType.gem && DamageGemBuff())
				{
					FXManager.PlayFX("DamageGemBuff", PlayerMovement.I.transform.position);
				}
				break;
			case BonusType.fireRate:
				if (itemConfig.type == ItemType.gem && FireRateGemBuff())
				{
					FXManager.PlayFX("FireRateGemBuff", PlayerMovement.I.transform.position);
				}
				break;
			}
		}
		if ((bool)PlayerAnimation.I)
		{
			PlayerAnimation.I.PickupItem();
		}
		if ((bool)MainManager.I)
		{
			PlayerWeapon.I.RefreshSideCannons();
			if (MainManager.I.gameState != GameState.cinematic && MainManager.I.gameState != GameState.win)
			{
				PlayerDisplay.I.ItemFeedback(itemID);
				FXManager.PlayTextMessage("textMessage_Bonus", PlayerMovement.I.transform.position + new Vector3(-0.213f, 0f, 0f), PlayerMovement.I.transform, (itemConfig.type == ItemType.gem) ? R.ItemDescription(itemConfig.ItemId) : R.ItemConfigByID(itemID).ItemNameTranslated(), Color.white, 2.6f);
			}
			if (itemConfig.type == ItemType.rune)
			{
				PermanentRuneChoiceManager.I.TryAddConfig(itemID);
				if (MainManager.I.currentSegment > 0)
				{
					MainManager.I.TryItemTutorial();
				}
			}
		}
		CalculateTotalAmounts();
		if ((itemConfig.type != ItemType.gem || !CatacombsManager.I) && itemConfig.soundName != "" && Time.timeSinceLevelLoad > 0.5f)
		{
			SoundManager.PlaySound(itemConfig.soundName);
		}
	}

	public static void LoseAllRunes()
	{
		for (int num = Data.saveFile.currentGameSave.itemIDs.Count - 1; num >= 0; num--)
		{
			if (!Data.saveFile.currentGameSave.itemIDs[num].Contains("permanent") && Data.saveFile.currentGameSave.itemIDs[num].Contains("rune"))
			{
				if (Data.saveFile.currentGameSave.currentLevel == 5)
				{
					endlessExtraRunes.Add(R.ItemConfigByID(Data.saveFile.currentGameSave.itemIDs[num]));
				}
				TryLooseItem(Data.saveFile.currentGameSave.itemIDs[num], 1);
			}
		}
		List<ItemConfig> list = endlessExtraRunes.OrderBy((ItemConfig x) => UnityEngine.Random.value).ToList();
		endlessExtraRunes.Clear();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			endlessExtraRunes.Add(list[num2]);
		}
		CalculateTotalAmounts();
	}

	public static bool TryLooseItem(string itemID, int amount, bool gainMoney = false)
	{
		bool result = false;
		for (int i = 0; i < amount; i++)
		{
			for (int j = 0; j < Data.saveFile.currentGameSave.itemIDs.Count; j++)
			{
				if (Data.saveFile.currentGameSave.itemIDs[j].Contains("permanent"))
				{
					continue;
				}
				ItemConfig itemConfig = R.ItemConfigByID(Data.saveFile.currentGameSave.itemIDs[j]);
				if (itemConfig.ItemId == itemID)
				{
					if (gainMoney)
					{
						GainGold(itemConfig.sellPrice);
					}
					Data.saveFile.currentGameSave.itemIDs.RemoveAt(j);
					Analytics.GemToSell(itemID);
					result = true;
					break;
				}
			}
		}
		CalculateTotalAmounts();
		return result;
	}

	public static float TotalAmountFromBonusType(BonusType bonusType)
	{
		return bonusTypeAmounts[(int)bonusType];
	}

	private static float CalculateTotalAmountFromBonusType(BonusType bonusType)
	{
		float num = 0f;
		for (int i = 0; i < Data.saveFile.currentGameSave.itemIDs.Count; i++)
		{
			ItemConfig itemConfig = R.ItemConfigByID(Data.saveFile.currentGameSave.itemIDs[i]);
			for (int j = 0; j < itemConfig.bonuses.Length; j++)
			{
				if (itemConfig.bonuses[j].type == bonusType)
				{
					num += itemConfig.bonuses[j].amount;
				}
			}
		}
		return num;
	}

	private static float CalculateTotalWeight()
	{
		float num = 0f;
		List<string> list = new List<string>();
		for (int i = 0; i < Data.saveFile.currentGameSave.itemIDs.Count; i++)
		{
			ItemConfig itemConfig = R.ItemConfigByID(Data.saveFile.currentGameSave.itemIDs[i]);
			if (!list.Contains(itemConfig.ItemId))
			{
				for (int j = 0; j < itemConfig.bonuses.Length; j++)
				{
					if (itemConfig.bonuses[j].type == BonusType.weight)
					{
						num += itemConfig.bonuses[j].amount;
					}
				}
				list.Add(itemConfig.ItemId);
				continue;
			}
			for (int k = 0; k < itemConfig.bonuses.Length; k++)
			{
				if (itemConfig.bonuses[k].type == BonusType.weight)
				{
					num = ((!(itemConfig.bonuses[k].amount < 0f)) ? (num + itemConfig.bonuses[k].amount / 2f) : (num + itemConfig.bonuses[k].amount));
				}
			}
		}
		return num;
	}

	public static void CalculateTotalAmounts()
	{
		bonusTypeAmounts.Clear();
		for (int i = 0; i < Enum.GetNames(typeof(BonusType)).Length; i++)
		{
			if (i == 27)
			{
				bonusTypeAmounts.Add(CalculateTotalWeight());
			}
			else
			{
				bonusTypeAmounts.Add(CalculateTotalAmountFromBonusType((BonusType)i));
			}
		}
		if ((bool)ItemsUI.I)
		{
			ItemsUI.I.updateDisplay = true;
		}
	}

	public static void GainMark(int amount)
	{
		Data.saveFile.currentGameSave.marks += amount;
		GainHP(HPPerMark() * HPMultiplier());
		HealthUI.I.HPFeedback(HPPerMark() * HPMultiplier(), R.graphic.markColor, positive: true);
		HealthUI.I.MaxHPMarkFeedback();
		HealthUI.I.MarkFeedback();
		if (!R.InTutorial())
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(amount, LevelStatType.marksAmassed);
		}
	}

	public static float Speed()
	{
		float num = R.player.baseSpeed * (1f + (Acceleration() - 1f) * 0.3f);
		if (Acceleration() < 0.5f)
		{
			num *= Acceleration();
		}
		num *= 1f + TotalAmountFromBonusType(BonusType.moveSpeed) / 100f * (1f + ((HolyEffectOn() && HolyMovespeedMultiplier() > 0f) ? HolyMovespeedMultiplier() : 0f));
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.movementSpeed)
				{
					num *= 1f + mercenaryEffects[i].power / 100f;
				}
			}
		}
		if (WeightAffectsMovementSpeed() && (Weight() > 0f || (HolyEffectOn() && HolyWeight() > 0f)))
		{
			num /= 1f + (WeightDivider() - 1f) * R.player.weightSpeedDividerFactor;
		}
		return num;
	}

	public static float BulletSpeed()
	{
		float baseBulletSpeed = R.player.baseBulletSpeed;
		baseBulletSpeed += TotalAmountFromBonusType(BonusType.bulletSpeed);
		if (baseBulletSpeed < 3f)
		{
			baseBulletSpeed = 3f;
		}
		return baseBulletSpeed;
	}

	public static float BulletSize()
	{
		float baseBulletSize = R.player.baseBulletSize;
		baseBulletSize += TotalAmountFromBonusType(BonusType.bulletSize);
		float num = TotalAmountFromBonusType(BonusType.randomBulletSize);
		if (num > 0f)
		{
			num = UnityEngine.Random.Range(0f - num, num);
			baseBulletSize += num;
		}
		return baseBulletSize;
	}

	public static float BurstDelay()
	{
		return R.player.baseBurstDelay / ReloadSpeed();
	}

	public static float ReloadTime()
	{
		float num = 1f;
		if (HolyEffectOn() && HolyLaserStrikes() > 0f)
		{
			num = 3f / HolyLaserStrikes() / (ShootsFromPortals() ? 2f : 1f);
		}
		return R.player.baseReloadTime / ReloadSpeed() * num;
	}

	public static float ReloadSpeed()
	{
		float baseReloadSpeed = R.player.baseReloadSpeed;
		baseReloadSpeed *= ReloadSpeedMultiplier();
		baseReloadSpeed *= 1f + TotalAmountFromBonusType(BonusType.fireRateMultiplier) / 100f;
		if (R.InTutorial())
		{
			baseReloadSpeed *= R.player.tutorialReloadSpeedBonus;
		}
		if (epiphanyT > 0f)
		{
			baseReloadSpeed = ((MainManager.I.currentSegment < R.ls.altarSegments[1]) ? (baseReloadSpeed * R.CurrentLevelConfig().epiphanyValues[0]) : (baseReloadSpeed * R.CurrentLevelConfig().epiphanyValues[1]));
		}
		baseReloadSpeed /= WeightDivider();
		if ((bool)MainManager.I && MainManager.I.currentBoss != null)
		{
			baseReloadSpeed *= R.player.bossBonusFireRate;
		}
		return baseReloadSpeed;
	}

	public static float ReloadSpeedMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.fireRate);
		if (FireRatePer1000Gold() > 0f)
		{
			num += FireRatePer1000Gold() * (Data.saveFile.currentGameSave.gold / 1000f);
		}
		if (HolyEffectOn())
		{
			num += TotalAmountFromBonusType(BonusType.holyFervorReloadSpeedMultiplier) * (float)activeHolyFervors.Count;
		}
		if (BloodlustOn())
		{
			num += TotalAmountFromBonusType(BonusType.bloodlustReloadSpeedMultiplier) * (float)activeBloodlusts.Count;
		}
		if (Data.saveFile.currentGameSave.hp >= MaxHP())
		{
			num += TotalAmountFromBonusType(BonusType.maxHPFireRateMultiplier);
		}
		if (TotalAmountFromBonusType(BonusType.ondeFireRateMultiplier) > 0f && (bool)MainManager.I)
		{
			num += Mathf.Sin(PlayerEffects.I.ondeTime) * TotalAmountFromBonusType(BonusType.ondeFireRateMultiplier);
		}
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.fireRate)
				{
					num += mercenaryEffects[i].power;
				}
			}
		}
		return 1f + num / 100f;
	}

	public static float Weight()
	{
		float num = TotalAmountFromBonusType(BonusType.weight);
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public static float WeightDivider()
	{
		float num = 0f;
		num += Weight();
		if (HolyEffectOn())
		{
			num += HolyWeight();
		}
		return 1f + num / 100f;
	}

	public static float HolyFervorReloadSpeedMultiplierBonus()
	{
		return (0f + TotalAmountFromBonusType(BonusType.holyFervorReloadSpeedMultiplier)) / 100f;
	}

	public static float BloodlustReloadSpeedMultiplierBonus()
	{
		return (0f + TotalAmountFromBonusType(BonusType.bloodlustReloadSpeedMultiplier)) / 100f;
	}

	public static float Damage()
	{
		float baseDamage = R.player.baseDamage;
		baseDamage += TotalAmountFromBonusType(BonusType.baseDamage);
		baseDamage += (float)WeightBonusDamage();
		baseDamage += BaseDamagePerArmor();
		baseDamage *= DamageMultiplier();
		if (DamagePer1000Gold() > 0f)
		{
			baseDamage += DamagePer1000Gold() * Data.saveFile.currentGameSave.gold / 1000f;
		}
		if (activeHolyFervors.Count > 0)
		{
			baseDamage += HolyDamage() * (float)activeHolyFervors.Count;
		}
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.damage)
				{
					baseDamage += mercenaryEffects[i].power;
				}
			}
		}
		if (baseDamage < 1f)
		{
			baseDamage = 1f;
		}
		return Mathf.RoundToInt(baseDamage);
	}

	public static int WeightBonusDamage()
	{
		float num = TotalAmountFromBonusType(BonusType.weight) / 10f;
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.weightDamage) * num);
	}

	public static float FocusDamage()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.focus) * DamageMultiplier());
	}

	public static float BaseDamagePerArmor()
	{
		float num = TotalAmountFromBonusType(BonusType.baseDamagePerArmor);
		if (num <= 0f)
		{
			return 0f;
		}
		return Mathf.RoundToInt(Armor() / num);
	}

	public static bool KillsFire()
	{
		return TotalAmountFromBonusType(BonusType.killsFire) > 0f;
	}

	public static float PierceDamage()
	{
		return 1f;
	}

	public static float BulletNoise()
	{
		float num = R.player.baseBulletNoise + TotalAmountFromBonusType(BonusType.bulletNoise);
		num += (ReloadSpeed() - R.player.baseReloadSpeed) * 0.18f;
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public static float GunRadius()
	{
		float num = TotalAmountFromBonusType(BonusType.gunSpread);
		float num2 = 0f;
		float num3 = 50f;
		while (num >= 50f)
		{
			num -= 50f;
			num2 += num3;
			num3 /= 1.5f;
		}
		num2 += (ReloadSpeed() - R.player.baseReloadSpeed) * 1.3f;
		if (num2 > 10000f)
		{
			num2 = 10000f;
		}
		return R.player.gunRadius + 0.4f * (num2 / 100f);
	}

	public static float DamageMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.damageMultiplier);
		if (Data.saveFile.currentGameSave.hp >= MaxHP())
		{
			num += TotalAmountFromBonusType(BonusType.maxHPDamageMultiplier);
		}
		return 1f + num / 100f;
	}

	public static float LowHPDamageMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.lowHPDamage);
		return 1f + num / 100f;
	}

	public static float BloodlustRangeDamageMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.bloodlustRangeDamageMultiplier);
		return 1f + num / 100f;
	}

	public static float MaxHPDamageMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.maxHPDamageMultiplier);
		return 1f + num / 100f;
	}

	public static float SideCannonDamage()
	{
		return Mathf.CeilToInt(Damage() * SideCannonMultiplier());
	}

	private static float SideCannonMultiplier()
	{
		return R.player.baseSideCannonMultiplier;
	}

	public static int SideCannonsPairAmount()
	{
		int num = 0;
		num += Mathf.CeilToInt(TotalAmountFromBonusType(BonusType.sideCannonsPairAmount));
		if (HolyEffectOn())
		{
			num += HolySideCannonsPairAmount() * activeHolyFervors.Count;
		}
		if (BloodlustOn())
		{
			num += BloodlustSideCannonsPairAmount() * activeBloodlusts.Count;
		}
		return num;
	}

	public static int HolySideCannonsPairAmount()
	{
		return Mathf.CeilToInt(TotalAmountFromBonusType(BonusType.holySideCannonsPairBonus));
	}

	public static int BloodlustSideCannonsPairAmount()
	{
		return Mathf.CeilToInt(TotalAmountFromBonusType(BonusType.bloodlustSideCannonsPairBonus));
	}

	public static float SideCannonSpread()
	{
		float num = R.player.baseSideCannonSpread + TotalAmountFromBonusType(BonusType.sideCannonsSpread);
		if (num < 0f)
		{
			num = 0f;
		}
		if (SideCannonsPairAmount() == 1)
		{
			return num / ((float)SideCannonsPairAmount() * 2f) / 2f;
		}
		if (SideCannonsPairAmount() == 2)
		{
			return num / ((float)SideCannonsPairAmount() * 2f) / 1.5f;
		}
		if (SideCannonsPairAmount() == 3)
		{
			return num / ((float)SideCannonsPairAmount() * 2f) / 1.66f;
		}
		if (SideCannonsPairAmount() == 4)
		{
			return num / ((float)SideCannonsPairAmount() * 2f) / 1.78f;
		}
		return num / ((float)SideCannonsPairAmount() * 1.9f);
	}

	public static float HolyDamage()
	{
		float num = TotalAmountFromBonusType(BonusType.holyDamage);
		if (HolyDamagePer1000Gold() > 0f)
		{
			num += HolyDamagePer1000Gold() * Data.saveFile.currentGameSave.gold / 1000f;
		}
		return num;
	}

	public static float HolyBulletDamage()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyBulletDamage) * DamageMultiplier() + HolyDamage());
	}

	public static float SideCannonHolyBulletDamage()
	{
		return HolyBulletDamage() * SideCannonMultiplier();
	}

	public static int Pierce()
	{
		int basePierce = R.player.basePierce;
		basePierce += Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.pierce));
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.fireAndCombust)
				{
					basePierce++;
				}
			}
		}
		if (HolyEffectOn())
		{
			basePierce += HolyPierce();
		}
		return basePierce;
	}

	public static int HolyPierce()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyPierce));
	}

	public static int HolyBulletPierce()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyBulletPierce));
	}

	public static float HolyCollapseDamage()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyCollapseDamageMultiplier) / 100f * MaxHP() * DamageMultiplier());
	}

	public static int SideCannonPierce()
	{
		return Mathf.CeilToInt((float)Pierce() * SideCannonMultiplier());
	}

	public static int SideCannonHolyBulletPierce()
	{
		return Mathf.CeilToInt((float)HolyBulletPierce() * SideCannonMultiplier());
	}

	public static int Burst()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.burst));
	}

	public static float ScarDamage()
	{
		return Mathf.RoundToInt((0f + TotalAmountFromBonusType(BonusType.scarDamage)) * (1f + TotalAmountFromBonusType(BonusType.scarDamageMultiplier) / 100f) * DamageMultiplier());
	}

	public static float SilverBulletDamage()
	{
		return Mathf.RoundToInt((0f + TotalAmountFromBonusType(BonusType.silverBullet)) * DamageMultiplier());
	}

	public static float SideCannonSilverBulletDamage()
	{
		return SilverBulletDamage() * SideCannonMultiplier();
	}

	public static int SilverBulletPierce()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.silverBulletPierce));
	}

	public static int SideCannonSilverBulletPierce()
	{
		return Mathf.CeilToInt((float)SilverBulletPierce() * SideCannonMultiplier());
	}

	public static float SideCannonScarDamage()
	{
		return Mathf.RoundToInt(ScarDamage() * SideCannonMultiplier());
	}

	public static float ExecuteThreshold()
	{
		return TotalAmountFromBonusType(BonusType.execute) / 100f;
	}

	public static float RevengeMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.revenge) / 100f;
	}

	public static float RevengeRange()
	{
		float num = TotalAmountFromBonusType(BonusType.revengeRange);
		if ((bool)MainManager.I && num > 0f && MainManager.I.bossT > 0f)
		{
			return 20f;
		}
		return num;
	}

	public static float AvengeRange()
	{
		float num = TotalAmountFromBonusType(BonusType.avengeRange);
		if ((bool)MainManager.I && num > 0f && MainManager.I.bossT > 0f)
		{
			return 20f;
		}
		return num;
	}

	public static float MaxHP()
	{
		if (R.gs.gameMode == GameMode.art || R.gs.godMode)
		{
			return 1E+10f;
		}
		float num = (R.InTutorial() ? R.player.baseHP_tutorial : R.player.baseHP);
		num += TotalAmountFromBonusType(BonusType.maxHPPerLevel) * (float)(Data.saveFile.currentGameSave.currentStage + 1);
		num += (float)Data.saveFile.currentGameSave.marks * HPPerMark();
		num *= HPMultiplier();
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.giant)
				{
					num += mercenaryEffects[i].power;
				}
			}
		}
		if (num < 1f)
		{
			num = 1f;
		}
		return num;
	}

	public static float HPMultiplier()
	{
		float num = 1f + TotalAmountFromBonusType(BonusType.healthMultiplier) / 100f;
		if (num <= 0f)
		{
			num = 1E-05f;
		}
		return num;
	}

	public static float HPPerMark()
	{
		float num = R.player.baseHPPerMark + TotalAmountFromBonusType(BonusType.hpPerMark);
		if (num < 1f)
		{
			num = 1f;
		}
		return Mathf.FloorToInt(num);
	}

	public static float Regen()
	{
		float num = R.player.baseRegen;
		if (R.InTutorial())
		{
			num = R.player.baseRegen_tutorial;
		}
		num += TotalAmountFromBonusType(BonusType.regen);
		if (num < 0f)
		{
			num = 0f;
		}
		if (RegenPer1000Gold() > 0f)
		{
			num += RegenPer1000Gold() * Data.saveFile.currentGameSave.gold / 1000f;
		}
		if ((bool)PlayerDisplay.I && PlayerDisplay.I.hasAureola)
		{
			num *= R.player.epiphanyBonusRegenPerEpiphany[Data.saveFile.currentGameSave.currentStage];
		}
		float num2 = 1f;
		if (activeBloodlusts.Count > 0)
		{
			num2 += BloodlustRegenMultiplierBonus() * (float)activeBloodlusts.Count;
		}
		if (activeHolyFervors.Count > 0)
		{
			num2 += HolyFervorRegenMultiplierBonus() * (float)activeHolyFervors.Count;
		}
		num *= num2;
		num *= RegenMultiplier();
		if (R.InTutorial())
		{
			num *= R.player.tutorialRegenBonus;
		}
		num /= RegenSlow();
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.giant)
				{
					num *= 2f;
				}
			}
		}
		if ((bool)MainManager.I && MainManager.I.currentBoss != null)
		{
			num *= R.player.bossBonusRegen;
		}
		return num;
	}

	public static float RegenSlow()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.regenSlow);
		return 1f + num / 100f;
	}

	public static float RegenMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.regenMultiplier);
		return 1f + num / 100f;
	}

	public static float BodySize()
	{
		float num = 1f + TotalAmountFromBonusType(BonusType.bodySize) / 100f;
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.giant)
				{
					num += 0.5f;
				}
			}
		}
		return num;
	}

	public static float Armor()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.armor);
		if (ArmorPer1000Gold() > 0f)
		{
			num += ArmorPer1000Gold() * Data.saveFile.currentGameSave.gold / 1000f;
		}
		num *= ArmorMultiplier();
		return Mathf.RoundToInt(num);
	}

	public static float ArmorMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.armorMultiplier);
		return 1f + num / 100f;
	}

	public static float DamoclesMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.damoclesMultiplier) / 100f + R.player.baseDamoclesMultiplier;
	}

	public static int DamoclesSwords()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.damoclesAmount));
	}

	public static float HolyFervorDuration()
	{
		return R.player.baseHolyDuration * (1f + TotalAmountFromBonusType(BonusType.holyFervorDuration) / 100f);
	}

	public static float HolyCooldown()
	{
		float baseHolyCooldown = R.player.baseHolyCooldown;
		baseHolyCooldown /= 1f + TotalAmountFromBonusType(BonusType.holyCooldown) / 100f;
		if (epiphanyT > 0f)
		{
			int num = Data.saveFile.currentGameSave.currentStage;
			if (num >= R.player.epiphanyHolyCooldownReductionPerStage.Length)
			{
				num = R.player.epiphanyHolyCooldownReductionPerStage.Length - 1;
			}
			baseHolyCooldown /= R.player.epiphanyHolyCooldownReductionPerStage[num];
		}
		if ((bool)MainManager.I && MainManager.I.currentBoss != null)
		{
			baseHolyCooldown *= R.player.bossBonusHolyCooldownReduction;
		}
		if (baseHolyCooldown < HolyFervorDuration() && HasHolyFervor())
		{
			baseHolyCooldown = HolyFervorDuration();
		}
		if (baseHolyCooldown < 0.5f)
		{
			baseHolyCooldown = 0.5f;
		}
		return baseHolyCooldown;
	}

	public static int MaxHolyCharges()
	{
		return 1 + Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyCharges));
	}

	public static float HolyFervorRegenMultiplierBonus()
	{
		return TotalAmountFromBonusType(BonusType.holyRegen) / 100f;
	}

	public static float HolyLaserStrikes()
	{
		return TotalAmountFromBonusType(BonusType.holyLaser);
	}

	public static float HolyWeight()
	{
		return TotalAmountFromBonusType(BonusType.holyWeight);
	}

	public static float HolyBashDamage()
	{
		return Armor() * 3f;
	}

	public static int HolyBashAmount()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.holyBashAmount));
	}

	public static float BloodlustRange()
	{
		if (BloodlustSizeIsHolyHammerSize())
		{
			return HolyHammerSize();
		}
		return R.player.baseBloodlustRange;
	}

	public static float BloodlustDuration()
	{
		return R.player.baseBloodlustDuration * (1f + TotalAmountFromBonusType(BonusType.bloodlustDuration) / 100f);
	}

	public static float BloodlustMaxStacks()
	{
		return 1 + Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.bloodlustMaxStacks));
	}

	public static float BloodlustRegenMultiplierBonus()
	{
		return TotalAmountFromBonusType(BonusType.bloodlustRegenMultiplier) / 100f;
	}

	public static float BloodBileDuration()
	{
		return TotalAmountFromBonusType(BonusType.bloodbileDuration) * (1f + TotalAmountFromBonusType(BonusType.bloodlustDuration) / 100f);
	}

	public static float BloodBileDamage()
	{
		return TotalAmountFromBonusType(BonusType.bloodbileDamage);
	}

	public static float BloodbileSlowBonus()
	{
		return TotalAmountFromBonusType(BonusType.bloodbileSlow);
	}

	public static float BloodbileSlowMultiplier()
	{
		float num = R.player.baseBloodbileSlow + BloodbileSlowBonus();
		if (num >= 90f)
		{
			num = 90f;
		}
		num /= 100f;
		return 1f - num;
	}

	public static bool HasBloodBile()
	{
		if (!(BloodBileDuration() > 0f) && !(BloodBileDamage() > 0f))
		{
			return BloodbileSlowBonus() > 0f;
		}
		return true;
	}

	public static int Bloodbats()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.bloodbat));
	}

	public static int BloodbatDamage()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.bloodbatDamage));
	}

	public static float GoldMultiplier()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.goldMultiplier);
		return 1f + num / 100f;
	}

	public static float Lifesteal()
	{
		return TotalAmountFromBonusType(BonusType.lifesteal) / 100f;
	}

	public static void AddLifesteal(float amount)
	{
		lifesteal.Add(new Vector2Int(4, Mathf.RoundToInt(amount / 4f)));
	}

	public static void LifestealUpdate()
	{
		lifestealT += Time.deltaTime;
		if (!(lifestealT >= 0.5f))
		{
			return;
		}
		lifestealT -= 0.5f;
		lifestealGain = 0f;
		for (int num = lifesteal.Count - 1; num >= 0; num--)
		{
			lifestealGain += lifesteal[num].y;
			Vector2Int value = new Vector2Int(lifesteal[num].x, lifesteal[num].y);
			value.x--;
			if (value.x <= 0)
			{
				lifesteal.RemoveAt(num);
			}
			else
			{
				lifesteal[num] = value;
			}
		}
	}

	public static float AccelerationInverseMult()
	{
		return 1f / Acceleration();
	}

	public static float Acceleration()
	{
		float baseAcceleration = R.CurrentLevelConfig().baseAcceleration;
		float num = 1f;
		if (Data.saveFile.currentGameSave.currentStage == 5 && (bool)MainManager.I)
		{
			num += (float)MainManager.I.endlessLevel * 0.5f;
		}
		num += MainManager.I.replayedLevelAcceleration;
		if (R.LevelIsInHistoricalOrder())
		{
			num += 0.05f;
		}
		return baseAcceleration * num * MainManager.I.tutorialAcceleration;
	}

	public static float BossDamageOnStartMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.bossDamageOnStart) / 100f;
	}

	public static bool PriestsDropTwoGems()
	{
		return TotalAmountFromBonusType(BonusType.priestsDrop2) > 0f;
	}

	public static bool WeightAffectsMovementSpeed()
	{
		return TotalAmountFromBonusType(BonusType.weightDoesntAffectMovement) <= 0f;
	}

	public static bool ImpsDropGold()
	{
		return TotalAmountFromBonusType(BonusType.impsDontDropGold) <= 0f;
	}

	public static bool TrollsDropAGem()
	{
		return TotalAmountFromBonusType(BonusType.trollsDropGem) > 0f;
	}

	public static float MaxHPPerMeleeKill()
	{
		return TotalAmountFromBonusType(BonusType.maxHPPerMeleeKill);
	}

	public static bool GoldenImpsToMark()
	{
		return TotalAmountFromBonusType(BonusType.goldenImpstoMark) > 0f;
	}

	public static bool MarkImpsToGolden()
	{
		return TotalAmountFromBonusType(BonusType.marksImpsToGolden) > 0f;
	}

	public static bool PriestsExplode()
	{
		return TotalAmountFromBonusType(BonusType.priestsExplode) > 0f;
	}

	public static bool HasMegaSilverBullet()
	{
		return TotalAmountFromBonusType(BonusType.megaSilverBullet) > 0f;
	}

	public static float LightningBouncesDamageMultiplier()
	{
		return 1f + TotalAmountFromBonusType(BonusType.lightingBouncesDamageMultiplierBonus) / 100f;
	}

	public static bool WiderHolyBash()
	{
		return TotalAmountFromBonusType(BonusType.widerHolyBash) > 0f;
	}

	public static bool DamoclesKills()
	{
		return TotalAmountFromBonusType(BonusType.damoclesKills) > 0f;
	}

	public static bool BulletOverkill()
	{
		return TotalAmountFromBonusType(BonusType.bulletOverkill) > 0f;
	}

	public static bool AuraTravelsFurther()
	{
		return TotalAmountFromBonusType(BonusType.auraTravelsFurther) > 0f;
	}

	public static float ScarActivationMultiplier()
	{
		return 1f + TotalAmountFromBonusType(BonusType.scarActivationMultiplier) / 100f;
	}

	public static float TrollsHeal()
	{
		return TotalAmountFromBonusType(BonusType.trollsHeal);
	}

	public static float Aura()
	{
		return TotalAmountFromBonusType(BonusType.aura);
	}

	public static float AuraMultiplier()
	{
		float num = 0f;
		for (int i = 0; (float)i < Aura(); i++)
		{
			num += 1f / (float)(i + 1);
		}
		return num;
	}

	public static int LightningBounces()
	{
		return (int)TotalAmountFromBonusType(BonusType.lightning);
	}

	public static float FireDamage()
	{
		float num = 0f;
		num += TotalAmountFromBonusType(BonusType.fire);
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.fireAndCombust)
				{
					num += mercenaryEffects[i].power;
				}
			}
		}
		return num;
	}

	public static bool FireCombusts()
	{
		if (mercenaryEffects.Count > 0)
		{
			for (int i = 0; i < mercenaryEffects.Count; i++)
			{
				if (mercenaryEffects[i].effect == MercenaryEffect.fireAndCombust)
				{
					return true;
				}
			}
		}
		return TotalAmountFromBonusType(BonusType.fireCombusts) > 0f;
	}

	public static float PlagueDamage()
	{
		return TotalAmountFromBonusType(BonusType.plague);
	}

	public static float PlagueRange()
	{
		return 2.5f;
	}

	public static bool PlagueHeals()
	{
		return TotalAmountFromBonusType(BonusType.plagueHeals) > 0f;
	}

	public static float StunSeconds()
	{
		return TotalAmountFromBonusType(BonusType.stun);
	}

	public static float EchoDamageMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.echoDamage) / 100f;
	}

	public static float ShadowDamageMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.shadowDamageMultiplier) / 100f;
	}

	public static bool ShootsFromPortals()
	{
		return TotalAmountFromBonusType(BonusType.portals) > 0f;
	}

	public static int Portals()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.portals));
	}

	public static float HolyArmorMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.holyArmor) / 100f;
	}

	public static float HolyMovespeedMultiplier()
	{
		return TotalAmountFromBonusType(BonusType.holyMovespeed) / 100f;
	}

	public static bool PriestsDrop2Gems_Damage()
	{
		return TotalAmountFromBonusType(BonusType.priestsGive2Gems_Damage) > 0f;
	}

	public static bool PriestsDrop2Gems_Reload()
	{
		return TotalAmountFromBonusType(BonusType.priestsGive2Gems_Reload) > 0f;
	}

	public static bool PriestsDrop2Gems_Regen()
	{
		return TotalAmountFromBonusType(BonusType.priestsGive2Gems_Regen) > 0f;
	}

	public static bool PriestsDrop2Gems_Armor()
	{
		return TotalAmountFromBonusType(BonusType.priestsGive2Gems_Armor) > 0f;
	}

	public static bool PriestsDrop2Gems_Holy()
	{
		return TotalAmountFromBonusType(BonusType.priestsGive2Gems_Holy) > 0f;
	}

	public static bool CantTakeDamageZone()
	{
		return TotalAmountFromBonusType(BonusType.cantTakeDamageZone) > 0f;
	}

	public static bool CantBeStunnedOrSlowed()
	{
		return TotalAmountFromBonusType(BonusType.cantBeStunnedOrSlowed) > 0f;
	}

	public static float RerollsPerLevel()
	{
		return TotalAmountFromBonusType(BonusType.rerollPerLevel);
	}

	public static float HolyHammerDamage()
	{
		if ((bool)PlayerEffects.I && PlayerEffects.I.reviveHolyHammer)
		{
			return (TotalAmountFromBonusType(BonusType.holyHammer) + 10000f) * DamageMultiplier();
		}
		return TotalAmountFromBonusType(BonusType.holyHammer) * DamageMultiplier();
	}

	public static float HolyHammerSize()
	{
		return 3.2f * (0.5f + 0.5f * (TotalAmountFromBonusType(BonusType.holyHammerSize) + (PlayerEffects.I.reviveHolyHammer ? 0.7f : 0f)));
	}

	public static bool HolyCollapseHasLessReduction()
	{
		return TotalAmountFromBonusType(BonusType.holyCollapseLessReduction) > 0f;
	}

	public static float EchoSpeedMultiplier()
	{
		return 1f + TotalAmountFromBonusType(BonusType.echoSpeedMultiplier) / 100f;
	}

	public static int PortalExtraBullets()
	{
		return Mathf.RoundToInt(TotalAmountFromBonusType(BonusType.portalsExtraBullets));
	}

	public static float OndeSpeedMultiplier()
	{
		return 1f + TotalAmountFromBonusType(BonusType.ondeSpeedMultiplier) / 100f;
	}

	public static bool ShadowHasArmor()
	{
		return TotalAmountFromBonusType(BonusType.shadowHasArmor) > 0f;
	}

	public static bool GoldenImpsSpread()
	{
		return TotalAmountFromBonusType(BonusType.goldImpSpread) > 0f;
	}

	public static bool MarkImpsSpread()
	{
		return TotalAmountFromBonusType(BonusType.markImpSpread) > 0f;
	}

	public static bool DivineShield()
	{
		return TotalAmountFromBonusType(BonusType.divineShield) > 0f;
	}

	public static float FireRatePer1000Gold()
	{
		return TotalAmountFromBonusType(BonusType.goldToFireRate);
	}

	public static float DamagePer1000Gold()
	{
		return TotalAmountFromBonusType(BonusType.goldToDamage);
	}

	public static float RegenPer1000Gold()
	{
		return TotalAmountFromBonusType(BonusType.goldToRegen);
	}

	public static float ArmorPer1000Gold()
	{
		return TotalAmountFromBonusType(BonusType.goldToArmor);
	}

	public static float HolyDamagePer1000Gold()
	{
		return TotalAmountFromBonusType(BonusType.goldToHolyDamage);
	}

	public static bool FireRateGemBuff()
	{
		return TotalAmountFromBonusType(BonusType.fireRateGemBuff) > 0f;
	}

	public static bool DamageGemBuff()
	{
		return TotalAmountFromBonusType(BonusType.damageGemBuff) > 0f;
	}

	public static bool RegenGemBuff()
	{
		return TotalAmountFromBonusType(BonusType.regenGemBuff) > 0f;
	}

	public static bool ArmorGemBuff()
	{
		return TotalAmountFromBonusType(BonusType.armorGemBuff) > 0f;
	}

	public static bool HolyGemBuff()
	{
		return TotalAmountFromBonusType(BonusType.holyGemBuff) > 0f;
	}

	public static int GoldenImpInitialValue()
	{
		return Mathf.FloorToInt(TotalAmountFromBonusType(BonusType.goldenImpInitialCount));
	}

	public static bool BloodlustSizeIsHolyHammerSize()
	{
		return TotalAmountFromBonusType(BonusType.holyHammerSizeIsBloodlustSize) > 0f;
	}

	public static bool RessurectOnce()
	{
		return TotalAmountFromBonusType(BonusType.revive) > 0f;
	}

	public static bool HasHoly()
	{
		if (!HasHolyFervor())
		{
			return HasHolyAttack();
		}
		return true;
	}

	public static bool HasHolyFervor()
	{
		if (!(HolyFervorReloadSpeedMultiplierBonus() > 0f) && !(HolyFervorRegenMultiplierBonus() > 0f) && HolySideCannonsPairAmount() <= 0 && !(HolyDamage() > 0f) && !((float)HolyPierce() > 0f) && !(HolyArmorMultiplier() > 0f) && !(HolyHammerDamage() > 0f) && !(HolyLaserStrikes() > 0f))
		{
			return HolyMovespeedMultiplier() > 0f;
		}
		return true;
	}

	public static bool HasHolyAttack()
	{
		if (!(TotalAmountFromBonusType(BonusType.holyBulletDamage) > 0f) && !(TotalAmountFromBonusType(BonusType.holyHammer) > 0f) && !((float)HolyBashAmount() > 0f))
		{
			return HolyCollapseDamage() > 0f;
		}
		return true;
	}

	public static bool HolyEffectOn()
	{
		return activeHolyFervors.Count > 0;
	}

	public static bool HolyBulletOn()
	{
		return holyBullets > 0;
	}

	public static void StartHoly()
	{
		if (holyCharges < 1)
		{
			Debug.LogError("Should not try to start fervor when player has no charges");
			return;
		}
		holyCharges--;
		if (!Data.saveFile.holyCooldownTutorial)
		{
			Data.saveFile.holyCooldownTutorial = true;
			MessageUI.I.DisplayTutorialElement(2f, 0);
		}
		if (holyCooldownT <= 0f)
		{
			holyCooldownT = HolyCooldown();
		}
		if (HasHolyFervor())
		{
			activeHolyFervors.Add(HolyFervorDuration());
		}
		if (HolyBulletDamage() > 0f)
		{
			holyBullets++;
			if ((bool)CameraMovement.I)
			{
				CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_holyBullet, R.graphic.shakeDuration_holyBullet);
			}
			if (Burst() > 0)
			{
				PlayerWeapon.I.burstingCount = 0;
			}
			Analytics.CheckBigDamageFromOneBullet((int)HolyBulletDamage());
		}
		if ((float)HolyBashAmount() > 0f)
		{
			PlayerEffects.I.HolyBash();
		}
		if (HolyCollapseDamage() > 0f)
		{
			LevelManager.I.HolyCollapse();
		}
		CalculateTotalAmounts();
		if (HolySideCannonsPairAmount() > 0)
		{
			PlayerWeapon.I.RefreshSideCannons();
		}
		PlayerWeapon.I.reloadT = ReloadTime();
	}

	public static void SpendHolyBullet()
	{
		holyBullets--;
	}

	public static void GainHP(float amount)
	{
		Data.saveFile.currentGameSave.hp += amount;
		if (Data.saveFile.currentGameSave.hp > MaxHP())
		{
			Data.saveFile.currentGameSave.hp = MaxHP();
		}
	}

	public static void RegenUpdate()
	{
		GainHP(Regen() * Time.deltaTime);
	}

	public static void HolyCooldownUpdate()
	{
		holyCooldownT -= Time.deltaTime;
		if (holyCooldownT <= 0f)
		{
			holyCharges++;
			if (holyCharges < MaxHolyCharges())
			{
				holyCooldownT = HolyCooldown();
			}
			else
			{
				holyCooldownT = 0f;
			}
		}
	}

	public static void HolyUpdate()
	{
		for (int num = activeHolyFervors.Count - 1; num >= 0; num--)
		{
			activeHolyFervors[num] -= Time.deltaTime;
			if (activeHolyFervors[num] <= 0f)
			{
				activeHolyFervors.RemoveAt(num);
				CalculateTotalAmounts();
				if (HolySideCannonsPairAmount() > 0)
				{
					PlayerWeapon.I.RefreshSideCannons();
				}
			}
		}
	}

	public static bool BloodlustOn()
	{
		return activeBloodlusts.Count > 0;
	}

	public static bool HasBloodEffect()
	{
		if (!(BloodlustReloadSpeedMultiplierBonus() > 0f) && !(BloodlustRegenMultiplierBonus() > 0f) && BloodlustSideCannonsPairAmount() <= 0 && !HasBloodBile())
		{
			return Bloodbats() > 0;
		}
		return true;
	}

	public static bool HasBloodBullet()
	{
		return false;
	}

	public static bool BloodBulletOn()
	{
		return false;
	}

	public static void TryStartBloodlust()
	{
		if (!HasBloodEffect())
		{
			return;
		}
		SoundManager.PlaySound("Bloodlust");
		if ((float)activeBloodlusts.Count >= BloodlustMaxStacks())
		{
			for (int i = 0; i < activeBloodlusts.Count; i++)
			{
				activeBloodlusts[i] = BloodlustDuration();
			}
		}
		else if (BloodlustReloadSpeedMultiplierBonus() > 0f || BloodlustSideCannonsPairAmount() > 0 || BloodlustRegenMultiplierBonus() > 0f || Bloodbats() > 0)
		{
			activeBloodlusts.Add(BloodlustDuration());
			if (!Data.saveFile.bloodlustDurationTutorial)
			{
				Data.saveFile.bloodlustDurationTutorial = true;
				MessageUI.I.DisplayTutorialElement(0f, 1);
			}
		}
		if (BloodlustSideCannonsPairAmount() > 0)
		{
			PlayerWeapon.I.RefreshSideCannons();
		}
		PlayerDisplay.I.BloodlustAnimation();
		PlayerSounds.I.BloodlustSound();
		PlayerEffects.I.TriggerBile();
		PlayerEffects.I.TriggerBloodbat();
		PlayerWeapon.I.reloadT = ReloadTime();
		Analytics.AddBloodlustUses();
		CalculateTotalAmounts();
	}

	public static void BloodlustUpdate()
	{
		for (int num = activeBloodlusts.Count - 1; num >= 0; num--)
		{
			activeBloodlusts[num] -= Time.deltaTime;
			if (activeBloodlusts[num] <= 0f)
			{
				activeBloodlusts.RemoveAt(num);
				Analytics.BloodlustEnded();
				CalculateTotalAmounts();
				if (BloodlustSideCannonsPairAmount() > 0)
				{
					PlayerWeapon.I.RefreshSideCannons();
				}
			}
		}
	}

	public static void StartEpiphany()
	{
		epiphanyT = R.CurrentLevelConfig().epiphanyDuration * AccelerationInverseMult();
		if (HasHoly() && holyCharges < MaxHolyCharges())
		{
			holyCharges = MaxHolyCharges();
			holyCooldownT = 0f;
		}
	}

	private static void StopEpiphany()
	{
		epiphanyT = 0f;
		MainManager.I.StopEpiphany();
	}

	public static void EpiphanyUpdate()
	{
		if (R.gs.gameMode != GameMode.art)
		{
			epiphanyT -= Time.deltaTime;
			if (epiphanyT < 0f)
			{
				StopEpiphany();
			}
		}
	}

	public static float GainGold(float amount)
	{
		if (amount == 0f)
		{
			return 0f;
		}
		float num = Mathf.FloorToInt(amount * GoldMultiplier());
		if (num < 0f)
		{
			return 0f;
		}
		Data.saveFile.currentGameSave.gold += num;
		Analytics.AddTotalEarnedGolds((int)num);
		Data.saveFile.currentGameSave.totalGold += (int)num;
		ResourcesUI.I.GoldFeedback(num);
		return num;
	}

	public static void SpendMoney(float amount)
	{
		if (amount > Data.saveFile.currentGameSave.gold)
		{
			Debug.LogError("Should not spend more money than what is in player's possession");
		}
		ResourcesUI.I.GoldFeedback(0f - amount);
		Data.saveFile.currentGameSave.gold -= amount;
		Analytics.AddUsedGolds((int)amount);
	}

	public static void OnBossKilled()
	{
		Analytics.AddKilledBoss();
	}

	public static float TakeDamage(float amount, bool ignoreArmor = false, OpponentBehavior sourceOpponent = null)
	{
		if (dead)
		{
			return 0f;
		}
		if ((bool)MainManager.I && MainManager.I.fastForward)
		{
			return 0f;
		}
		if (invincible)
		{
			return amount;
		}
		float num = amount;
		float num2 = amount;
		if (!ignoreArmor && Armor() > 0f)
		{
			HealthUI.I.ArmorFeedback();
			if (DamoclesSwords() > 0)
			{
				if (num2 > Armor())
				{
					PlayerEffects.I.AddDamoclesDamage(Armor() * DamoclesMultiplier());
				}
				else
				{
					PlayerEffects.I.AddDamoclesDamage(num2 * DamoclesMultiplier());
				}
			}
			num2 -= Armor();
			if (num2 <= 0f)
			{
				Analytics.AddFullyAbsorbedDamage((int)amount);
				return num;
			}
		}
		Data.saveFile.currentGameSave.hp -= num2;
		if (Data.saveFile.currentGameSave.hp < 0f)
		{
			num += Data.saveFile.currentGameSave.hp;
			Data.saveFile.currentGameSave.hp = 0f;
		}
		if ((bool)MainManager.I)
		{
			if (RevengeRange() > 0f)
			{
				PlayerEffects.I.TriggerRevenge(num2);
			}
			if (AvengeRange() > 0f)
			{
				PlayerEffects.I.TriggerAvenge(num2, sourceOpponent);
			}
			Analytics.AddMeleeDamage((int)num);
		}
		Color color = Color.red;
		if (sourceOpponent != null)
		{
			color = sourceOpponent.health.hpTM.color;
		}
		HealthUI.I.HPFeedback(num2, color, positive: false);
		if (!CatacombsManager.I)
		{
			CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_damage, R.graphic.shakeDuration_damage);
		}
		CheckDeath();
		return num;
	}

	private static void CheckDeath()
	{
		if (!dead && Data.saveFile.currentGameSave.hp <= 0f)
		{
			if (RessurectOnce())
			{
				PlayerEffects.I.Revive();
			}
			else
			{
				Die();
			}
		}
	}

	public static void Die()
	{
		dead = true;
		PlayerMovement.I.gameObject.SetActive(value: false);
		MainManager.I.Defeat();
	}

	public static void AddDamageFromZoneUpdate(float damagePerSecond, DamageType type = DamageType.fire)
	{
		damageZoneDamage += damagePerSecond;
		lastDamageZoneType = type;
	}

	public static void DamageZoneUpdate()
	{
		if (damageZoneDamage <= 0f || CantTakeDamageZone())
		{
			damageZoneT = 0f;
			return;
		}
		damageZoneT += Time.deltaTime;
		if (damageZoneT >= 0.25f)
		{
			if (lastDamageZoneType == DamageType.plague && PlagueHeals())
			{
				GainHP(damageZoneDamage);
				damageZoneDamage = 0f;
				damageZoneT -= 0.25f;
			}
			else
			{
				TakeDamage(damageZoneDamage, ignoreArmor: true);
				damageZoneDamage = 0f;
				damageZoneT -= 0.25f;
				Analytics.TouchedByKillingZone();
			}
		}
	}
}
