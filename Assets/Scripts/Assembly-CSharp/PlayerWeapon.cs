using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

public class PlayerWeapon : MonoBehaviour
{
	public static PlayerWeapon I;

	[SerializeField]
	private PlayerCannon mainCannon;

	[SerializeField]
	private List<PlayerCannon> cannons;

	[SerializeField]
	private PlayerLaser mainLaser;

	[SerializeField]
	private List<PlayerLaser> lasers;

	[SerializeField]
	private Transform sideCannonsParent;

	[SerializeField]
	private Transform sideLasersParent;

	public int bulletIds;

	public bool preventShooting;

	public bool holyBullet;

	public bool silverBullet;

	public bool megaSilverBullet;

	public int silverBulletCount;

	public int megaSilverBulletCount;

	public float reloadT;

	public int burstingCount;

	[SerializeField]
	private Light fireLight;

	private float lightIntensity;

	private bool altarCoroutine;

	public Vector3 latestImpactPosition;

	public bool fired;

	public bool forceBarrelRot;

	public UnityEvent OnFired;

	private void Awake()
	{
		I = this;
		lightIntensity = fireLight.intensity;
		fireLight.intensity = 0f;
	}

	public void Setup()
	{
		cannons = new List<PlayerCannon>();
		cannons.Add(mainCannon);
		mainCannon.Setup(_side: false);
		lasers = new List<PlayerLaser>();
		lasers.Add(mainLaser);
		if (R.InTutorial())
		{
			PlayerDisplay.I.HideGun();
			preventShooting = true;
		}
		silverBulletCount = 3;
		RefreshSideCannons();
	}

	public void RefreshSideCannons()
	{
		while (cannons.Count < 1 + Player.SideCannonsPairAmount() * 2)
		{
			PlayerCannon component = Object.Instantiate(mainCannon.gameObject, sideCannonsParent).GetComponent<PlayerCannon>();
			component.transform.localScale = Vector3.one;
			component.transform.localPosition = Vector3.zero;
			cannons.Add(component);
			component.Setup(_side: true);
			PlayerLaser component2 = Object.Instantiate(mainLaser.gameObject, sideLasersParent).GetComponent<PlayerLaser>();
			component2.transform.localScale = Vector3.one;
			component2.transform.localPosition = Vector3.zero;
			lasers.Add(component2);
		}
		if (Player.SideCannonsPairAmount() > 0)
		{
			for (int i = 1; i <= Player.SideCannonsPairAmount(); i++)
			{
				cannons[i * 2 - 1].transform.localEulerAngles = new Vector3(0f, Player.SideCannonSpread() * (float)i, 0f);
				cannons[i * 2].transform.localEulerAngles = new Vector3(0f, (0f - Player.SideCannonSpread()) * (float)i, 0f);
				lasers[i * 2 - 1].transform.localEulerAngles = new Vector3(0f, Player.SideCannonSpread() * (float)i, 0f);
				lasers[i * 2].transform.localEulerAngles = new Vector3(0f, (0f - Player.SideCannonSpread()) * (float)i, 0f);
			}
		}
		if (cannons.Count > 1 + Player.SideCannonsPairAmount() * 2)
		{
			for (int num = cannons.Count - 1; num >= 1 + Player.SideCannonsPairAmount() * 2; num--)
			{
				PlayerCannon playerCannon = cannons[num];
				cannons.RemoveAt(num);
				Object.Destroy(playerCannon.gameObject);
			}
			for (int num2 = lasers.Count - 1; num2 >= 1 + Player.SideCannonsPairAmount() * 2; num2--)
			{
				PlayerLaser playerLaser = lasers[num2];
				lasers.RemoveAt(num2);
				Object.Destroy(playerLaser.gameObject);
			}
		}
		if (Player.ShadowDamageMultiplier() > 0f && (bool)MainManager.I)
		{
			ShadowDisplay.I.RefreshSideCannons();
		}
	}

