using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
	[SerializeField]
	private AudioSource[] fireSources;

	[SerializeField]
	private float[] idealBulletsPerSecond;

	[SerializeField]
	private float volume;

	[Header("Barrel Spin")]
	[SerializeField]
	private AudioSource barrelSpinSource;

	[SerializeField]
	private Vector2 barrelSpinMinMax;

	[SerializeField]
	private AnimationCurve barrelSpinVolumeCurve;

	[SerializeField]
	private AnimationCurve barrelSpinPitchCurve;

	[SerializeField]
	private AudioSource laserLoopSource;

	[SerializeField]
	private AudioSource portalLoopSource;

	public static PlayerSounds I;

	private float bulletsPerSecond;

	private float barrelSpinRatio;

	private void Awake()
	{
		I = this;
	}

	public void SoundUpdate()
	{
		for (int i = 0; i < fireSources.Length; i++)
		{
			fireSources[i].volume = 0f;
			barrelSpinSource.volume = 0f;
		}
		laserLoopSource.volume = 0f;
		portalLoopSource.volume = 0f;
		if (!MainManager.I || (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss) || PlayerWeapon.I.preventShooting || MainManager.I.altarRaised)
		{
			return;
		}
		bulletsPerSecond = 1f / Player.ReloadTime();
		if (bulletsPerSecond < idealBulletsPerSecond[0])
		{
			barrelSpinRatio = 0f;
			if (bulletsPerSecond >= barrelSpinMinMax.y)
			{
				barrelSpinRatio = 1f;
			}
			else if (bulletsPerSecond > barrelSpinMinMax.x)
			{
				barrelSpinRatio = (bulletsPerSecond - barrelSpinMinMax.x) / (barrelSpinMinMax.y - barrelSpinMinMax.x);
			}
			barrelSpinSource.volume = barrelSpinVolumeCurve.Evaluate(barrelSpinRatio) * Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
			barrelSpinSource.pitch = barrelSpinPitchCurve.Evaluate(barrelSpinRatio);
			return;
		}
		if (Player.HolyLaserStrikes() > 0f && Player.HolyEffectOn())
		{
			laserLoopSource.volume = volume * Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
		}
		else
		{
			int num = 0;
			for (int j = 0; j < idealBulletsPerSecond.Length; j++)
			{
				if (bulletsPerSecond >= idealBulletsPerSecond[j])
				{
					num = j;
				}
			}
			fireSources[num].volume = volume * Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
		}
		if (Player.ShootsFromPortals())
		{
			portalLoopSource.volume = volume * Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
		}
	}

	public void ShotSound(bool overridePlay = false)
	{
		if (PlayerWeapon.I.holyBullet)
		{
			SoundManager.PlaySound("Shot_HolyBullet");
			if (Player.HolyLaserStrikes() > 0f)
			{
				SoundManager.PlaySound("Shot_HolyLaser");
			}
		}
		else if (PlayerWeapon.I.megaSilverBullet)
		{
			SoundManager.PlaySound("Shot_MegaSilverBullet");
		}
		else if (PlayerWeapon.I.silverBullet)
		{
			SoundManager.PlaySound("Shot_SilverBullet");
		}
		else
		{
			if (bulletsPerSecond >= idealBulletsPerSecond[0] && !overridePlay)
			{
				return;
			}
			if (Player.HolyEffectOn() && Player.HolyLaserStrikes() > 0f)
			{
				SoundManager.PlaySound("Shot_HolyLaser");
				return;
			}
			if (Player.ShadowDamageMultiplier() > 0f)
			{
				SoundManager.PlaySound("Shot_ShadowClone");
			}
			if (Player.Aura() > 0f)
			{
				if (Player.FireDamage() > 0f)
				{
					SoundManager.PlaySound("Shot_AuraFire");
				}
				else
				{
					SoundManager.PlaySound("Shot_Aura");
				}
			}
			else if (Player.SideCannonsPairAmount() > 0)
			{
				SoundManager.PlaySound("Shot_SideCannons");
			}
			else if (Player.Pierce() > 0)
			{
				SoundManager.PlaySound("Shot_Pierce");
			}
			else
			{
				SoundManager.PlaySound("Shot");
			}
		}
	}

	public void HolyEffectSound()
	{
		if (Player.HolyFervorReloadSpeedMultiplierBonus() > 0f)
		{
			SoundManager.PlaySound("HolyOverlay_Fervor");
		}
		if (Player.HolyLaserStrikes() > 0f)
		{
			SoundManager.PlaySound("Shot_HolyLaser");
		}
		if (Player.HolyHammerDamage() > 0f)
		{
			SoundManager.PlaySound("HolyOverlay_Hammer");
		}
		if (Player.HolyCollapseDamage() > 0f)
		{
			SoundManager.PlaySound("HolyOverlay_Collapse");
		}
	}

	public void RevengeSound()
	{
		if (Player.RevengeRange() > 0f)
		{
			SoundManager.PlaySound("Rev");
		}
		if (Player.AvengeRange() > 0f)
		{
			SoundManager.PlaySound("Ave");
		}
	}

	public void BloodlustSound()
	{
		SoundManager.PlaySound("Bloodlust");
		if (Player.Bloodbats() > 0)
		{
			SoundManager.PlaySound("BloodOverlay_Bats");
		}
	}

	public void StrikeSound()
	{
		SoundManager.PlaySound("Strike_Melee");
		if (Player.Armor() > (float)((Data.saveFile.currentGameSave.currentStage + 1) * 60))
		{
			SoundManager.PlaySound("Strike_Melee_ArmorOverlay");
		}
	}

	public void StrikeSound_ArmorAbsorbed()
	{
		SoundManager.PlaySound("Strike_Melee_ArmorAbsorbed");
	}

	public void BurstSound()
	{
		if (!(bulletsPerSecond >= idealBulletsPerSecond[0]))
		{
			SoundManager.PlaySound("Shot_Burst");
		}
	}
}
