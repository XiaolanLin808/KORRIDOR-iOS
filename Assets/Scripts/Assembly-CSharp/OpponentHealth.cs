using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpponentHealth : MonoBehaviour
{
	[HideInInspector]
	public OpponentBehavior behavior;

	[HideInInspector]
	public float maxHp;

	public float hp;

	public float displayedHP;

	private bool healthTMShown;

	public TextMeshPro hpTM;

	[HideInInspector]
	public Color hpColor;

	public int scar;

	public bool consumedScar;

	public List<int> fireStacks;

	private float fireT;

	public List<int> plagueStacks;

	private float plagueT;

	public List<Vector2> echoStacks;

	public int bileStacks;

	private float bileT;

	private bool scarDisplayed;

	private bool fireDisplayed;

	private bool plagueDisplayed;

	private bool bileDisplayed;

	private float dangerT;

	private void Awake()
	{
		hpColor = hpTM.color;
		fireStacks = new List<int>();
		plagueStacks = new List<int>();
		echoStacks = new List<Vector2>();
	}

	public virtual void Setup(OpponentBehavior _behavior)
	{
		behavior = _behavior;
		((Graphic)hpTM).DOFade(0f, 0f);
		healthTMShown = false;
		HideHealthTM();
		SetMaxHP();
		if (R.InTutorial() && behavior.pool.config.type != OpponentType.boss)
		{
			hpTM.text = Mathf.CeilToInt(hp).ToString();
		}
		ResetEffects();
	}

	public void ResetEffects()
	{
		scar = 0;
		fireStacks.Clear();
		fireT = 0f;
		bileStacks = 0;
		bileT = 0f;
		plagueStacks.Clear();
		plagueT = 0f;
		echoStacks.Clear();
		scarDisplayed = false;
		fireDisplayed = false;
		plagueDisplayed = false;
	}

	public virtual void SetMaxHP()
	{
		hp = behavior.pool.config.baseHpPerStage[Data.saveFile.currentGameSave.currentStage + MainManager.I.endlessLevel] + (behavior.pool.config.hpPerSegment + behavior.pool.config.hpPerSegmentPerStage * (Data.saveFile.currentGameSave.currentStage + MainManager.I.endlessLevel)) * LevelManager.I.segmentCount;
		maxHp = hp;
		displayedHP = hp;
		RefreshHealthAmountDisplay();
	}

	public virtual float TakeDamage(float _amount, bool _contact)
	{
		if (hp <= 0f)
		{
			return 0f;
		}
		if (_amount <= 0f)
		{
			return _amount;
		}
		hp -= _amount;
		if (hp < 0.5f)
		{
			hp = 0f;
		}
		return _amount;
	}

	public virtual void ExtraDamageEffect()
	{
		if (Player.ExecuteThreshold() > 0f && hp > 0f && hp <= maxHp * Player.ExecuteThreshold())
		{
			behavior.HandleNonBulletDamage(DamageType.damocles, hp);
		}
	}

	public virtual void EffectUpdate()
	{
		if (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss && MainManager.I.gameState != GameState.pause)
		{
			return;
		}
		if (!scarDisplayed && scar > 0)
		{
			FX_PersistentEffect_Scar fX_PersistentEffect_Scar = FXManager.PlayParentedFX("PersistentEffect_Scar", base.transform.position, base.transform) as FX_PersistentEffect_Scar;
			if (behavior.pool.config.size > 1)
			{
				if (behavior.pool.config.size > 2)
				{
					fX_PersistentEffect_Scar.transform.localScale = Vector3.one * 3f;
				}
				else
				{
					fX_PersistentEffect_Scar.transform.localScale = Vector3.one * 2f;
				}
			}
			else
			{
				fX_PersistentEffect_Scar.transform.localScale = Vector3.one;
			}
			fX_PersistentEffect_Scar.trackedHealth = this;
			behavior.persistentEffects.Add(fX_PersistentEffect_Scar);
			scarDisplayed = true;
		}
		if (fireStacks.Count > 0)
		{
			FireUpdate();
			if (!fireDisplayed)
			{
				behavior.persistentEffects.Add(FXManager.PlayParentedFX("PersistentEffect_Fire", base.transform.position, base.transform) as FX_PersistentEffect);
				behavior.persistentEffects[behavior.persistentEffects.Count - 1].transform.localScale = Vector3.one * (1f + ((float)behavior.CurrentSize() - 1f) / 2f);
				fireDisplayed = true;
			}
		}
		else if (fireDisplayed)
		{
			for (int num = behavior.persistentEffects.Count - 1; num >= 0; num--)
			{
				if (behavior.persistentEffects[num].damageType == DamageType.fire)
				{
					behavior.persistentEffects[num].Repool();
					behavior.persistentEffects.RemoveAt(num);
				}
				fireDisplayed = false;
			}
		}
		if (bileStacks > 0)
		{
			BileUpdate();
			if (!bileDisplayed)
			{
				behavior.persistentEffects.Add(FXManager.PlayParentedFX("PersistentEffect_Bile", base.transform.position, base.transform) as FX_PersistentEffect);
				behavior.persistentEffects[behavior.persistentEffects.Count - 1].transform.localScale = Vector3.one * (1f + ((float)behavior.CurrentSize() - 1f) / 2f);
				bileDisplayed = true;
			}
		}
		if (plagueStacks.Count > 0)
		{
			PlagueUpdate();
			if (!plagueDisplayed)
			{
				behavior.persistentEffects.Add(FXManager.PlayParentedFX("PersistentEffect_Plague", base.transform.position, base.transform) as FX_PersistentEffect);
				behavior.persistentEffects[behavior.persistentEffects.Count - 1].transform.localScale = Vector3.one * (1f + ((float)behavior.CurrentSize() - 1f) / 2f);
				plagueDisplayed = true;
			}
		}
		else if (plagueDisplayed)
		{
			for (int num2 = behavior.persistentEffects.Count - 1; num2 >= 0; num2--)
			{
				if (behavior.persistentEffects[num2].damageType == DamageType.plague)
				{
					behavior.persistentEffects[num2].Repool();
					behavior.persistentEffects.RemoveAt(num2);
				}
				plagueDisplayed = false;
			}
		}
		if (echoStacks.Count > 0)
		{
			EchoUpdate();
		}
	}

	private void EchoUpdate()
	{
		float num = 0f;
		for (int num2 = echoStacks.Count - 1; num2 >= 0; num2--)
		{
			Vector2 value = echoStacks[num2];
			value.x -= Time.deltaTime * Player.EchoSpeedMultiplier();
			if (value.x <= 0f)
			{
				num += value.y;
				echoStacks.RemoveAt(num2);
			}
			else
			{
				echoStacks[num2] = value;
			}
		}
		if (num > 0f)
		{
			SoundManager.PlaySoundAtPosition("Impact_Echo", base.transform.position);
			FXManager.PlayParentedFX("EchoImpact", base.transform.position, base.transform);
			behavior.HandleNonBulletDamage(DamageType.echo, num);
		}
	}

	private void FireUpdate()
	{
		if (Player.FireCombusts())
		{
			int num = 0;
			for (int i = 0; i < fireStacks.Count; i++)
			{
				num += Mathf.RoundToInt(Player.FireDamage() * (float)fireStacks[i] * Player.DamageMultiplier());
			}
			if ((float)num >= hp)
			{
				SoundManager.PlaySoundAtPosition("FireCombustion", base.transform.position);
				behavior.HandleNonBulletDamage(DamageType.fire, num);
				return;
			}
		}
		fireT += Time.deltaTime;
		float num2 = 0.4375f;
		if (Player.epiphanyT > 0f || MainManager.I.bossT > 0f)
		{
			num2 /= 2f;
		}
		if (!(fireT >= num2))
		{
			return;
		}
		fireT -= num2;
		float num3 = 0f;
		for (int num4 = fireStacks.Count - 1; num4 >= 0; num4--)
		{
			if (Player.FireDamage() <= 0f)
			{
				num3++;
			}
			num3 += Player.FireDamage();
			fireStacks[num4]--;
			if (fireStacks[num4] <= 0)
			{
				fireStacks.RemoveAt(num4);
			}
		}
		behavior.HandleNonBulletDamage(DamageType.fire, num3 * Player.DamageMultiplier());
	}

	private void PlagueUpdate()
	{
		plagueT += Time.deltaTime;
		float num = 0.875f;
		if (Player.epiphanyT > 0f || MainManager.I.bossT > 0f)
		{
			num /= 2f;
		}
		if (!(plagueT >= num))
		{
			return;
		}
		plagueT -= num;
		float num2 = 0f;
		for (int num3 = plagueStacks.Count - 1; num3 >= 0; num3--)
		{
			if (Player.PlagueDamage() <= 0f)
			{
				num2++;
			}
			num2 += Player.PlagueDamage();
			plagueStacks[num3]--;
			if (plagueStacks[num3] <= 0)
			{
				plagueStacks.RemoveAt(num3);
			}
		}
		behavior.HandleNonBulletDamage(DamageType.plague, num2 * Player.DamageMultiplier());
	}

	private void BileUpdate()
	{
		bileT += Time.deltaTime;
		float num = 0.875f;
		if (Player.epiphanyT > 0f || MainManager.I.bossT > 0f)
		{
			num /= 2f;
		}
		if (bileT >= num)
		{
			bileT -= num;
			behavior.HandleNonBulletDamage(DamageType.bile, (float)bileStacks * Player.BloodBileDamage() * Player.DamageMultiplier());
		}
	}

	public virtual void RefreshHealthAmountDisplay()
	{
		if (((displayedHP < maxHp || behavior.pool.config.alwaysDisplayHP || base.transform.position.z < R.gs.hpMeleeZ) && !MainManager.I.altarRaised) || MainManager.I.tutorialAcceleration < 1f)
		{
			hpTM.text = Mathf.CeilToInt(displayedHP).ToString();
		}
		else
		{
			hpTM.text = "";
		}
	}

	public void ForceHealthDisplay()
	{
		hpTM.font = R.graphic.font_health;
		hpTM.color = hpColor;
	}

	public void HideHealthTM()
	{
		hpTM.gameObject.SetActive(value: false);
	}

	public virtual void HealthDisplayUpdate()
	{
		if (hp <= 0f)
		{
			return;
		}
		if (displayedHP <= Player.Armor() && Player.Armor() > 0f && !behavior.buffed)
		{
			hpTM.font = R.graphic.font_health_armorkillable;
			hpTM.color = Color.gray;
		}
		else if (base.transform.position.z < R.gs.hpMeleeZ && displayedHP >= Data.saveFile.currentGameSave.hp + Player.Armor())
		{
			if (hpTM.font != R.graphic.font_danger)
			{
				hpTM.font = R.graphic.font_danger;
				hpTM.color = Color.red;
			}
			dangerT -= Time.deltaTime;
			if (dangerT <= 0f)
			{
				dangerT += 0.66f;
				hpTM.color = Color.white;
				hpTM.DOColor(Color.red, 0.33f);
			}
		}
		else if (behavior.buffed)
		{
			hpTM.font = R.graphic.font_health;
			hpTM.color = R.graphic.moneyColor;
		}
		else
		{
			hpTM.font = R.graphic.font_health;
			hpTM.color = hpColor;
		}
		if (base.transform.position.z < R.gs.hpMeleeZ)
		{
			RefreshHealthAmountDisplay();
		}
		if (!healthTMShown && (base.transform.position.z < R.gs.fadeInfoZ || displayedHP < maxHp))
		{
			ShowHealthTM();
		}
	}

	public virtual void ShowHealthTM()
	{
		hpTM.gameObject.SetActive(value: true);
		healthTMShown = true;
		((Graphic)hpTM).DOFade(1f, R.gs.fadeInfoSpeed);
	}

	public void CowerLeft()
	{
		hpTM.transform.DOLocalMoveX(-1.25f, 0.2f);
	}

	public void CowerRight()
	{
		hpTM.transform.DOLocalMoveX(1.25f, 0.2f);
	}

	public void CowerCenter()
	{
		hpTM.transform.DOLocalMoveX(0f, 0.2f);
	}
}