	public void FireUpdate()
	{
		fired = false;
		if (MainManager.I.altarRaised || preventShooting)
		{
			return;
		}
		reloadT += Time.deltaTime;
		if (burstingCount > 0)
		{
			bool flag = false;
			while (reloadT >= Player.BurstDelay() && burstingCount > 0)
			{
				flag = true;
				Fire();
				burstingCount--;
				reloadT -= Player.BurstDelay();
			}
			if (flag)
			{
				PlayerSounds.I.BurstSound();
			}
		}
		else if (Player.ReloadTime() <= 0f)
		{
			Console.I.LogError("Fire rate should not be equal or lower than 0: aborting fire update");
		}
		else
		{
			bool flag2 = false;
			while (reloadT >= Player.ReloadTime())
			{
				flag2 = true;
				reloadT -= Player.ReloadTime();
				Fire();
			}
			if (flag2)
			{
				PlayerSounds.I.ShotSound();
			}
		}
	}

	private IEnumerator StartBarrelSoundCoroutine()
	{
		forceBarrelRot = true;
		yield return new WaitForSeconds(0.7f);
		forceBarrelRot = false;
	}

	public void StartAltarCoroutine()
	{
		StartCoroutine(AltarCoroutine());
	}

	private IEnumerator AltarCoroutine()
	{
		preventShooting = true;
		StartCoroutine(StartBarrelSoundCoroutine());
		yield return new WaitForSeconds(0.5f);
		preventShooting = false;
	}

	public void Fire()
	{
		fired = true;
		if (burstingCount <= 0)
		{
			holyBullet = false;
			silverBullet = false;
			if (Player.SilverBulletDamage() > 0f)
			{
				if (silverBulletCount >= 3)
				{
					silverBulletCount = 0;
					silverBullet = true;
				}
				else
				{
					silverBulletCount++;
				}
				megaSilverBullet = false;
				if (silverBullet && Player.HasMegaSilverBullet())
				{
					if (megaSilverBulletCount >= 3)
					{
						megaSilverBulletCount = 0;
						megaSilverBullet = true;
					}
					else
					{
						megaSilverBulletCount++;
					}
				}
			}
		}
		OnFired.Invoke();
		if (Player.holyBullets > 0)
		{
			Player.SpendHolyBullet();
			burstingCount = 0;
			holyBullet = true;
		}
		if (Player.HolyEffectOn() && Player.HolyLaserStrikes() > 0f)
		{
			for (int i = 0; i < lasers.Count; i++)
			{
				lasers[i].Strike(i > 0);
			}
			if (Player.ShootsFromPortals())
			{
				for (int j = 0; j < Player.PortalExtraBullets(); j++)
				{
					for (int k = 0; k < lasers.Count; k++)
					{
						lasers[k].Strike(k > 0);
					}
				}
			}
			ShadowDisplay.I.FireLasers();
		}
		else
		{
			for (int l = 0; l < cannons.Count; l++)
			{
				cannons[l].Fire();
				if (Player.ShootsFromPortals())
				{
					for (int m = 0; m < Player.PortalExtraBullets(); m++)
					{
						cannons[l].Fire();
					}
				}
			}
		}
		if (!Player.ShootsFromPortals())
		{
			fireLight.intensity = ((Player.epiphanyT > 0f || MainManager.I.currentBoss != null) ? 3.5f : lightIntensity);
			fireLight.DOIntensity(0f, R.player.gunShakeDuration);
			PlayerDisplay.I.gunShaker.Shake(R.player.gunShakeDuration, R.player.gunShakeStrength);
		}
		if (burstingCount <= 0)
		{
			burstingCount = Player.Burst();
		}
	}

	public void SetNormal()
	{
		mainCannon.SetNormal();
		for (int i = 0; i < cannons.Count; i++)
		{
			cannons[i].SetNormal();
		}
	}

	public void SetBloodlust()
	{
		mainCannon.SetBloodlust();
		for (int i = 0; i < cannons.Count; i++)
		{
			cannons[i].SetBloodlust();
		}
	}
}
