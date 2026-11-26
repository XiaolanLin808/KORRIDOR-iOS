using UnityEngine;

public class OpponentBehavior_Boss_Split : OpponentBehavior_Boss
{
	[SerializeField]
	private OpponentHealth rightHealth;

	public override void Setup()
	{
		base.Setup();
		rightHealth.Setup(this);
	}

	public override void BehaviorUpdate()
	{
		base.BehaviorUpdate();
		rightHealth.HealthDisplayUpdate();
		rightHealth.EffectUpdate();
	}

	public override void HandleBulletCollision(BulletBehavior bullet, float damage, float delay)
	{
		if (blocksDamage)
		{
			return;
		}
		TryScar(bullet.fromSide ? 1 : 2);
		if (bullet.transform.position.x > 0f)
		{
			if (rightHealth.displayedHP > 0f)
			{
				DamageFeedback(damage, DamageType.bullet, base.transform.position);
				rightHealth.displayedHP -= damage;
				rightHealth.RefreshHealthAmountDisplay();
			}
			if (rightHealth.displayedHP < 0f)
			{
				rightHealth.displayedHP = 0f;
			}
		}
		else
		{
			if (health.displayedHP > 0f)
			{
				DamageFeedback(damage, DamageType.bullet, base.transform.position);
				health.displayedHP -= damage;
				health.RefreshHealthAmountDisplay();
			}
			if (health.displayedHP < 0f)
			{
				health.displayedHP = 0f;
			}
		}
		if (health.displayedHP > 0f)
		{
			shaker.StopAllShakes();
			shaker.Shake(R.player.impactShakeDuration, R.player.impactShakeStrength);
		}
	}

	public override void Die()
	{
		if (rightHealth.displayedHP <= 0f && health.displayedHP <= 0f)
		{
			base.Die();
		}
	}

	public override bool CheckDeath()
	{
		if (rightHealth.displayedHP <= 0f && health.displayedHP <= 0f)
		{
			health.HideHealthTM();
			rightHealth.HideHealthTM();
			Die();
			return true;
		}
		if (health.hp < 0f && rightHealth.hp < 0f)
		{
			if (forceDeathT <= 0f)
			{
				forceDeathT = 1f;
			}
			else
			{
				forceDeathT -= Time.deltaTime;
				if (forceDeathT <= 0f)
				{
					forceDeathT = 0f;
					health.HideHealthTM();
					rightHealth.HideHealthTM();
					Die();
					return true;
				}
			}
		}
		return false;
	}

	public override void HandlePlayerCollision()
	{
		if (!untargetable)
		{
			Analytics.LastDamageToPlayer(pool, (int)(health.hp + rightHealth.hp), this);
			float amount = Player.TakeDamage(health.hp + rightHealth.hp, ignoreArmor: false, this);
			float num = health.TakeDamage(amount, _contact: true);
			health.displayedHP -= num;
			num = rightHealth.TakeDamage(amount, _contact: true);
			rightHealth.displayedHP -= num;
			health.RefreshHealthAmountDisplay();
			CheckDeath();
			rightHealth.RefreshHealthAmountDisplay();
			CheckDeath_RightHealth();
		}
	}

	private bool CheckDeath_RightHealth()
	{
		if (rightHealth.displayedHP <= 0f)
		{
			health.HideHealthTM();
			Die();
			return true;
		}
		return false;
	}

	public override OpponentHealth Health(float pos = 0f)
	{
		if (pos > 0f)
		{
			return rightHealth;
		}
		return health;
	}
}
