using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class BossSpawner : MonoBehaviour
{
	public OpponentConfig impConfig;

	[SerializeField]
	private BossPatternConfig patternConfig;

	public int phaseCount;

	private int patternCount;

	private float currentDelay;

	public float t;

	private List<OpponentBehavior> currentOpponents;

	[SerializeField]
	private float spawnZOffset;

	private OpponentBehavior_Boss bossBehavior;

	[SerializeField]
	private float impChargeMultiplier;

	[SerializeField]
	private VisualEffect vfx_bossAbility;

	[HideInInspector]
	public float stunDelay;

	public void Setup()
	{
		currentOpponents = new List<OpponentBehavior>();
		patternCount = 0;
		currentDelay = 0f;
		bossBehavior = GetComponent<OpponentBehavior_Boss>();
		phaseCount = 0;
		if ((bool)vfx_bossAbility)
		{
			vfx_bossAbility.gameObject.SetActive(value: false);
		}
	}

	public void SpawnUpdate()
	{
		if (stunDelay > 0f)
		{
			stunDelay -= Time.deltaTime;
			if (!(stunDelay <= 0f))
			{
				t = 999f;
				return;
			}
			stunDelay = 0f;
		}
		t += Time.deltaTime * Player.Acceleration();
		if (t >= currentDelay)
		{
			SpawnPattern(patternCount);
			t = 0f;
			currentDelay = PatternFromId(patternCount).delayBeforeNextWave;
			patternCount++;
			if (patternCount >= CurrentPatterns().Length)
			{
				patternCount = 0;
			}
		}
	}

	private BossSpawnPattern[] CurrentPatterns()
	{
		if (MainManager.I.IsFinalBossSecondPhase())
		{
			return R.ls.finalBossSecondPhasePatterns.patterns;
		}
		return phaseCount switch
		{
			0 => patternConfig.patterns, 
			1 => patternConfig.patterns_phase2, 
			2 => patternConfig.patterns_phase3, 
			_ => patternConfig.patterns, 
		};
	}

	private BossSpawnPattern PatternFromId(int patternID)
	{
		return CurrentPatterns()[patternID];
	}

	private void SpawnPattern(int patternID)
	{
		StartCoroutine(SpawnPatternCoroutine(patternID));
	}

	private IEnumerator SpawnPatternCoroutine(int patternID)
	{
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		BossSpawnPattern pattern = PatternFromId(patternID);
		if (pattern.launchAmount > 1)
		{
			if (pattern.slots.Length >= 1)
			{
				if (pattern.delayBetweenSlots > 0f)
				{
					for (int i = 0; i < pattern.slots.Length; i++)
					{
						SpawnSeveralPatternElements(pattern, pattern.slots[i]);
						if (pattern.animate)
						{
							if ((Data.saveFile.currentGameSave.currentLevel == 1 && MainManager.I.bossT <= 28f) || Data.saveFile.currentGameSave.currentLevel == 2 || (Data.saveFile.currentGameSave.currentLevel == 5 && MainManager.I.bossT <= 28f && !MainManager.I.finalBossSecondPhase))
							{
								bossBehavior.bossAnimation.SmallSummon(pattern.slots[i]);
							}
							else
							{
								switch (pattern.slots[i])
								{
								case 0:
								case 1:
									bossBehavior.bossAnimation.SummonLeft();
									break;
								case 2:
								case 3:
									bossBehavior.bossAnimation.SummonCenter();
									break;
								case 4:
								case 5:
									bossBehavior.bossAnimation.SummonRight();
									break;
								}
							}
						}
						float elapser = 0f;
						while (elapser < pattern.delayBetweenSlots)
						{
							while (MainManager.I.gameState == GameState.pause)
							{
								yield return new WaitForEndOfFrame();
							}
							elapser += Time.deltaTime * Player.Acceleration();
							yield return new WaitForEndOfFrame();
						}
					}
				}
				else
				{
					for (int j = 0; j < pattern.slots.Length; j++)
					{
						SpawnSeveralPatternElements(pattern, pattern.slots[j]);
					}
				}
			}
			else
			{
				int slot = Random.Range(0, R.ls.opponentSlotsAmount);
				SpawnSeveralPatternElements(pattern, slot);
			}
		}
		else if (pattern.slots.Length >= 1)
		{
			if (pattern.delayBetweenSlots > 0f)
			{
				for (int i = 0; i < pattern.slots.Length; i++)
				{
					SpawnPatternElement(pattern, pattern.slots[i]);
					if (pattern.animate)
					{
						if ((Data.saveFile.currentGameSave.currentLevel == 1 && MainManager.I.bossT <= 28f) || Data.saveFile.currentGameSave.currentLevel == 2 || (Data.saveFile.currentGameSave.currentLevel == 5 && MainManager.I.bossT <= 28f && !MainManager.I.finalBossSecondPhase))
						{
							bossBehavior.bossAnimation.SmallSummon(pattern.slots[i]);
						}
						else
						{
							switch (pattern.slots[i])
							{
							case 0:
							case 1:
								bossBehavior.bossAnimation.SummonLeft();
								break;
							case 2:
							case 3:
								bossBehavior.bossAnimation.SummonCenter();
								break;
							case 4:
							case 5:
								bossBehavior.bossAnimation.SummonRight();
								break;
							}
						}
					}
					float elapser = 0f;
					while (elapser < pattern.delayBetweenSlots)
					{
						while (MainManager.I.gameState == GameState.pause)
						{
							yield return new WaitForEndOfFrame();
						}
						elapser += Time.deltaTime * Player.Acceleration();
						yield return new WaitForEndOfFrame();
					}
				}
			}
			else
			{
				for (int k = 0; k < pattern.slots.Length; k++)
				{
					SpawnPatternElement(pattern, pattern.slots[k]);
				}
			}
		}
		else
		{
			int slot2 = Random.Range(0, R.ls.opponentSlotsAmount);
			SpawnPatternElement(pattern, slot2);
		}
	}

	private void SpawnPatternElement(BossSpawnPattern pattern, int slot)
	{
		if (pattern.bossAbility != BossAbility.none)
		{
			PlayBossAbility(pattern.bossAbility, pattern.opponentConfig, slot);
		}
		else if (pattern.spawnsObject)
		{
			SpawnObject(pattern.spawnedObject, slot, pattern.zOffset);
		}
		else if (pattern.playsFX)
		{
			float num = 0f;
			if (pattern.fxName == "HughFallingRock")
			{
				num = Random.Range(-0.3f, 0.3f);
			}
			FXManager.PlayFX(pattern.fxName, new Vector3(R.SpawnSlotXPos(slot), 0f, PlayerMovement.I.transform.position.z + num));
		}
		else
		{
			if (pattern.spawnFXName != "")
			{
				FXManager.PlayFX(pattern.spawnFXName, new Vector3(R.SpawnSlotXPos(slot), 0f, base.transform.position.z + spawnZOffset + pattern.zOffset));
			}
			SpawnOpponent(pattern.opponentConfig, slot, pattern.zOffset);
		}
	}

	private void SpawnSeveralPatternElements(BossSpawnPattern pattern, int slot)
	{
		if (pattern.spawnsObject)
		{
			StartCoroutine(SpawnSeveralObjectsCoroutine(pattern.spawnedObject, pattern.launchAmount, slot, pattern.delayBetweenLaunchOnSameSlot, pattern.zOffset));
		}
		else if (pattern.playsFX)
		{
			StartCoroutine(PlaySeveralFXCoroutine(pattern.fxName, pattern.launchAmount, slot, pattern.delayBetweenLaunchOnSameSlot, pattern.zOffset));
		}
		else
		{
			StartCoroutine(SpawnSeveralOpponentsCoroutine(pattern.opponentConfig, pattern.launchAmount, slot, pattern.delayBetweenLaunchOnSameSlot, pattern.zOffset));
		}
	}

	private IEnumerator SpawnSeveralOpponentsCoroutine(OpponentConfig config, int amount, int slot, float delay, float zOffset, string spawnFX = "")
	{
		for (int i = 0; i < amount; i++)
		{
			if (spawnFX != "")
			{
				FXManager.PlayFX(spawnFX, new Vector3(R.SpawnSlotXPos(slot), 0f, base.transform.position.z + spawnZOffset + zOffset));
			}
			SpawnOpponent(config, slot, zOffset);
			float elapser = 0f;
			while (elapser < delay)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private IEnumerator SpawnSeveralObjectsCoroutine(GameObject prefab, int amount, int slot, float delay, float zOffset)
	{
		for (int i = 0; i < amount; i++)
		{
			SpawnObject(prefab, slot, zOffset);
			float elapser = 0f;
			while (elapser < delay)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private IEnumerator PlaySeveralFXCoroutine(string fxName, int amount, int slot, float delay, float zOffset)
	{
		for (int i = 0; i < amount; i++)
		{
			if (fxName == "HughFallingRock")
			{
				zOffset = Random.Range(-0.3f, 0.3f);
			}
			FXManager.PlayFX(fxName, new Vector3(R.SpawnSlotXPos(slot), 0f, PlayerMovement.I.transform.position.z + zOffset));
			float elapser = 0f;
			while (elapser < delay)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private GameObject SpawnObject(GameObject prefab, int slot, float zOffset)
	{
		GameObject obj = Object.Instantiate(prefab, base.transform);
		obj.transform.position = new Vector3(R.SpawnSlotXPos(slot), 0f, base.transform.position.z + spawnZOffset + zOffset);
		return obj;
	}

	private OpponentBehavior SpawnOpponent(OpponentConfig config, int slot, float zOffset)
	{
		float num = base.transform.position.z + spawnZOffset + zOffset;
		float num2 = R.SpawnSlotXPos(slot);
		if (config.size == 2)
		{
			num2 += R.SpawnSlotSize() / 2f;
		}
		else if (config.size == 3)
		{
			num2 += R.SpawnSlotSize();
		}
		else if (config.size == 6)
		{
			num2 += R.SpawnSlotSize() * 2.5f;
			num += R.SpawnIncrementLength() / 2f;
		}
		float num3 = 0f;
		if (config.opponentName == "Cluny Wall")
		{
			num3 = -1f;
		}
		OpponentBehavior opponentBehavior = OpponentsManager.I.SpawnOpponentDirectly(config, num2, num + num3, 32);
		float num4 = 1f;
		if (phaseCount > 0)
		{
			num4 = 2f;
		}
		if (phaseCount > 1 && Data.saveFile.currentGameSave.currentLevel == 4)
		{
			num4 = 3f;
		}
		if (!opponentBehavior.movement.dontChangeChargeForBoss)
		{
			opponentBehavior.movement.chargeMultiplierBonus = impChargeMultiplier * num4;
			opponentBehavior.movement.chargeDistance = 20f;
		}
		opponentBehavior.LaunchFromUnderBoss();
		currentOpponents.Add(opponentBehavior);
		return opponentBehavior;
	}

	public void SetOpponentsZ(float z)
	{
		for (int i = 0; i < currentOpponents.Count; i++)
		{
			currentOpponents[i].transform.position = new Vector3(currentOpponents[i].transform.position.x, currentOpponents[i].transform.position.y, z);
		}
	}

	public void StopSpawning()
	{
		StopAllCoroutines();
	}

	public void KillAllOpponents()
	{
		for (int num = currentOpponents.Count - 1; num >= 0; num--)
		{
			if (!currentOpponents[num].dead && !currentOpponents[num].deathSequencePlaying)
			{
				currentOpponents[num].Die();
			}
		}
	}

	public void NextPhase()
	{
		if (phaseCount < 2)
		{
			phaseCount++;
			t = currentDelay;
			patternCount = 0;
		}
	}

	private void PlayBossAbility(BossAbility ability, OpponentConfig spawnedOpponent = null, int slot = -1)
	{
		OpponentAnimation_Boss opponentAnimation_Boss = MainManager.I.currentBoss.animation as OpponentAnimation_Boss;
		switch (ability)
		{
		case BossAbility.philipstrike_left:
			opponentAnimation_Boss.StrikeLeft();
			FXManager.PlayFX("InstantAttack_Philip", new Vector3(-2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.philipstrike_center:
			opponentAnimation_Boss.StrikeCenter();
			FXManager.PlayFX("InstantAttack_Philip", new Vector3(0f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.philipstrike_right:
			opponentAnimation_Boss.StrikeRight();
			FXManager.PlayFX("InstantAttack_Philip", new Vector3(2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.tutorialstrike_left:
			opponentAnimation_Boss.StrikeLeft();
			FXManager.PlayFX("InstantAttack_Tutorial", new Vector3(-2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.tutorialstrike_center:
			opponentAnimation_Boss.StrikeCenter();
			FXManager.PlayFX("InstantAttack_Tutorial", new Vector3(0f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.tutorialstrike_right:
			opponentAnimation_Boss.StrikeRight();
			FXManager.PlayFX("InstantAttack_Tutorial", new Vector3(2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case BossAbility.simonStrike:
		{
			float num = 1.8f;
			float num2 = (0f - num) * 3f / 2f;
			float num3 = 100f;
			int spot = 1;
			for (int i = 0; i < 4; i++)
			{
				float num4 = Mathf.Abs(num2 + num * (float)i - PlayerMovement.I.transform.position.x);
				if (num4 < num3)
				{
					num3 = num4;
					spot = i;
				}
			}
			StartCoroutine(SimonStrikeCoroutine(spot));
			break;
		}
		case BossAbility.joanVomit:
			opponentAnimation_Boss.Puke();
			StartCoroutine(JoanVomitCoroutine());
			break;
		case BossAbility.hughCloseWalls:
			OpponentsManager.I.SpawnOpponentDirectly(spawnedOpponent, -8.5f, 9f, 0, 0f, 28, 0).GetComponent<OpponentMovement_MoveX>().speed = 0.25f;
			OpponentsManager.I.SpawnOpponentDirectly(spawnedOpponent, 8.5f, 9f, 0, 0f, 28, 0).GetComponent<OpponentMovement_MoveX>().speed = -0.25f;
			break;
		case BossAbility.slothBlackHole:
			FXManager.PlayFX("SlothBlackHole", new Vector3(R.SpawnSlotXPos(slot), 0f, base.transform.position.z - 3f));
			if (slot < 1 && slot > 4)
			{
				opponentAnimation_Boss.SummonCenter();
			}
			else if (slot == 0)
			{
				opponentAnimation_Boss.SummonLeft();
			}
			else
			{
				opponentAnimation_Boss.SummonRight();
			}
			break;
		case BossAbility.simonFire:
			opponentAnimation_Boss.SpitFire(slot);
			StartCoroutine(SimonFireCoroutine());
			FXManager.PlayFX("FireGround_Simon", new Vector3(R.SpawnSlotXPos(slot), 0f, PlayerMovement.I.transform.position.z));
			break;
		}
	}

	private IEnumerator SimonFireCoroutine()
	{
		yield return new WaitForSeconds(0.2f);
		vfx_bossAbility.gameObject.SetActive(value: true);
		VfxCompat.Play(vfx_bossAbility);
	}

	private IEnumerator SimonStrikeCoroutine(int spot)
	{
		OpponentAnimation_Boss opponentAnimation_Boss = MainManager.I.currentBoss.animation as OpponentAnimation_Boss;
		switch (spot)
		{
		case 0:
			opponentAnimation_Boss.StrikeLeft();
			FXManager.PlayFX("InstantAttack_Simon", new Vector3(-2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case 1:
		case 2:
			opponentAnimation_Boss.StrikeCenter();
			FXManager.PlayFX("InstantAttack_Simon", new Vector3(0f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		case 3:
			opponentAnimation_Boss.StrikeRight();
			FXManager.PlayFX("InstantAttack_Simon", new Vector3(2f, 0.02f, PlayerMovement.I.transform.position.z));
			break;
		}
		float pos = 0f;
		switch (spot)
		{
		case 0:
			pos = -2f;
			break;
		case 1:
		case 2:
			pos = 0f;
			break;
		case 3:
			pos = 2f;
			break;
		}
		yield return new WaitForSeconds(0.5f);
		FXManager.PlayFX("SpawnCloud_Grunt", new Vector3(pos, 0f, PlayerMovement.I.transform.position.z));
		yield return new WaitForSeconds(0.5f);
		vfx_bossAbility.gameObject.SetActive(value: true);
		VfxCompat.Play(vfx_bossAbility);
		FXManager.PlayFX("FireGround_SmallSimon", new Vector3(pos, 0f, PlayerMovement.I.transform.position.z));
	}

	private IEnumerator JoanVomitCoroutine()
	{
		vfx_bossAbility.gameObject.SetActive(value: true);
		VfxCompat.Play(vfx_bossAbility);
		Vector3 pos = new Vector3(R.SpawnSlotXPos(1), 0f, PlayerMovement.I.transform.position.z);
		for (int i = 1; i < 5; i++)
		{
			float num = Random.Range(-2f, 4f);
			pos.z = PlayerMovement.I.transform.position.z + num;
			FXManager.PlayFX("JoanVomit", pos);
			pos.x += R.SpawnSlotSize();
			float elapser = 0f;
			while (elapser < 0.2f)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
		}
	}
}
