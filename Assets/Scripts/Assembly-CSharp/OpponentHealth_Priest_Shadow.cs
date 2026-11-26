using System.Collections;
using UnityEngine;

public class OpponentHealth_Priest_Shadow : OpponentHealth_Priest
{
	[SerializeField]
	private float shadowDuration;

	private bool wentInShadows;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		wentInShadows = false;
	}

	public override float TakeDamage(float amount, bool contact)
	{
		if (hp <= 0f)
		{
			return 0f;
		}
		if (amount <= 0f)
		{
			return amount;
		}
		hp -= amount;
		if (hp <= 0f && !wentInShadows)
		{
			wentInShadows = true;
			hp = maxHp;
			GoInShadows();
		}
		return amount;
	}

	private void PlayShadowFX()
	{
	}

	private IEnumerator ShadowsCoroutine()
	{
		behavior.untargetable = true;
		GetComponent<PriestItemDisplay>().Hide();
		hpTM.text = "...";
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(shadowDuration);
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		GetComponent<PriestItemDisplay>().ShowDescription();
		RefreshHealthAmountDisplay();
		behavior.untargetable = false;
	}

	private void GoInShadows()
	{
		PlayShadowFX();
		StartCoroutine(ShadowsCoroutine());
	}

	public override void RefreshHealthAmountDisplay()
	{
		if (!behavior.untargetable)
		{
			if (hp < maxHp || behavior.pool.config.alwaysDisplayHP || base.transform.position.z < R.gs.hpMeleeZ || wentInShadows)
			{
				hpTM.text = Mathf.CeilToInt(hp).ToString();
			}
			else
			{
				hpTM.text = "";
			}
		}
	}

	public override void HealthDisplayUpdate()
	{
		if (!behavior.untargetable)
		{
			base.HealthDisplayUpdate();
		}
	}
}
