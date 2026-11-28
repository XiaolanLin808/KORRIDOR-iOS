using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class BulletBehavior : MonoBehaviour
{
	public MeshRenderer mr;

	public float speed;

	public float damage;

	public int pierce;

	public PlayerCannon cannon;

	[SerializeField]
	private Transform scaleParent;

	public bool fromSide;

	public int scar;

	public bool holy;

	public bool silver;

	public bool shadow;

	private float size;

	public int handledOpponentsCount;

	public List<OpponentBehavior> hitOpponents;

	[HideInInspector]
	public VisualEffect aura;

	private bool hitOnce;

	private float auraReduction;

	private float auraDistance;

	private Color color;

	private bool left;

	public BulletTrajectory trajectory;

	public Vector2 projectedPos;

	public int id = -1;

	private void Awake()
	{
		hitOpponents = new List<OpponentBehavior>();
	}

	public void Setup(bool _fromSide, bool _shadow = false)
	{
		if (id == -1)
		{
			id = PlayerWeapon.I.bulletIds;
			PlayerWeapon.I.bulletIds++;
		}
		speed = Player.BulletSpeed();
		damage = Player.Damage();
		shadow = _shadow;
		pierce = 1 + Player.Pierce();
		handledOpponentsCount = 0;
		hitOpponents.Clear();
		hitOnce = false;
		color = R.graphic.bulletColor_normal;
		bool flag = false;
		bool flag2 = false;
		if (Player.ScarDamage() > 0f)
		{
			flag = true;
			color = R.graphic.bulletColor_scar;
		}
		if (Player.FireDamage() > 0f)
		{
			flag2 = true;
			color = R.graphic.bulletColor_fire;
		}
		if (Player.PlagueDamage() > 0f)
		{
			if (flag)
			{
				if (flag2)
				{
					color = R.graphic.bulletColor_firePlagueScar;
				}
				else
				{
					color = R.graphic.bulletColor_plagueScar;
				}
			}
			else if (flag2)
			{
				color = R.graphic.bulletColor_firePlague;
			}
			else
			{
				color = R.graphic.bulletColor_plague;
			}
		}
		else if (flag && flag2)
		{
			color = R.graphic.bulletColor_fireScar;
		}
		size = Player.BulletSize();
		float num = 0f;
		float bulletSizeDamageMultiplier = R.player.bulletSizeDamageMultiplier;
		if (damage < 50f)
		{
			size += damage * bulletSizeDamageMultiplier;
		}
		else
		{
			size += 50f * bulletSizeDamageMultiplier + (damage - 50f) * (bulletSizeDamageMultiplier / 10f);
		}
		if ((bool)aura)
		{
			if (Player.Aura() > 0f)
			{
				aura.transform.localScale = Vector3.one * (1f + Player.AuraMultiplier()) * 0.5f;
				size = (1f + Player.AuraMultiplier()) * 0.5f;
			}
			else
			{
				aura.transform.localScale = Vector3.zero;
			}
		}
		fromSide = _fromSide;
		if (fromSide)
		{
			bulletSizeDamageMultiplier *= 0.5f;
			damage = Player.SideCannonDamage();
			pierce = 1 + Player.SideCannonPierce();
			projectedPos = BulletManager.I.FindProjectedPosition(base.transform.position.x, base.transform.eulerAngles.y).projectedPosition;
			left = projectedPos.x < base.transform.position.x;
		}
		else
		{
			projectedPos = Vector2.zero;
		}
		trajectory = BulletManager.I.FindTrajectory(new Vector2(base.transform.position.x, base.transform.position.z), fromSide, projectedPos, size);
		scar = ((Player.ScarDamage() > 0f) ? (_fromSide ? 1 : 2) : 0);
		holy = false;
		silver = false;
		if (PlayerWeapon.I.silverBullet)
		{
			color = R.graphic.bulletColor_silver;
			if (fromSide)
			{
				damage += Player.SideCannonSilverBulletDamage();
				pierce += Player.SideCannonSilverBulletPierce();
			}
			else
			{
				damage += Player.SilverBulletDamage();
				pierce += Player.SilverBulletPierce();
			}
			size += R.player.silverBulletSizeBonus;
			num += 0.42f;
			silver = true;
			if (PlayerWeapon.I.megaSilverBullet)
			{
				if (fromSide)
				{
					damage += Player.SideCannonSilverBulletDamage();
					pierce += Player.SideCannonSilverBulletPierce();
				}
				else
				{
					damage += Player.SilverBulletDamage();
					pierce += Player.SilverBulletPierce();
				}
				size += R.player.silverBulletSizeBonus;
				num += 0.42f;
			}
		}
		if (PlayerWeapon.I.holyBullet)
		{
			color = Color.white;
			pierce += 2;
			size += R.player.holyBulletSizeBonus;
			num += 1.3f;
			if (fromSide)
			{
				damage += Player.SideCannonHolyBulletDamage();
				pierce += Player.SideCannonHolyBulletPierce();
			}
			else
			{
				damage += Player.HolyBulletDamage();
				pierce += Player.HolyBulletPierce();
			}
			holy = true;
		}
		if (shadow)
		{
			damage *= Player.ShadowDamageMultiplier();
			color = R.graphic.damageColorByType[14];
		}
		if (size > 6f)
		{
			size = 6f;
		}
		float num2 = size + num;
		Vector3 localScale = Vector3.one * num2;
		mr.material.color = color;
		auraReduction = 1f;
		if (Player.Aura() > 0f)
		{
			auraDistance = 22f - Player.Aura() * 2f;
			VfxCompat.SetVector4(aura, "Color_Bullet_Aura", shadow ? R.graphic.damageColorByType[14] : R.graphic.auraColor_base);
			VfxCompat.SetBool(aura, "HasFire", Player.ScarDamage() > 0f);
			VfxCompat.SetBool(aura, "HasPlague", Player.PlagueDamage() > 0f);
			VfxCompat.SetBool(aura, "HasScar", Player.FireDamage() > 0f);
			VfxCompat.Play(aura);
		}
		else
		{
			auraDistance = 0f;
			localScale.z *= 1f + (float)Player.Pierce() * 0.2f;
		}
		scaleParent.localScale = localScale;
	}

	public void BulletUpdate()
	{
		if (MainManager.I.gameState != GameState.pause)
		{
			MoveUpdate();
			HitUpdate();
			BoundUpdate();
		}
	}

	private void HitUpdate()
	{
		if (pierce > 0)
		{
			TrajectoryOpponentGroup trajectoryOpponentGroup = OpponentsManager.I.GetTrajectoryOpponentGroup(trajectory, unlimited: false);
			if (trajectoryOpponentGroup.opponentIDs.Length != 0)
			{
				float num = base.transform.position.z + 0.5f;
				float num2 = num + 8f;
				for (int i = 0; i < trajectoryOpponentGroup.opponentIDs.Length; i++)
				{
					OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[trajectoryOpponentGroup.opponentIDs[i]];
					if ((!(auraDistance > 0f) || !(opponentBehavior.transform.position.z > auraDistance)) && !hitOpponents.Contains(opponentBehavior))
					{
						float num3 = opponentBehavior.transform.position.z - num;
						if (!(num3 >= num2))
						{
							num2 = num3;
						}
					}
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				float num4 = 0f;
				for (int j = 0; j < trajectoryOpponentGroup.opponentIDs.Length; j++)
				{
					OpponentBehavior opponentBehavior2 = OpponentsManager.I.validOpponentsForBullets[trajectoryOpponentGroup.opponentIDs[j]];
					float num5 = opponentBehavior2.transform.position.z - num;
					if (!(num5 > num2 + 0.15f) && (!(auraDistance > 0f) || !(opponentBehavior2.transform.position.z > auraDistance)) && !hitOpponents.Contains(opponentBehavior2))
					{
						if (!opponentBehavior2.blocksDamage)
						{
							float distance = num5;
							num4 = ((!(damage > opponentBehavior2.health.hp)) ? damage : opponentBehavior2.health.hp);
							opponentBehavior2.HandleBulletCollision(this, damage, distance);
						}
						else
						{
							flag3 = true;
						}
						if (opponentBehavior2.blocksBullets || opponentBehavior2.pool.config.type == OpponentType.boss || opponentBehavior2.absorbsBullet)
						{
							flag3 = true;
						}
						hitOpponents.Add(opponentBehavior2);
						flag = true;
						if (opponentBehavior2.pool.config.type != OpponentType.imp)
						{
							flag2 = true;
						}
					}
				}
				if (flag3)
				{
					pierce = 0;
				}
				else
				{
					if (flag)
					{
						pierce--;
					}
					if (flag2 && pierce > 0)
					{
						pierce--;
					}
					if (pierce <= 0 && Player.BulletOverkill() && damage > num4)
					{
						float num6 = num4 / damage;
						damage -= num4;
						pierce = 1;
						if (num6 > 1f)
						{
							num6 = 1f;
						}
						scaleParent.localScale = Vector3.one * num6;
					}
				}
			}
		}
		CheckBreak();
	}

	private void MoveUpdate()
	{
		Vector3 position = base.transform.position;
		position += base.transform.forward * CurrentSpeed() * Time.deltaTime;
		base.transform.position = position;
		if (Player.Aura() > 0f)
		{
			auraReduction += Player.AuraMultiplier() * Time.deltaTime * (Player.AuraTravelsFurther() ? 8f : 12f);
			if (aura != null)
			{
				aura.transform.localScale = Vector3.one * R.player.auraCurve.Evaluate(auraReduction / 30f) * Player.AuraMultiplier();
			}
			if (auraReduction > 30f)
			{
				BulletManager.I.PoolBullet(this);
			}
		}
	}

	public float CurrentSpeed()
	{
		return speed / auraReduction;
	}

	public void HitFeedback(Vector3 feedbackPos)
	{
		if (!hitOnce)
		{
			hitOnce = true;
			damage *= Player.PierceDamage();
		}
		PlayerWeapon.I.latestImpactPosition = feedbackPos;
		SoundManager.PlaySoundAtPosition("BulletImpact", feedbackPos);
		if (shadow)
		{
			FXManager.PlayFX("BulletImpact_Shadow", feedbackPos);
		}
		else if (fromSide)
		{
			if (left)
			{
				FXManager.PlayFX("BulletImpact_Left", feedbackPos);
			}
			else
			{
				FXManager.PlayFX("BulletImpact_Right", feedbackPos);
			}
		}
		else
		{
			FXManager.PlayFX("BulletImpact", feedbackPos);
		}
		if (holy)
		{
			if (fromSide)
			{
				FXManager.PlayFX("HolyBulletImpact_Small", feedbackPos);
			}
			else
			{
				FXManager.PlayFX("HolyBulletImpact", feedbackPos);
			}
		}
		if (silver)
		{
			FXManager.PlayFX("SilverBulletImpact", feedbackPos);
		}
	}

	private void CheckBreak()
	{
		if (pierce <= 0 && handledOpponentsCount >= hitOpponents.Count)
		{
			if (hitOpponents.Count >= 20)
			{
				Analytics.bulletHasHitTwentyEnemies = true;
			}
			BulletManager.I.PoolBullet(this);
		}
	}

	private void BoundUpdate()
	{
		if (base.transform.position.z > R.player.bulletBound)
		{
			BulletManager.I.PoolBullet(this);
		}
		else if (base.transform.position.x < -3.7f)
		{
			if (shadow)
			{
				FXManager.PlayFX("BulletImpact_Left_Shadow", base.transform.position);
			}
			else
			{
				FXManager.PlayFX("BulletImpact_Left", base.transform.position);
			}
			BulletManager.I.PoolBullet(this);
		}
		else if (base.transform.position.x > 3.7f)
		{
			if (shadow)
			{
				FXManager.PlayFX("BulletImpact_Right_Shadow", base.transform.position);
			}
			else
			{
				FXManager.PlayFX("BulletImpact_Right", base.transform.position);
			}
			BulletManager.I.PoolBullet(this);
		}
		else if (OpponentsManager.I.bossBulletBound > 0f && base.transform.position.z > OpponentsManager.I.bossBulletBound)
		{
			BulletManager.I.PoolBullet(this);
			if (shadow)
			{
				FXManager.PlayFX("BulletImpact_Shadow", base.transform.position);
			}
			else
			{
				FXManager.PlayFX("BulletImpact", base.transform.position);
			}
		}
		else if (base.transform.position.y < 0f)
		{
			BulletManager.I.PoolBullet(this);
			if (shadow)
			{
				FXManager.PlayFX("BulletImpact_Shadow", base.transform.position);
			}
			else
			{
				FXManager.PlayFX("BulletImpact", base.transform.position);
			}
		}
		else if (base.transform.position.y > 3f)
		{
			BulletManager.I.PoolBullet(this);
		}
	}
}
