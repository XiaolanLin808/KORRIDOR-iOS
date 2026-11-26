using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

public class LevelManager : MonoBehaviour
{
	public static LevelManager I;

	[SerializeField]
	private GameObject segmentGateTemplate;

	private Queue<SegmentGate> segmentGatePool;

	public List<SegmentGate> activeSegmentGates;

	[SerializeField]
	private GameObject tutorialGun;

	[SerializeField]
	private GameObject tutorialBook;

	public GameObject moveTutorial;

	public GameObject tutorialRestart;

	private OpponentPool mammonPool;

	private OpponentPool bossPool;

	public Transform levelStartingPos;

	public int segmentCount;

	public float gunOffset;

	public float bossOffset;

	public bool spawnedBoss;

	[SerializeField]
	private VisualEffect[] ps_holyCollapse;

	public List<string> currentRolledRunes = new List<string>();

	public bool levelBlocked;

	private bool levelStarted;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		activeSegmentGates = new List<SegmentGate>();
		segmentGatePool = new Queue<SegmentGate>();
		FillSegmentGatePool();
		bossPool = new GameObject("Boss Pool Parent_" + R.CurrentLevelConfig().bossConfig.opponentName).AddComponent<OpponentPool>();
		bossPool.transform.parent = base.transform;
		bossPool.Initialize(R.CurrentLevelConfig().bossConfig);
		tutorialRestart.SetActive(R.InTutorial());
		tutorialGun.SetActive(value: false);
		tutorialBook.SetActive(value: false);
		spawnedBoss = false;
		moveTutorial.SetActive(value: false);
		GenerateInitialSegments();
		levelStarted = false;
	}

	public void BlockLevel()
	{
		levelBlocked = true;
		for (int i = 0; i < OpponentsManager.I.activeOpponents.Count; i++)
		{
			OpponentsManager.I.activeOpponents[i].movement.SetBack();
		}
		for (int j = 0; j < OpponentsManager.I.spawnOperations.Count; j++)
		{
			OpponentsManager.I.spawnOperations[j].movement -= MainManager.I.ScrollSpeed();
		}
		for (int k = 0; k < activeSegmentGates.Count; k++)
		{
			activeSegmentGates[k].transform.position += new Vector3(0f, 0f, MainManager.I.ScrollSpeed());
		}
		MainManager.I.distanceTraveled -= MainManager.I.ScrollSpeed();
	}

	public void GenerateInitialSegments()
	{
		for (int i = 0; i < R.ls.segmentGenerationAmount; i++)
		{
			GenerateNextSegment();
		}
	}

	public void GenerateNextSegment()
	{
		if (segmentCount >= R.CurrentLevelConfig().segmentSpawnParameters.Length)
		{
			return;
		}
		float num = R.CurrentLevelConfig().segmentLength;
		if (activeSegmentGates.Count > 0)
		{
			num += activeSegmentGates[activeSegmentGates.Count - 1].transform.position.z;
		}
		else if (segmentCount == 0)
		{
			if (R.InTutorial())
			{
				if (!R.failedAtTutorial)
				{
					num += R.ls.firstSegmentAddedDistance_tutorial;
				}
			}
			else
			{
				num += R.ls.FirstSegmentAddedDistanceFromStageID(Data.saveFile.currentGameSave.currentStage);
			}
		}
		if (segmentCount == 0)
		{
			levelStartingPos.transform.position = new Vector3(0f, 0f, num - R.CurrentLevelConfig().segmentLength);
		}
		SegmentGate segmentGate = DepoolSegmentGate();
		segmentGate.transform.position = new Vector3(0f, 0f, num);
		segmentGate.segment = segmentCount + 1;
		if (segmentCount == 32)
		{
			segmentGate.segment = 0;
		}
		if (R.InTutorial())
		{
			switch (segmentCount)
			{
			case 0:
				segmentGate.SetupEmpty();
				break;
			case 1:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 8f), 2);
				break;
			case 2:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 2);
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 26f), 2);
				break;
			case 3:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 3);
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(2f, 0f, 5f), 3);
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(-2f, 0f, 10f), 3);
				break;
			case 4:
				segmentGate.SetupItems(new string[2] { "gem_regen", "gem_armor" });
				break;
			case 5:
			{
				segmentGate.SetupEmpty();
				tutorialGun.SetActive(value: true);
				Vector3 position2 = segmentGate.transform.position;
				position2.z += gunOffset;
				float num3 = position2.z - PlayerMovement.I.transform.position.z;
				num3 *= R.gs.corridorScrollSpeedMultiplier;
				position2.z = PlayerMovement.I.transform.position.z + num3;
				tutorialGun.transform.position = position2;
				break;
			}
			case 6:
				segmentGate.SetupEmpty();
				break;
			case 7:
				segmentGate.SetupItems(new string[2] { "gem_damage", "gem_reload" });
				break;
			case 8:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 5);
				break;
			case 9:
				segmentGate.SetupItems(new string[2] { "gem_damage", "gem_reload" });
				break;
			case 10:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 6);
				break;
			case 11:
				segmentGate.SetupItems(new string[2] { "gem_damage", "gem_reload" });
				break;
			case 12:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 7);
				break;
			case 13:
				segmentGate.SetupItems(new string[2] { "gem_damage", "gem_reload" });
				break;
			case 14:
				segmentGate.SetupEmpty();
				SpawnTutorialGem(segmentGate.transform.position + new Vector3(0f, 0f, 0f), 6);
				break;
			case 15:
				segmentGate.SetupItems(new string[2] { "gem_damage", "gem_reload" });
				break;
			case 16:
			{
				segmentGate.SetupEmpty();
				OpponentBehavior opponentBehavior = bossPool.Depool();
				opponentBehavior.transform.position = new Vector3(0f, 0f, segmentGate.transform.position.z + bossOffset);
				opponentBehavior.Setup();
				OpponentsManager.I.activeOpponents.Add(opponentBehavior);
				GameObject obj = Object.Instantiate(R.ls.altar, null);
				Vector3 position = segmentGate.transform.position + new Vector3(0f, 0f, 0f);
				float num2 = segmentGate.transform.position.z + 13f - PlayerMovement.I.transform.position.z;
				num2 *= R.gs.corridorScrollSpeedMultiplier;
				position.z = PlayerMovement.I.transform.position.z + num2;
				obj.transform.position = position;
				segmentGate.SetupEmpty();
				obj.GetComponent<Altar>().SetupPrayer(MainManager.I.NextItemSprite(), MainManager.I.NextItemColor());
				break;
			}
			}
		}
		else if (segmentCount == R.CurrentLevelConfig().segmentSpawnParameters.Length - 1)
		{
			if (R.gs.customStart_segment == 33 && R.gs.customStart && Data.saveFile.currentGameSave.currentStage == R.gs.customStart_stage)
			{
				_ = R.customStartedInCatacombs;
			}
			segmentGate.SetupEmpty();
		}
		else
		{
			bool flag = false;
			for (int i = 0; i < R.ls.altarSegments.Length; i++)
			{
				if (segmentCount == R.ls.altarSegments[i])
				{
					GameObject obj2 = Object.Instantiate(R.ls.altar, null);
					Vector3 position3 = segmentGate.transform.position;
					float num4 = segmentGate.transform.position.z - PlayerMovement.I.transform.position.z;
					num4 *= R.gs.corridorScrollSpeedMultiplier;
					position3.z = PlayerMovement.I.transform.position.z + num4;
					obj2.transform.position = position3;
					segmentGate.SetupEmpty();
					obj2.GetComponent<Altar>().SetupPrayer(MainManager.I.NextItemSprite(), MainManager.I.NextItemColor());
					flag = true;
					break;
				}
				if (segmentCount == R.ls.altarSegments[i] + 1)
				{
					segmentGate.SetupEmpty();
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				for (int j = 0; j < R.ls.runeSegments.Length; j++)
				{
					if (segmentCount == R.ls.runeSegments[j])
					{
						I.currentRolledRunes.Clear();
						segmentGate.SetupRune();
						flag = true;
						break;
					}
				}
				if (!flag && MainManager.I.endlessLevel > 0)
				{
					for (int k = 0; k < R.ls.runeSegments_endlessLevel1.Length; k++)
					{
						if (segmentCount == R.ls.runeSegments_endlessLevel1[k])
						{
							segmentGate.SetupEndlessExtraRunes();
							flag = true;
							break;
						}
					}
					if (!flag && MainManager.I.endlessLevel > 1)
					{
						for (int l = 0; l < R.ls.runeSegments_endlessLevel2.Length; l++)
						{
							if (segmentCount == R.ls.runeSegments_endlessLevel2[l])
							{
								segmentGate.SetupEndlessExtraRunes();
								flag = true;
								break;
							}
						}
						if (!flag && MainManager.I.endlessLevel > 2)
						{
							for (int m = 0; m < R.ls.runeSegments_endlessLevel3.Length; m++)
							{
								if (segmentCount == R.ls.runeSegments_endlessLevel3[m])
								{
									segmentGate.SetupEndlessExtraRunes();
									flag = true;
									break;
								}
							}
							if (!flag && MainManager.I.endlessLevel > 3)
							{
								for (int n = 0; n < R.ls.runeSegments_endlessLevel4.Length; n++)
								{
									if (segmentCount == R.ls.runeSegments_endlessLevel4[n])
									{
										segmentGate.SetupEndlessExtraRunes();
										flag = true;
										break;
									}
								}
								if (!flag && MainManager.I.endlessLevel > 4)
								{
									for (int num5 = 0; num5 < R.ls.runeSegments_endlessLevel5.Length; num5++)
									{
										if (segmentCount == R.ls.runeSegments_endlessLevel5[num5])
										{
											segmentGate.SetupEndlessExtraRunes();
											flag = true;
											break;
										}
									}
								}
							}
						}
					}
				}
			}
			if (!flag)
			{
				segmentGate.SetupItems(R.RandomItemIDsFromPool(R.ls.gemItemPool, 2));
			}
		}
		if (R.CurrentLevelConfig().segmentSpawnParameters[segmentCount].segments.Length != 0)
		{
			SegmentConfig segmentConfig = R.CurrentLevelConfig().segmentSpawnParameters[segmentCount].segments[Random.Range(0, R.CurrentLevelConfig().segmentSpawnParameters[segmentCount].segments.Length)];
			if (Data.saveFile.currentGameSave.currentLevel == 0 && Data.saveFile.currentGameSave.currentStage > 0)
			{
				segmentConfig = R.ls.altLevel0SegmentSpawnParameters[segmentCount].segments[Random.Range(0, R.ls.altLevel0SegmentSpawnParameters[segmentCount].segments.Length)];
			}
			if (segmentConfig != null && (R.gs.customStart_segment != 33 || !R.gs.customStart || Data.saveFile.currentGameSave.currentStage != R.gs.customStart_stage || R.customStartedInCatacombs))
			{
				OpponentsManager.I.SpawnSegmentOpponents(segmentConfig, num, segmentCount);
			}
		}
		if (R.gs.gameMode != GameMode.art)
		{
			segmentCount++;
		}
	}

	public void TrySpawnBoss()
	{
		if (!spawnedBoss)
		{
			_ = R.CurrentLevelConfig().segmentLength;
			if (MainManager.I.currentSegment >= 31)
			{
				spawnedBoss = true;
				StartCoroutine(SpawnBossCoroutine());
			}
		}
	}

	public void SpawnBossInFrontOfPlayer()
	{
		float bossFightDistance = R.ls.bossFightDistance;
		OpponentBehavior opponentBehavior = bossPool.Depool();
		opponentBehavior.transform.position = new Vector3(0f, 0f, bossFightDistance);
		opponentBehavior.Setup();
		OpponentsManager.I.activeOpponents.Add(opponentBehavior);
	}

	private IEnumerator SpawnBossCoroutine()
	{
		yield return new WaitForSeconds(1f * Player.AccelerationInverseMult());
		float num = R.ls.bossSpawnDistance;
		if (R.gs.customStart && R.gs.customStart_stage == Data.saveFile.currentGameSave.currentStage)
		{
			switch (R.gs.customStart_segment)
			{
			case 33:
				num = 0f;
				break;
			case 32:
				num = R.ls.bossSpawnDistance / 4f * Player.Acceleration();
				break;
			case 31:
				num -= R.ls.bossSpawnDistance / 3f * Player.Acceleration();
				break;
			}
		}
		num += R.ls.bossFightDistance;
		OpponentBehavior opponentBehavior = bossPool.Depool();
		opponentBehavior.transform.position = new Vector3(0f, 0f, num);
		opponentBehavior.Setup();
		OpponentsManager.I.activeOpponents.Add(opponentBehavior);
	}

	private void SpawnTutorialGem(Vector3 pos, int id)
	{
		GameObject obj = Object.Instantiate(R.gs.priestGem, null);
		obj.transform.position = pos;
		PriestGem component = obj.GetComponent<PriestGem>();
		if (id <= 4)
		{
			component.Setup(R.ls.gemItemPool.items[id].ItemId);
		}
		else
		{
			component.Setup(R.ls.runeItemPool.items[id - 5].ItemId);
		}
		component.AppearAtADistance(18f);
	}

	public void SegmentRewardsUpdate()
	{
		for (int i = 0; i < activeSegmentGates.Count; i++)
		{
			activeSegmentGates[i].MoveUpdate();
		}
		for (int j = 0; j < activeSegmentGates.Count; j++)
		{
			activeSegmentGates[j].BoundUpdate();
		}
		if (levelBlocked)
		{
			return;
		}
		levelStartingPos.transform.position -= new Vector3(0f, 0f, MainManager.I.ScrollSpeed());
		if (PlayerMovement.I.transform.position.z >= levelStartingPos.transform.position.z && !levelStarted)
		{
			levelStarted = true;
			if (!R.InTutorial())
			{
				MusicManager.I.SetMusicAtCorrectTime();
			}
		}
	}

	private void FillSegmentGatePool()
	{
		for (int i = 0; i < 5; i++)
		{
			SegmentGate component = Object.Instantiate(segmentGateTemplate, base.transform).GetComponent<SegmentGate>();
			PoolSegmentGate(component);
		}
	}

	public void PoolSegmentGate(SegmentGate toPool)
	{
		toPool.gameObject.SetActive(value: false);
		segmentGatePool.Enqueue(toPool);
		if (activeSegmentGates.Contains(toPool))
		{
			activeSegmentGates.Remove(toPool);
		}
	}

	private SegmentGate DepoolSegmentGate()
	{
		if (segmentGatePool.Count < 1)
		{
			FillSegmentGatePool();
		}
		SegmentGate segmentGate = segmentGatePool.Dequeue();
		segmentGate.gameObject.SetActive(value: true);
		activeSegmentGates.Add(segmentGate);
		return segmentGate;
	}

	public void TryRemoveTutorialRestart()
	{
		tutorialRestart.SetActive(value: false);
	}

	public void HolyCollapse()
	{
		StartCoroutine(HolyCollapseCoroutine());
	}

	private IEnumerator HolyCollapseCoroutine()
	{
		CameraMovement.I.ShakeCamera(0.13f, 0.3f);
		ps_holyCollapse[0].Play();
		ps_holyCollapse[5].Play();
		yield return new WaitForSeconds(0.1f);
		ps_holyCollapse[1].Play();
		ps_holyCollapse[4].Play();
		OpponentsManager.I.HolyCollapseDamage(0, 1f);
		OpponentsManager.I.HolyCollapseDamage(5, 1f);
		yield return new WaitForSeconds(0.1f);
		ps_holyCollapse[2].Play();
		ps_holyCollapse[3].Play();
		OpponentsManager.I.HolyCollapseDamage(1, Player.HolyCollapseHasLessReduction() ? 0.75f : 0.5f);
		OpponentsManager.I.HolyCollapseDamage(4, Player.HolyCollapseHasLessReduction() ? 0.75f : 0.5f);
		yield return new WaitForSeconds(0.1f);
		OpponentsManager.I.HolyCollapseDamage(2, Player.HolyCollapseHasLessReduction() ? 0.5f : 0.25f);
		OpponentsManager.I.HolyCollapseDamage(3, Player.HolyCollapseHasLessReduction() ? 0.5f : 0.25f);
	}

	public void TryRerollGate()
	{
		if (Data.saveFile.currentGameSave.rerolls <= 0 || R.gs.gameMode == GameMode.demo)
		{
			return;
		}
		float num = 999f;
		int num2 = -1;
		for (int i = 0; i < activeSegmentGates.Count; i++)
		{
			if (!activeSegmentGates[i].toFade && !activeSegmentGates[i].entered)
			{
				if (activeSegmentGates[i].transform.position.z < num)
				{
					num2 = i;
				}
				if (activeSegmentGates[i].segment != 11)
				{
					_ = activeSegmentGates[i].segment;
					_ = 22;
				}
			}
		}
		if (num2 >= 0 && activeSegmentGates[num2].leftItemID.Contains("rune"))
		{
			activeSegmentGates[num2].SetupRune();
			Data.saveFile.currentGameSave.rerolls--;
			PlayerAnimation.I.PickupItem();
			SoundManager.PlaySound("Reroll");
			Analytics.CheckHasRerolledRuneGate();
		}
	}

	public void TutorialPanelSequence(int id)
	{
		StartCoroutine(TutorialPanelCoroutine(id));
	}

	private IEnumerator TutorialPanelCoroutine(int id)
	{
		switch (id)
		{
		case 1:
			yield return new WaitForSeconds(1f);
			MessageUI.I.DisplayTutorialPanel(2);
			break;
		case 2:
			yield return new WaitForSeconds(0f);
			MessageUI.I.DisplayTutorialPanel(3);
			break;
		case 3:
			yield return new WaitForSeconds(1.5f);
			MessageUI.I.DisplayTutorialPanel(4);
			break;
		case 4:
			yield return new WaitForSeconds(2.5f);
			MessageUI.I.DisplayTutorialPanel(5);
			break;
		case 5:
			yield return new WaitForSeconds(1f);
			MessageUI.I.DisplayTutorialPanel(6);
			break;
		case 9:
			yield return new WaitForSeconds(0f);
			MessageUI.I.DisplayTutorialPanel(7);
			break;
		case 10:
			yield return new WaitForSeconds(1.5f);
			MessageUI.I.DisplayTutorialPanel(8);
			break;
		case 11:
			yield return new WaitForSeconds(0f);
			MessageUI.I.DisplayTutorialPanel(9);
			break;
		case 13:
			yield return new WaitForSeconds(0f);
			MessageUI.I.DisplayTutorialPanel(10);
			break;
		}
	}
}
