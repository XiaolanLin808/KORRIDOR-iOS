using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OpponentHealth_Shield : OpponentHealth
{
	public GameObject shieldParent;

	[SerializeField]
	private TextMeshPro tm_shield;

	[SerializeField]
	private int[] shieldHPPerStage;

	[SerializeField]
	private float shieldRespawnDelay;

	private float t;

	public int currentShieldHP;

	public bool shieldBroke;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		shieldParent.SetActive(value: true);
		currentShieldHP = shieldHPPerStage[Data.saveFile.currentGameSave.currentStage];
		tm_shield.text = currentShieldHP.ToString();
		((Graphic)tm_shield).DOFade(0f, 0f);
		_behavior.absorbsBullet = true;
	}

	public override float TakeDamage(float _amount, bool _contact)
	{
		if (_contact)
		{
			return base.TakeDamage(_amount, _contact);
		}
		if (currentShieldHP > 0)
		{
			currentShieldHP--;
			if (currentShieldHP <= 0)
			{
				t = shieldRespawnDelay;
			}
			TryBreakShield();
			return 0f;
		}
		TryBreakShield();
		return base.TakeDamage(_amount, _contact);
	}

	public void TryBreakShield()
	{
		if (!shieldBroke && currentShieldHP <= 0)
		{
			behavior.absorbsBullet = false;
			shieldBroke = true;
			SoundManager.PlaySound("ShieldBreak");
			behavior.animation.anim.SetTrigger("looseShield");
			shieldParent.SetActive(value: false);
		}
	}

	public override void RefreshHealthAmountDisplay()
	{
		base.RefreshHealthAmountDisplay();
		if (currentShieldHP <= 0 || MainManager.I.altarRaised)
		{
			shieldParent.SetActive(value: false);
			return;
		}
		shieldParent.SetActive(value: true);
		tm_shield.text = currentShieldHP.ToString();
	}

	public override void ShowHealthTM()
	{
		base.ShowHealthTM();
		((Graphic)tm_shield).DOFade(1f, R.gs.fadeInfoSpeed);
	}
}
