using System.Collections.Generic;
using UnityEngine;

public class DamageZone : FX
{
	[SerializeField]
	private GameObject telegraphParent;

	[SerializeField]
	private GameObject damageParent;

	public float telegraphDuration;

	public float[] damagePerSecondPerStage;

	public float plagueSlow;

	private bool telegraph;

	[SerializeField]
	private bool scaleTelegraph;

	private float t;

	public bool bile;

	public bool oil;

	public bool plague;

	public float size;

	public Vector2 minMaxSize;

	public bool buffOpponents;

	public bool onlyDamagePlayer;

	public bool checkOnlyWidth;

	public float stunDuration;

	public bool decreases;

	public bool blackhole;

	[SerializeField]
	private string soundName;

	[SerializeField]
	private string damageName;

	private float actualSize;

	public GameObject[] decreasingParticleSystems;

	private List<OpponentBehavior> hitOpponents = new List<OpponentBehavior>();

	private float applicationT;

	private float ratio;

	public override void Play()
	{
		hitOpponents = new List<OpponentBehavior>();
		t = 0f;
		applicationT = 0.25f;
		if (minMaxSize.x > 0f)
		{
			size = Random.Range(minMaxSize.x, minMaxSize.y);
		}
		if (decreases)
		{
			if ((bool)telegraphParent)
			{
				telegraphParent.transform.localScale = Vector3.zero;
			}
			for (int i = 0; i < decreasingParticleSystems.Length; i++)
			{
				decreasingParticleSystems[i].gameObject.SetActive(value: false);
			}
		}
		actualSize = size;
		if (soundName != "")
		{
			SoundManager.PlaySoundAtPosition(soundName, base.transform.position);
		}
		if (telegraphDuration > 0f)
		{
			telegraph = true;
			telegraphParent.SetActive(value: true);
			damageParent.SetActive(value: false);
		}
		else
		{
			telegraph = false;
			if ((bool)telegraphParent)
			{
				telegraphParent.SetActive(value: false);
			}
			damageParent.SetActive(value: true);
			if (decreases)
			{
				for (int j = 0; j < decreasingParticleSystems.Length; j++)
				{
					decreasingParticleSystems[j].gameObject.SetActive(value: true);
					decreasingParticleSystems[j].transform.localScale = Vector3.one * minMaxSize[0];
				}
				size = minMaxSize[0];
				actualSize = size;
			}
		}
		base.Play();
	}

	public override void UpdateFX()
	{
		if ((pauseInterrupt && MainManager.I.gameState == GameState.pause) || !base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (telegraph)
		{
			t += Time.deltaTime;
			if (Player.epiphanyT > 0f)
			{
				t += Time.deltaTime;
			}
			if (scaleTelegraph)
			{
				telegraphParent.transform.localScale = Vector3.one * (t / telegraphDuration) * size;
			}
			if (!(t >= telegraphDuration))
			{
				return;
			}
			telegraph = false;
			t = 0f;
			telegraphParent.SetActive(value: false);
			damageParent.SetActive(value: true);
			if (decreases)
			{
				for (int i = 0; i < decreasingParticleSystems.Length; i++)
				{
					decreasingParticleSystems[i].gameObject.SetActive(value: true);
					decreasingParticleSystems[i].transform.localScale = Vector3.one * minMaxSize[0];
				}
				size = minMaxSize[0];
				actualSize = size;
			}
			return;
		}
		base.UpdateFX();
		applicationT -= Time.deltaTime;
		if (applicationT <= 0f)
		{
			applicationT += 0.25f;
			if (!bile)
			{
				PlayerUpdate();
			}
			if (onlyDamagePlayer || (Player.epiphanyT > 0f && !bile) || (MainManager.I.currentBoss != null && !bile))
			{
				return;
			}
			OpponentUpdate();
		}
		if (decreases)
		{
			ratio = 1f - count / duration;
			actualSize = minMaxSize.x + (minMaxSize.y - minMaxSize.x) * ratio;
			for (int j = 0; j < decreasingParticleSystems.Length; j++)
			{
				decreasingParticleSystems[j].transform.localScale = Vector3.one * actualSize;
			}
		}
		if (blackhole)
		{
			Vector3 vector = base.transform.position - PlayerMovement.I.transform.position;
			if (vector.magnitude < 4f)
			{
				float num = vector.x * (4f - vector.magnitude) * Time.deltaTime;
				PlayerMovement.I.blackHoleInfluence += num * Player.Acceleration();
			}
		}
	}

	private void FixedUpdate()
	{
		if (!(duration <= 0f) && MainManager.I.gameState != GameState.pause)
		{
			PlayerFixedUpdate();
		}
	}

	private void PlayerFixedUpdate()
	{
		if (InRange(PlayerMovement.I.transform.position))
		{
			if (oil)
			{
				PlayerMovement.I.GainOil();
			}
			else if (plague)
			{
				PlayerMovement.I.GainPlague();
			}
		}
	}

	private void PlayerUpdate()
	{
		if (InRange(PlayerMovement.I.transform.position) && damagePerSecondPerStage[Data.saveFile.currentGameSave.currentStage] > 0f && !oil)
		{
			Player.AddDamageFromZoneUpdate(damagePerSecondPerStage[Data.saveFile.currentGameSave.currentStage] * 0.25f, plague ? DamageType.plague : DamageType.fire);
			Analytics.SetLastNameThatDamagedPlayer(damageName);
		}
	}

	private void OpponentUpdate()
	{
		for (int i = 0; i < OpponentsManager.I.validOpponentsForBullets.Count; i++)
		{
			if (!hitOpponents.Contains(OpponentsManager.I.validOpponentsForBullets[i]) && InRange(OpponentsManager.I.validOpponentsForBullets[i].transform.position))
			{
				hitOpponents.Add(OpponentsManager.I.validOpponentsForBullets[i]);
				if (buffOpponents)
				{
					OpponentsManager.I.validOpponentsForBullets[i].Buff();
				}
				else if (plague)
				{
					OpponentsManager.I.validOpponentsForBullets[i].health.plagueStacks.Add(6);
				}
				else if (bile)
				{
					OpponentsManager.I.validOpponentsForBullets[i].movement.Bile();
					OpponentsManager.I.validOpponentsForBullets[i].health.bileStacks++;
				}
				else if (oil)
				{
					OpponentsManager.I.validOpponentsForBullets[i].movement.Oil();
				}
				else
				{
					OpponentsManager.I.validOpponentsForBullets[i].health.fireStacks.Add(6);
				}
			}
		}
	}

	private bool InRange(Vector3 position)
	{
		if (!checkOnlyWidth)
		{
			if (position.z > base.transform.position.z + actualSize)
			{
				return false;
			}
			if (position.z < base.transform.position.z - actualSize)
			{
				return false;
			}
		}
		if (position.x > base.transform.position.x + actualSize)
		{
			return false;
		}
		if (position.x < base.transform.position.x - actualSize)
		{
			return false;
		}
		return true;
	}
}
