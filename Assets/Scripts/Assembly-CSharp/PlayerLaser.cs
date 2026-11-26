using System.Collections.Generic;
using UnityEngine;

public class PlayerLaser : MonoBehaviour
{
	public static PlayerLaser I;

	private Animator anim;

	public bool fromSide;

	private Vector2 projectedPos;

	public float damage;

	public List<OpponentBehavior> hitOpponents;

	public bool holy;

	public bool silver;

	public bool megaLightning;

	public float size;

	public bool shadow;

	private Color color;

	public MeshRenderer mr_laser;

	private void Awake()
	{
		I = this;
		anim = GetComponentInChildren<Animator>();
	}

	public void Strike(bool _fromSide)
	{
		if (Player.ShootsFromPortals())
		{
			int num = Random.Range(0, PlayerDisplay.I.portals.Length);
			base.transform.parent = PlayerDisplay.I.portals[num].transform;
			base.transform.localPosition = new Vector3(0f, 0f, -0.5f);
		}
		anim.SetTrigger("strike");
		hitOpponents.Clear();
		damage = Player.Damage();
		damage += Player.HolyLaserStrikes();
		fromSide = _fromSide;
		holy = false;
		float num2 = 0f;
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
		if (fromSide)
		{
			damage = Player.SideCannonDamage();
			projectedPos = BulletManager.I.FindProjectedPosition(base.transform.position.x, base.transform.eulerAngles.y).projectedPosition;
		}
		if (PlayerWeapon.I.silverBullet)
		{
			if (fromSide)
			{
				damage += Player.SideCannonSilverBulletDamage();
			}
			else
			{
				damage += Player.SilverBulletDamage();
			}
			num2 += R.player.silverBulletSizeBonus * 2f;
			silver = true;
			color = R.graphic.bulletColor_silver;
			if (PlayerWeapon.I.megaSilverBullet)
			{
				if (fromSide)
				{
					damage += Player.SideCannonSilverBulletDamage();
				}
				else
				{
					damage += Player.SilverBulletDamage();
				}
				num2 += R.player.silverBulletSizeBonus * 2f;
			}
		}
		if (PlayerWeapon.I.holyBullet)
		{
			num2 += R.player.holyBulletSizeBonus * 4f;
			color = Color.white;
			if (fromSide)
			{
				damage += Player.SideCannonHolyBulletDamage();
			}
			else
			{
				damage += Player.HolyBulletDamage();
			}
			holy = true;
		}
		if (shadow)
		{
			color = R.graphic.damageColorByType[14];
			damage *= Player.ShadowDamageMultiplier();
		}
		size = 1.25f + num2 * 0.5f;
		BulletTrajectory trajectory = BulletManager.I.FindTrajectory(new Vector2(base.transform.position.x, base.transform.position.z), fromSide, projectedPos, size);
		TrajectoryOpponentGroup trajectoryOpponentGroup = OpponentsManager.I.GetTrajectoryOpponentGroup(trajectory, unlimited: true);
		for (int i = 0; i < trajectoryOpponentGroup.opponentIDs.Length; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[trajectoryOpponentGroup.opponentIDs[i]];
			if (!opponentBehavior.blocksBullets)
			{
				hitOpponents.Add(opponentBehavior);
				opponentBehavior.HandleLaserDamage(this);
			}
		}
		base.transform.localScale = Vector3.one * size * 0.85f;
		mr_laser.material.color = color;
	}
}
