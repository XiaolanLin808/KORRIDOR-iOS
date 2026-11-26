using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffects : MonoBehaviour
{
	public static PlayerEffects I;

	public List<DamoclesSword> damoclesSwords = new List<DamoclesSword>();

	[SerializeField]
	private GameObject damoclesTemplate;

	public List<Bloodbat> bloodbats = new List<Bloodbat>();

	[SerializeField]
	private GameObject bloodbatTemplate;

	private Queue<Bloodbat> bloodbatQueue = new Queue<Bloodbat>();

	public float ondeTime;

	private float hammerT;

	public bool reviveHolyHammer;

	private float divineShieldT;

	private bool comingBack;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		damoclesSwords = new List<DamoclesSword>();
		bloodbats = new List<Bloodbat>();
		bloodbatQueue = new Queue<Bloodbat>();
	}

	public void EffectsUpdate()
	{
		if (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss)
		{
			if (MainManager.I.gameState == GameState.win || MainManager.I.gameState == GameState.choosePermanentRune)
			{
				for (int i = 0; i < damoclesSwords.Count; i++)
				{
					damoclesSwords[i].gameObject.SetActive(value: false);
				}
			}
		}
		else
		{
			Player.DamageZoneUpdate();
			ondeTime += Time.deltaTime * Player.OndeSpeedMultiplier();
			EpiphanyUpdate();
			LifestealUpdate();
			HolyUpdate();
			HolyHammerUpdate();
			DamoclesUpdate();
			BloodbatUpdate();
			DivineShieldUpdate();
		}
	}

	private void EpiphanyUpdate()
	{
		if (Player.epiphanyT > 0f)
		{
			Player.EpiphanyUpdate();
		}
	}

	private void LifestealUpdate()
	{
		Player.LifestealUpdate();
	}

	private void HolyHammerUpdate()
	{
		if (!Player.HasHoly() || Player.HolyHammerDamage() <= 0f)
		{
			return;
		}
		if (!Player.HolyEffectOn())
		{
			hammerT = 0f;
			return;
		}
		hammerT -= Time.deltaTime;
		if (hammerT <= 0f)
		{
			SoundManager.PlaySound("Impact_HolyHammer");
			hammerT++;
			for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
			{
				OpponentBehavior opponentBehavior = OpponentsManager.I.activeOpponents[i];
				if (Player.ShadowDamageMultiplier() > 0f && opponentBehavior.InHolyHammerRange(shadow: true))
				{
					opponentBehavior.shadowHammerDamageSuffered = 0f;
				}
				if (!(opponentBehavior.transform.position.z > 3f + Player.HolyHammerSize()) && opponentBehavior.InHolyHammerRange())
				{
					opponentBehavior.holyHammerDamageSuffered = 0f;
				}
			}
		}
		DealHolyHammerDamage();
	}

	private void DealHolyHammerDamage()
	{
		for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.activeOpponents[i];
			if (Player.ShadowDamageMultiplier() > 0f)
			{
				if (opponentBehavior.shadowHammerDamageSuffered >= Player.HolyHammerDamage() * Player.ShadowDamageMultiplier())
				{
					continue;
				}
				if (opponentBehavior.InHolyHammerRange(shadow: true))
				{
					opponentBehavior.shadowHammerDamageSuffered += Player.HolyHammerDamage() * Player.ShadowDamageMultiplier();
					opponentBehavior.HandleNonBulletDamage(DamageType.shadow, Player.HolyHammerDamage() * Player.ShadowDamageMultiplier());
				}
			}
			if (!(opponentBehavior.holyHammerDamageSuffered >= Player.HolyHammerDamage()) && !(opponentBehavior.transform.position.z > 3f + Player.HolyHammerSize()) && opponentBehavior.InHolyHammerRange())
			{
				opponentBehavior.holyHammerDamageSuffered += Player.HolyHammerDamage();
				opponentBehavior.HandleNonBulletDamage(DamageType.holyHammer, Player.HolyHammerDamage());
			}
		}
	}

	public void Revive()
	{
		SoundManager.PlaySound("BreakRosary");
		PlayerMovement.I.stun = 0f;
		Player.TryLooseItem("trinket_revive", 1);
		Player.GainHP(Player.MaxHP());
		Player.invincible = true;
		divineShieldT = Player.HolyFervorDuration();
		StartCoroutine(ReviveHolyHammerCoroutine());
		if (Player.holyCharges < 1)
		{
			Player.holyCharges = 1;
		}
		Player.StartHoly();
		Player.TryStartBloodlust();
	}

	private IEnumerator ReviveHolyHammerCoroutine()
	{
		reviveHolyHammer = true;
		yield return new WaitForSeconds(Player.HolyFervorDuration());
		reviveHolyHammer = false;
	}

	public void SingleHolyBash()
	{
		for (int i = 0; i < OpponentsManager.I.validOpponentsForBullets.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[i];
			if (opponentBehavior.transform.position.z > R.player.holyBashRange)
			{
				continue;
			}
			if (Player.ShadowDamageMultiplier() > 0f)
			{
				bool flag = true;
				if (Mathf.Abs(opponentBehavior.transform.position.x - ShadowDisplay.I.shadow.transform.position.x) > R.player.holyBashWidth + (float)opponentBehavior.pool.config.size / 2f * R.SpawnSlotSize())
				{
					if (Player.WiderHolyBash())
					{
						if (opponentBehavior.transform.position.z > R.player.holyBashRange - 3.5f)
						{
							flag = false;
						}
						if (opponentBehavior.transform.position.z < R.player.holyBashRange - 7.5f)
						{
							flag = false;
						}
						if (Mathf.Abs(opponentBehavior.transform.position.x - ShadowDisplay.I.shadow.transform.position.x) > R.player.holyBashWidth * 3f + (float)opponentBehavior.pool.config.size / 2f * R.SpawnSlotSize())
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					opponentBehavior.HandleNonBulletDamage(DamageType.shadow, Player.HolyBashDamage() * Player.ShadowDamageMultiplier());
				}
			}
			if (!(Mathf.Abs(opponentBehavior.transform.position.x - PlayerMovement.I.transform.position.x) > R.player.holyBashWidth + (float)opponentBehavior.pool.config.size / 2f * R.SpawnSlotSize()) || (Player.WiderHolyBash() && !(opponentBehavior.transform.position.z > R.player.holyBashRange - 3.5f) && !(opponentBehavior.transform.position.z < R.player.holyBashRange - 7.5f) && !(Mathf.Abs(opponentBehavior.transform.position.x - PlayerMovement.I.transform.position.x) > R.player.holyBashWidth * 3f + (float)opponentBehavior.pool.config.size / 2f * R.SpawnSlotSize())))
			{
				opponentBehavior.HandleNonBulletDamage(DamageType.holyBash, Player.HolyBashDamage());
			}
		}
		PlayerDisplay.I.HolyBash();
	}

	public void HolyBash()
	{
		StartCoroutine(HolyBashCoroutine());
	}

	private IEnumerator HolyBashCoroutine()
	{
		for (int i = 0; i < Player.HolyBashAmount(); i++)
		{
			SingleHolyBash();
			SoundManager.PlaySound("HolyOverlay_Bash");
			yield return new WaitForSeconds(R.player.holyBashDelay);
		}
	}

	private void HolyUpdate()
	{
		if (Player.HasHoly())
		{
			if (In.ToggleAutoFervorPressed())
			{
				Player.autoHoly = !Player.autoHoly;
			}
			if (Player.holyCooldownT > 0f)
			{
				Player.HolyCooldownUpdate();
			}
			if (Player.HolyEffectOn())
			{
				Player.HolyUpdate();
			}
			else if (!MainManager.I.altarRaised && Player.holyCharges >= 1 && !PlayerWeapon.I.preventShooting && (Player.autoHoly || In.HolyPressed()))
			{
				Player.StartHoly();
				PlayerSounds.I.HolyEffectSound();
			}
		}
	}

	public void TriggerDivineShield()
	{
		Player.invincible = true;
		divineShieldT = 1f;
	}

	private void DivineShieldUpdate()
	{
		if (!(divineShieldT <= 0f))
		{
			divineShieldT -= Time.deltaTime;
			if (divineShieldT <= 0f)
			{
				Player.invincible = false;
				divineShieldT = 0f;
			}
		}
	}

	public void TriggerRevenge(float hpLoss)
	{
		List<OpponentBehavior> list = OpponentsManager.I.OpponentsInRevengeRange();
		if (list != null && list.Count >= 1)
		{
			float damage = hpLoss * Player.RevengeMultiplier();
			PlayerSounds.I.RevengeSound();
			PlayerAnimation.I.Revenge();
			for (int i = 0; i < list.Count; i++)
			{
				list[i].HandleNonBulletDamage(DamageType.revenge, damage);
				FXManager.PlayParentedFX("Revenge", list[i].transform.position, list[i].transform);
			}
		}
	}

	public void TriggerAvenge(float hpLoss, OpponentBehavior source)
	{
		OpponentBehavior opponentBehavior = OpponentsManager.I.BestAvengeOpponent(source);
		if (!(opponentBehavior == null))
		{
			PlayerAnimation.I.Revenge();
			PlayerSounds.I.RevengeSound();
			FXManager.PlayParentedFX("Avenge", opponentBehavior.transform.position, opponentBehavior.transform);
			opponentBehavior.HandleNonBulletDamage(DamageType.revenge, hpLoss * Player.RevengeMultiplier());
		}
	}

	public void TriggerBile()
	{
		if (Player.HasBloodBile())
		{
			FX fX = FXManager.PlayFX("BloodBile", base.transform.position);
			fX.count = Player.BloodBileDuration();
			if (Player.BloodlustSizeIsHolyHammerSize())
			{
				float num = Player.HolyHammerSize() / 3.2f;
				fX.transform.localScale = Vector3.one * num;
				(fX as DamageZone).size = Player.HolyHammerSize();
			}
		}
	}

	public void StrikeDamoclesImmediatly()
	{
		for (int i = 0; i < damoclesSwords.Count; i++)
		{
			damoclesSwords[i].Strike();
		}
	}

	public void AddDamoclesDamage(float damage)
	{
		if (!(damage <= 0f))
		{
			for (int i = 0; i < damoclesSwords.Count; i++)
			{
				damoclesSwords[i].StackDamage(damage);
			}
		}
	}

	private void DamoclesUpdate()
	{
		if (Player.DamoclesMultiplier() <= 0f)
		{
			return;
		}
		for (int i = damoclesSwords.Count; i < Player.DamoclesSwords(); i++)
		{
			if (damoclesSwords.Count <= i)
			{
				damoclesSwords.Add(Object.Instantiate(damoclesTemplate, null).GetComponent<DamoclesSword>());
			}
		}
		for (int j = 0; j < damoclesSwords.Count; j++)
		{
			damoclesSwords[j].gameObject.SetActive(value: true);
			if (damoclesSwords[j].currentOpponent == null)
			{
				OpponentBehavior opponentBehavior = OpponentsManager.I.BestDamoclesOpponent();
				if (opponentBehavior == null)
				{
					damoclesSwords[j].gameObject.SetActive(value: false);
					continue;
				}
				damoclesSwords[j].SetOpponent(opponentBehavior);
			}
			if (damoclesSwords[j].currentOpponent != null)
			{
				if (damoclesSwords[j].currentOpponent.dead)
				{
					damoclesSwords[j].RemoveOpponent();
					continue;
				}
				if (damoclesSwords[j].currentOpponent.deathSequencePlaying)
				{
					damoclesSwords[j].RemoveOpponent();
					continue;
				}
				if (damoclesSwords[j].currentOpponent.transform.position.x > 7f)
				{
					damoclesSwords[j].RemoveOpponent();
					continue;
				}
				if (damoclesSwords[j].currentOpponent.transform.position.z < 0f)
				{
					damoclesSwords[j].RemoveOpponent();
					continue;
				}
				damoclesSwords[j].transform.position = damoclesSwords[j].currentOpponent.transform.position;
				if (damoclesSwords[j].currentOpponent.pool.config.type == OpponentType.boss)
				{
					damoclesSwords[j].transform.position += new Vector3(0f, 1f, -2f);
					if (damoclesSwords[j].Ready() || Vector3.Distance(damoclesSwords[j].currentOpponent.transform.position, PlayerMovement.I.transform.position) < 8f)
					{
						damoclesSwords[j].Strike();
					}
				}
				if (damoclesSwords[j].Ready() || damoclesSwords[j].currentOpponent.InBloodlustRange())
				{
					damoclesSwords[j].Strike();
				}
				if (damoclesSwords[j].transform.position.z < 1f)
				{
					damoclesSwords[j].Strike();
				}
			}
			else
			{
				damoclesSwords[j].gameObject.SetActive(value: false);
			}
		}
	}

	public void TriggerBloodbat()
	{
		if (Player.Bloodbats() < 1)
		{
			return;
		}
		for (int i = 0; i < Player.Bloodbats(); i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.BestBatOpponent();
			if (!(opponentBehavior == null))
			{
				opponentBehavior.hasBloodBat = true;
				DepoolBat().SetOpponent(opponentBehavior);
				continue;
			}
			break;
		}
	}

	private void BloodbatUpdate()
	{
		if (Player.Bloodbats() < 1)
		{
			return;
		}
		if (Player.BloodlustOn())
		{
			for (int i = 0; i < bloodbats.Count; i++)
			{
				bloodbats[i].BiteUpdate();
			}
		}
		else if (!comingBack && bloodbats.Count > 0)
		{
			BloodBatsComeBack();
		}
	}

	private void BloodBatsComeBack()
	{
		StartCoroutine(BloodBatsComeBackCoroutine());
	}

	private IEnumerator BloodBatsComeBackCoroutine()
	{
		comingBack = true;
		float totalHeal = 0f;
		for (int i = 0; i < bloodbats.Count; i++)
		{
			bloodbats[i].ComeBack();
			totalHeal += bloodbats[i].heal;
		}
		SoundManager.PlaySound("BloodbatsFlyBack");
		yield return new WaitForSeconds(0.33f);
		SoundManager.PlaySound("BloodbatsHeal");
		Analytics.CheckBloodbatDrainedHealth(Mathf.RoundToInt(totalHeal));
		Player.GainHP(totalHeal);
		PlayerDisplay.I.BatHeal();
		comingBack = false;
	}

	public Bloodbat DepoolBat()
	{
		if (bloodbatQueue.Count < 1)
		{
			FillBloodbatQueue();
		}
		Bloodbat bloodbat = bloodbatQueue.Dequeue();
		bloodbat.gameObject.SetActive(value: true);
		bloodbats.Add(bloodbat);
		return bloodbat;
	}

	public void PoolBat(Bloodbat bat)
	{
		if (bloodbats.Contains(bat))
		{
			bloodbats.Remove(bat);
		}
		bat.gameObject.SetActive(value: false);
		bloodbatQueue.Enqueue(bat);
	}

	private void FillBloodbatQueue()
	{
		for (int i = 0; i < 10; i++)
		{
			Bloodbat component = Object.Instantiate(bloodbatTemplate, base.transform).GetComponent<Bloodbat>();
			PoolBat(component);
		}
	}
}
