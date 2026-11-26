using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

public class OpponentsManager : MonoBehaviour
{
	public static OpponentsManager I;

	public OpponentPool[] pools;

	public List<OpponentBehavior> activeOpponents;

	public List<OpponentBehavior> validOpponentsForBullets;

	public List<TrajectoryOpponentGroup> trajectoryOpponentGroups;

	[Header("Focus")]
	[SerializeField]
	private GameObject focusSignal;

	[Header("Lightning")]
	[SerializeField]
	private GameObject chainLightningTemplate;

	private Queue<ChainLightning> chainLightningPool;

	public List<ChainLightning> activeChainLightningList;

	public OpponentBehavior currentFocusTarget;

	private bool[][] spawnSlotChecks;

	private Vector2[][] spawnSlotPositions;

	public List<SpawnOperation> spawnOperations;

	[Header("ChargeSound")]
	[SerializeField]
	private AudioSource audioSource_epiphanyCries;

	[SerializeField]
	private float epiphanyCriesVolume;

	[SerializeField]
	private float epiphanyCriesTweenSpeed;

	private Dictionary<string, int> poolIndexByName = new Dictionary<string, int>();

	public float bossBulletBound;

	private string currentBossImpName;

	private string currentTrollName;

	public int[] killCountPerSegment;

	public int[] spawnCountPerSegment;

	private float bossImpPercent;

	private bool epiphanyCharging;

	private bool flip;

	public bool up;

	private bool bDance;

	private List<OpponentBehavior> spreadCandidates = new List<OpponentBehavior>();

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		GameObject gameObject = new GameObject("OpponentPoolsParent");
		gameObject.transform.parent = base.transform;
		activeOpponents = new List<OpponentBehavior>();
		OpponentConfig[] array = R.CurrentLevelConfig().UniqueOpponentConfigs();
		pools = new OpponentPool[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			GameObject obj = new GameObject("OpponentPool_" + array[i].opponentName);
			obj.transform.parent = gameObject.transform;
			OpponentPool opponentPool = obj.AddComponent<OpponentPool>();
			opponentPool.Initialize(array[i]);
			pools[i] = opponentPool;
			poolIndexByName.Add(array[i].opponentName, i);
		}
		activeChainLightningList = new List<ChainLightning>();
		chainLightningPool = new Queue<ChainLightning>();
		FillChainLightningPool();
		killCountPerSegment = new int[R.CurrentLevelConfig().segmentSpawnParameters.Length];
		spawnCountPerSegment = new int[R.CurrentLevelConfig().segmentSpawnParameters.Length];
		spawnOperations = new List<SpawnOperation>();
		validOpponentsForBullets = new List<OpponentBehavior>();
		trajectoryOpponentGroups = new List<TrajectoryOpponentGroup>();
		if (!R.InTutorial())
		{
			currentBossImpName = R.CurrentLevelConfig().segmentSpawnParameters[0].segments[0].bossImpParameters.opponent.opponentName;
			currentTrollName = R.CurrentLevelConfig().segmentSpawnParameters[0].segments[0].trollParameters.opponent.opponentName;
		}
	}

	public void OpponentsUpdate()
	{
		if (epiphanyCharging && Player.epiphanyT <= 0f)
		{
			epiphanyCharging = false;
		}
		for (int num = spawnOperations.Count - 1; num >= 0; num--)
		{
			if (spawnOperations[num].SpawnUpdate())
			{
				SpawnFromOperation(spawnOperations[num]);
			}
		}
		bossBulletBound = 0f;
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].pool.config.type == OpponentType.boss && MainManager.I.currentBoss == null && activeOpponents[i].health.hp > 0f)
			{
				bossBulletBound = activeOpponents[i].transform.position.z - 3.5f;
			}
			activeOpponents[i].BehaviorUpdate();
		}
		PickFocusTarget();
		if (Player.epiphanyT <= 0f)
		{
			audioSource_epiphanyCries.volume = 0f;
		}
	}

	public void OpponentsAnimationUpdate()
	{
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			activeOpponents[i].animation.AnimationUpdate();
		}
	}

	public void RefreshLists()
	{
		validOpponentsForBullets.Clear();
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			OpponentBehavior opponentBehavior = activeOpponents[i];
			if (!opponentBehavior.dead && !opponentBehavior.deathSequencePlaying && (!(Player.epiphanyT > 0f) || !(activeOpponents[i].transform.position.z > 38f)) && !(opponentBehavior.Health(base.transform.position.x).hp <= 0f) && !opponentBehavior.untargetable && (opponentBehavior.pool.config.type != OpponentType.boss || !(MainManager.I.currentBoss == null)) && !(opponentBehavior.transform.position.z < 2.1f) && !(opponentBehavior.transform.position.z > R.player.bulletBound) && (!(bossBulletBound > 0f) || !(opponentBehavior.transform.position.z > bossBulletBound)))
			{
				validOpponentsForBullets.Add(opponentBehavior);
			}
		}
		trajectoryOpponentGroups.Clear();
		BulletManager.I.DetermineTrajectoriesActivity();
		for (int j = 0; j < BulletManager.I.bulletTrajectories.Count; j++)
		{
			if (BulletManager.I.bulletTrajectories[j].active)
			{
				trajectoryOpponentGroups.Add(NewOpponentGroup(BulletManager.I.bulletTrajectories[j], unlimited: false));
			}
		}
	}

	private TrajectoryOpponentGroup NewOpponentGroup(BulletTrajectory trajectory, bool unlimited)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (OpponentLiesInTrajectory(validOpponentsForBullets[i], trajectory))
			{
				list.Add(i);
				if (list.Count > Player.Pierce() + 6 && !unlimited)
				{
					break;
				}
			}
		}
		int[] ids = list.ToArray();
		return new TrajectoryOpponentGroup(trajectory, ids, unlimited);
	}

	public TrajectoryOpponentGroup GetTrajectoryOpponentGroup(BulletTrajectory trajectory, bool unlimited)
	{
		for (int i = 0; i < trajectoryOpponentGroups.Count; i++)
		{
			if (trajectoryOpponentGroups[i].trajectory.RoughlyEquals(trajectory) && trajectoryOpponentGroups[i].unlimited == unlimited)
			{
				return trajectoryOpponentGroups[i];
			}
		}
		return NewOpponentGroup(trajectory, unlimited);
	}

	private bool OpponentLiesInTrajectory(OpponentBehavior opponent, BulletTrajectory trajectory)
	{
		if (trajectory.fromSide)
		{
			float num = Vector2.Distance(trajectory.origin, new Vector2(opponent.transform.position.x - opponent.bulletRange_width, opponent.transform.position.z));
			float num2 = Vector2.Distance(trajectory.origin, new Vector2(opponent.transform.position.x + opponent.bulletRange_width, opponent.transform.position.z));
			float num3 = ((num < num2) ? num : num2);
			Vector2 vector = trajectory.origin + trajectory.projectedPos * num3;
			if (Mathf.Abs(opponent.transform.position.x - vector.x) <= opponent.bulletRange_width + trajectory.size * 0.13f)
			{
				return Mathf.Abs(opponent.transform.position.z - vector.y) <= opponent.bulletRange_length;
			}
			return false;
		}
		return Mathf.Abs(opponent.transform.position.x - trajectory.origin.x) <= opponent.bulletRange_width + trajectory.size * 0.13f;
	}

	private OpponentPool PoolByName(string opponentName)
	{
		return pools[poolIndexByName[opponentName]];
	}

	public void ResetBossImps()
	{
		bossImpPercent = 0f;
	}

	public void TryIncreaseBossImps(int segmentID)
	{
		if (!R.InTutorial() && (Data.saveFile.currentGameSave.currentStage != 0 || segmentID >= 6))
		{
			float num = (float)killCountPerSegment[segmentID] / (float)spawnCountPerSegment[segmentID];
			if (num >= 0.999f)
			{
				bossImpPercent += 30f;
			}
			else if (num >= 0.9f)
			{
				bossImpPercent += 5f;
			}
			else if (num < 0.5f)
			{
				bossImpPercent -= 10f;
			}
			else if (num < 0.3f)
			{
				bossImpPercent -= 30f;
			}
		}
	}

	public void SpawnSegmentOpponents(SegmentConfig config, float gateZ, int segmentID)
	{
		float startZ = gateZ - R.TotalSpawnAreaLength() - R.ls.opponentDistanceFromSegmentEnd;
		ResetSpawnSlots(startZ);
		bool flag = false;
		if (!R.InTutorial())
		{
			for (int i = 0; i < R.ls.altarSegments.Length; i++)
			{
				if (segmentID == R.ls.altarSegments[i] + 1)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			if (MainManager.I.currentSegment < 14)
			{
				SpawnEpiphanyMobs(startZ, 11);
			}
			else
			{
				SpawnEpiphanyMobs(startZ, 22);
			}
		}
		else
		{
			SpawnAllFromConfig(config, gateZ, segmentID, 0f);
		}
	}

	private void SpawnEpiphanyMobs(float startZ, int segmentID)
	{
		SegmentSpawnParameters obj = ((segmentID == 11) ? R.CurrentLevelConfig().epiphanySegments_11[Random.Range(0, R.CurrentLevelConfig().epiphanySegments_11.Length)] : R.CurrentLevelConfig().epiphanySegments_22[Random.Range(0, R.CurrentLevelConfig().epiphanySegments_22.Length)]);
		SegmentConfig config = obj.segments[0];
		SpawnAllFromConfig(config, startZ, segmentID, 3f);
		ResetSpawnSlots(startZ);
		float num = R.CurrentLevelConfig().segmentLength - R.ls.opponentDistanceFromSegmentEnd - R.ls.opponentDistanceFromSegmentStart;
		config = obj.segments[1];
		SpawnAllFromConfig(config, startZ, segmentID, 3f + num);
		ResetSpawnSlots(startZ);
		config = obj.segments[2];
		SpawnAllFromConfig(config, startZ, segmentID, 3f + num * 2f);
	}

	private void SpawnAllFromConfig(SegmentConfig config, float gateZ, int segmentID, float offset)
	{
		bool flag = Random.Range(0, 2) == 0;
		if (R.InTutorial())
		{
			flag = false;
		}
		if (config.priestParameters != null && config.priestParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.priestParameters, segmentID, offset, flag);
		}
		for (int i = 0; i < config.opponentSpawnParameters.Length; i++)
		{
			if (!(config.opponentSpawnParameters[i].opponent.opponentName == "Flea") && !(config.opponentSpawnParameters[i].opponent.opponentName == "Centaur"))
			{
				SpawnAllOpponentsFromConfig(config.opponentSpawnParameters[i], segmentID, offset, flag);
			}
		}
		if (config.trollParameters != null && config.trollParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.trollParameters, segmentID, offset, flag);
		}
		if (config.gruntParameters != null && config.gruntParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.gruntParameters, segmentID, offset, flag);
		}
		if (config.markImpParameters != null && config.markImpParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.markImpParameters, segmentID, offset, flag);
		}
		if (config.goldenImpParameters != null && config.goldenImpParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.goldenImpParameters, segmentID, offset, flag);
		}
		for (int j = 0; j < config.opponentSpawnParameters.Length; j++)
		{
			if (!(config.opponentSpawnParameters[j].opponent.opponentName != "Centaur"))
			{
				SpawnAllOpponentsFromConfig(config.opponentSpawnParameters[j], segmentID, offset, flag);
			}
		}
		if (config.bossImpParameters != null && config.bossImpParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.bossImpParameters, segmentID, offset, flag);
		}
		if (config.impParameters != null && config.impParameters.opponent != null)
		{
			SpawnAllOpponentsFromConfig(config.impParameters, segmentID, offset, flag);
		}
		for (int k = 0; k < config.opponentSpawnParameters.Length; k++)
		{
			if (!(config.opponentSpawnParameters[k].opponent.opponentName != "Flea"))
			{
				SpawnAllOpponentsFromConfig(config.opponentSpawnParameters[k], segmentID, offset, flag);
			}
		}
	}

	private void ResetSpawnSlots(float startZ)
	{
		spawnSlotChecks = new bool[R.ls.opponentSpawnIncrementCount][];
		spawnSlotPositions = new Vector2[R.ls.opponentSpawnIncrementCount][];
		for (int i = 0; i < R.ls.opponentSpawnIncrementCount; i++)
		{
			spawnSlotChecks[i] = new bool[R.ls.opponentSlotsAmount];
			spawnSlotPositions[i] = new Vector2[R.ls.opponentSlotsAmount];
			float y = startZ + (float)i * R.SpawnIncrementLength();
			for (int j = 0; j < R.ls.opponentSlotsAmount; j++)
			{
				spawnSlotPositions[i][j].y = y;
				float x = R.SpawnSlotXPos(j);
				spawnSlotPositions[i][j].x = x;
			}
		}
	}

	private void SpawnAllOpponentsFromConfig(OpponentSpawnParameters parameters, int segmentID, float offset = 0f, bool flip = false)
	{
		if (parameters.opponent == null)
		{
			return;
		}
		if (parameters.forcedSpawnRanges.Length != 0)
		{
			for (int i = 0; i < parameters.forcedSpawnRanges.Length; i++)
			{
				for (int j = 0; j < parameters.forcedSpawnRanges[i].amount; j++)
				{
					List<int> list = new List<int>();
					int num = parameters.forcedSpawnRanges[i].range.y + 1 - parameters.forcedSpawnRanges[i].range.x;
					if (num <= 0)
					{
						Debug.LogError("Forced spawned range is null or negative!");
						return;
					}
					for (int k = 0; k < num; k++)
					{
						list.Add(parameters.forcedSpawnRanges[i].range.x + k);
					}
					List<int> list2 = list.OrderBy((int x) => Random.value).ToList();
					List<int> list3 = new List<int>();
					if (parameters.forcedSpawnRanges[i].slot0)
					{
						if (flip && parameters.opponent.size == 1)
						{
							list3.Add(5);
						}
						else if (flip && parameters.opponent.size == 2)
						{
							list3.Add(4);
						}
						else
						{
							list3.Add(0);
						}
					}
					if (parameters.forcedSpawnRanges[i].slot1)
					{
						if (flip && parameters.opponent.size == 1)
						{
							list3.Add(4);
						}
						else if (flip && parameters.opponent.size == 2)
						{
							list3.Add(3);
						}
						else
						{
							list3.Add(1);
						}
					}
					if (parameters.forcedSpawnRanges[i].slot2)
					{
						if (flip && parameters.opponent.size == 1)
						{
							list3.Add(3);
						}
						else
						{
							list3.Add(2);
						}
					}
					if (parameters.forcedSpawnRanges[i].slot3)
					{
						if (flip && parameters.opponent.size == 1)
						{
							list3.Add(2);
						}
						else if (flip && parameters.opponent.size == 2)
						{
							list3.Add(1);
						}
						else
						{
							list3.Add(3);
						}
					}
					if (parameters.forcedSpawnRanges[i].slot4)
					{
						if (flip && parameters.opponent.size == 1)
						{
							list3.Add(1);
						}
						else if (flip && parameters.opponent.size == 2)
						{
							list3.Add(0);
						}
						else
						{
							list3.Add(4);
						}
					}
					if (parameters.forcedSpawnRanges[i].slot5)
					{
						if (flip)
						{
							list3.Add(0);
						}
						else
						{
							list3.Add(5);
						}
					}
					for (int num2 = 0; num2 < list2.Count && !TrySpawnOpponent(parameters.opponent, list2[num2], list3.ToArray(), segmentID, offset); num2++)
					{
					}
				}
			}
		}
		if (!parameters.SpawnsByCurve())
		{
			return;
		}
		float num3 = 0f;
		for (int num4 = 0; num4 < R.ls.opponentSpawnIncrementCount; num4++)
		{
			float num5 = (float)num4 / (float)R.ls.opponentSpawnIncrementCount;
			float num6 = parameters.amounts.x + (parameters.amounts.y - parameters.amounts.x) * num5;
			for (num3 += num6; num3 >= 1f; num3--)
			{
				TrySpawnOpponent(parameters.opponent, num4, new int[0], segmentID, offset);
			}
		}
	}

	private bool TrySpawnOpponent(OpponentConfig config, int increment, int[] slots, int segmentID, float offset = 0f)
	{
		if (!R.InTutorial())
		{
			for (int i = 0; i < R.ls.altarSegments.Length; i++)
			{
				if (segmentID == R.ls.altarSegments[i] && increment > R.ls.maxSpawnIncrementBeforeAltar)
				{
					return false;
				}
			}
		}
		List<int> list = new List<int>();
		for (int j = 0; j < R.ls.opponentSlotsAmount; j++)
		{
			if ((config.size > 1 && j >= 5) || increment >= spawnSlotChecks.Length || j >= R.ls.opponentSlotsAmount || spawnSlotChecks[increment][j] || (config.size > 1 && (spawnSlotChecks[increment][j + 1] || (increment < R.ls.opponentSpawnIncrementCount - 1 && (spawnSlotChecks[increment + 1][j] || spawnSlotChecks[increment + 1][j + 1])))))
			{
				continue;
			}
			if (slots.Length != 0)
			{
				bool flag = false;
				for (int k = 0; k < slots.Length; k++)
				{
					if (slots[k] == j)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			list.Add(j);
		}
		if (list.Count < 1)
		{
			return false;
		}
		int num = list[Random.Range(0, list.Count)];
		spawnSlotChecks[increment][num] = true;
		if (config.lockedVerticalIncrements > 0)
		{
			for (int l = 0; l < config.lockedVerticalIncrements; l++)
			{
				if (config.locksInBack && increment + l < spawnSlotChecks.Length)
				{
					spawnSlotChecks[increment + l][num] = true;
					if (config.size == 2)
					{
						spawnSlotChecks[increment + l][num + 1] = true;
					}
				}
				if (config.locksInFront && increment - l >= 0)
				{
					spawnSlotChecks[increment - l][num] = true;
					if (config.size == 2)
					{
						spawnSlotChecks[increment - l][num + 1] = true;
					}
				}
			}
		}
		if (config.locksAllSlotsOnLine)
		{
			for (int m = 0; m < R.ls.opponentSlotsAmount; m++)
			{
				spawnSlotChecks[increment][m] = true;
			}
		}
		else if (config.opponentName == "Gargoyle")
		{
			if (num > 0)
			{
				spawnSlotChecks[increment][num - 1] = true;
			}
			if (num < 5)
			{
				spawnSlotChecks[increment][num + 1] = true;
			}
		}
		if (config.size == 2)
		{
			spawnSlotChecks[increment][num + 1] = true;
			if (increment < R.ls.opponentSpawnIncrementCount - 1)
			{
				spawnSlotChecks[increment + 1][num] = true;
				spawnSlotChecks[increment][num + 1] = true;
			}
		}
		float num2 = spawnSlotPositions[increment][num].x;
		float num3 = spawnSlotPositions[increment][num].y;
		if (config.size == 2)
		{
			num2 += R.SpawnSlotSize() / 2f;
			num3 += R.SpawnIncrementLength() / 2f;
		}
		if (config.size == 6)
		{
			num2 += R.SpawnSlotSize() * 2.5f;
			num3 += R.SpawnIncrementLength() / 2f;
			for (int n = 0; n < 6; n++)
			{
				spawnSlotChecks[increment][n] = true;
			}
		}
		if (config.opponentName == "Flea")
		{
			Vector2 vector = new Vector2((0f - R.SpawnSlotSize()) / 4f, (0f - R.SpawnSlotSize()) / 4f);
			if (Random.Range(0, 3) == 0)
			{
				SpawnOpponent(config, num2 + vector.x, num3 + vector.y, segmentID, offset, increment, num);
			}
			vector.x = R.SpawnSlotSize() / 4f;
			if (Random.Range(0, 3) == 0)
			{
				SpawnOpponent(config, num2 + vector.x, num3 + vector.y, segmentID, offset, increment, num);
			}
			vector.y = R.SpawnSlotSize() / 4f;
			if (Random.Range(0, 3) == 0)
			{
				SpawnOpponent(config, num2 + vector.x, num3 + vector.y, segmentID, offset, increment, num);
			}
			vector.x = (0f - R.SpawnSlotSize()) / 4f;
			if (Random.Range(0, 3) == 0)
			{
				SpawnOpponent(config, num2 + vector.x, num3 + vector.y, segmentID, offset, increment, num);
			}
			return true;
		}
		SpawnOpponent(config, num2, num3, segmentID, offset, increment, num);
		return true;
	}

	public void SpawnOpponent(OpponentConfig config, float xPos, float zPos, int segmentID, float offset = 0f, int increment = -1, int slot = -1, bool insert = false)
	{
		if (zPos + offset < 60f)
		{
			SpawnOpponentDirectly(config, xPos, zPos, segmentID, offset, increment, slot, insert);
		}
		else
		{
			spawnOperations.Add(new SpawnOperation(config, new Vector3(xPos, 0f, zPos + offset), segmentID, slot, increment, insert));
		}
	}

	public OpponentBehavior SpawnOpponentDirectly(OpponentConfig config, float xPos, float zPos, int segmentID, float offset = 0f, int increment = -1, int slot = -1, bool insert = false)
	{
		string opponentName = config.opponentName;
		if (config.type == OpponentType.goldenImp && Player.GoldenImpsToMark())
		{
			opponentName = "MarkImp";
		}
		else if (config.type == OpponentType.markImp && Player.MarkImpsToGolden())
		{
			opponentName = "GoldenImp";
		}
		OpponentBehavior opponentBehavior = PoolByName(opponentName).Depool();
		opponentBehavior.transform.position = new Vector3(xPos, 0f, zPos + offset);
		opponentBehavior.segmentID = segmentID;
		opponentBehavior.slotID = slot;
		opponentBehavior.incrementID = increment;
		opponentBehavior.Setup();
		if (segmentID > 0 && segmentID < spawnCountPerSegment.Length)
		{
			spawnCountPerSegment[segmentID]++;
		}
		if (insert)
		{
			opponentBehavior.inserted = true;
			activeOpponents.Insert(0, opponentBehavior);
		}
		else
		{
			activeOpponents.Add(opponentBehavior);
		}
		return opponentBehavior;
	}

	public void SpawnFromOperation(SpawnOperation operation)
	{
		if (!spawnOperations.Contains(operation))
		{
			Debug.LogError("Should not try to spawn operation that is not in the list!");
			return;
		}
		string text = operation.config.opponentName;
		if (operation.config.type == OpponentType.goldenImp || operation.config.type == OpponentType.markImp)
		{
			bool flag = false;
			for (int i = 0; i < Data.saveFile.currentGameSave.mercenaries.Count; i++)
			{
				if (Random.Range(0, 20) == 0)
				{
					text = Data.saveFile.currentGameSave.mercenaries[i];
					flag = true;
					break;
				}
				bool flag2 = false;
				switch (Data.saveFile.currentGameSave.mercenaries[i])
				{
				case "Imp_Mercenary_Beast":
					if (Data.saveFile.drawnTrivia.Contains("M3"))
					{
						flag2 = true;
					}
					break;
				case "Imp_Mercenary_Bishop":
					if (Data.saveFile.drawnTrivia.Contains("M4"))
					{
						flag2 = true;
					}
					break;
				case "Imp_Mercenary_Bombastic":
					if (Data.saveFile.drawnTrivia.Contains("M1"))
					{
						flag2 = true;
					}
					break;
				case "Imp_Mercenary_Brawler":
					if (Data.saveFile.drawnTrivia.Contains("M6"))
					{
						flag2 = true;
					}
					break;
				case "Imp_Mercenary_Burner":
					if (Data.saveFile.drawnTrivia.Contains("M5"))
					{
						flag2 = true;
					}
					break;
				case "Imp_Mercenary_Bone":
					if (Data.saveFile.drawnTrivia.Contains("M2"))
					{
						flag2 = true;
					}
					break;
				}
				if (flag2 && Random.Range(0, 20) == 0)
				{
					text = Data.saveFile.currentGameSave.mercenaries[i];
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (text == "GoldenImp" && Player.GoldenImpsToMark())
				{
					text = "MarkImp";
				}
				else if (Player.MarkImpsToGolden())
				{
					text = "GoldenImp";
				}
			}
		}
		else if (bossImpPercent > 0f && operation.segmentID != 11 && operation.segmentID != 22 && operation.config.type == OpponentType.imp && (float)Random.Range(0, 100) < bossImpPercent)
		{
			text = currentBossImpName;
		}
		if (operation.config.type == OpponentType.grunt)
		{
			if (R.LevelIsInHistoricalOrder() && Random.Range(0, 8) == 0)
			{
				text = currentTrollName;
			}
			if (Data.saveFile.currentGameSave.currentLevel == 1)
			{
				if (Data.saveFile.drawnTrivia.Contains("B2") && Random.Range(0, 4) == 0)
				{
					text = "Grunt_Shielded";
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 4)
			{
				if (Data.saveFile.drawnTrivia.Contains("D2") && Random.Range(0, 4) == 0)
				{
					text = "Grunt_FireCharge";
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 3)
			{
				if (Data.saveFile.drawnTrivia.Contains("E11") && Random.Range(0, 4) == 0)
				{
					text = "Grunt_Lance";
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 5 && Data.saveFile.drawnTrivia.Contains("O5") && Random.Range(0, 4) == 0)
			{
				switch (Random.Range(0, 5))
				{
				case 0:
					text = "Grunt_Lance";
					break;
				case 1:
					text = "Grunt_FireCharge";
					break;
				case 2:
					text = "Grunt_Eater";
					break;
				case 3:
					text = "Grunt_Shielded";
					break;
				case 4:
					text = "Grunt";
					break;
				}
			}
		}
		if (operation.config.type == OpponentType.troll)
		{
			if (Data.saveFile.currentGameSave.currentLevel == 0)
			{
				if (Data.saveFile.drawnTrivia.Contains("A6") && Random.Range(0, 4) == 0)
				{
					text = "Troll_Buff";
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 2)
			{
				if (Data.saveFile.drawnTrivia.Contains("C3") && Random.Range(0, 4) == 0)
				{
					text = "Troll_Oil";
				}
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 5 && Data.saveFile.drawnTrivia.Contains("O5") && Random.Range(0, 4) == 0)
			{
				switch (Random.Range(0, 5))
				{
				case 0:
					text = "Troll_Oil";
					break;
				case 1:
					text = "Troll_Buff";
					break;
				case 2:
					text = "Troll_Plague";
					break;
				case 3:
					text = "Troll";
					break;
				case 4:
					text = "Troll_Sidewalk";
					break;
				}
			}
		}
		OpponentBehavior opponentBehavior = PoolByName(text).Depool();
		opponentBehavior.transform.position = new Vector3(operation.pos.x, 0f, operation.pos.z - operation.movement);
		opponentBehavior.segmentID = operation.segmentID;
		opponentBehavior.slotID = operation.slot;
		opponentBehavior.incrementID = operation.increment;
		opponentBehavior.Setup();
		if (operation.segmentID > 0 && operation.segmentID < spawnCountPerSegment.Length)
		{
			spawnCountPerSegment[operation.segmentID]++;
		}
		if (epiphanyCharging && (operation.segmentID == 11 || operation.segmentID == 22))
		{
			opponentBehavior.movement.chargeDistance = 200f;
			opponentBehavior.movement.chargeMultiplierBonus = R.CurrentLevelConfig().epiphanyChargeMultiplier;
		}
		if (operation.insert)
		{
			activeOpponents.Insert(0, opponentBehavior);
		}
		else
		{
			activeOpponents.Add(opponentBehavior);
		}
		spawnOperations.Remove(operation);
	}

	public void SpawnTeleportImps(int increment, int slot, int segment, float zPos, OpponentConfig config)
	{
		if (slot < 5)
		{
			TrySpawnExtraOpponent(config, increment, new int[1] { slot + 1 }, segment, zPos, 0f);
		}
		if (slot > 0)
		{
			TrySpawnExtraOpponent(config, increment, new int[1] { slot - 1 }, segment, zPos, 0f);
		}
		TrySpawnExtraOpponent(config, increment - 1, new int[1] { slot }, segment, zPos, 0f - R.SpawnIncrementLength());
		TrySpawnExtraOpponent(config, increment + 1, new int[1] { slot }, segment, zPos, R.SpawnIncrementLength());
	}

	public void TrySpawnOpponentInFrontOfSlot(int increment, int slot, int segment, float zPos, OpponentConfig config)
	{
		List<int> list = new List<int>();
		list.Add(slot);
		if (slot < 5)
		{
			list.Add(slot + 1);
		}
		if (slot > 0)
		{
			list.Add(slot - 1);
		}
		if (list.Count > 0)
		{
			int index = Random.Range(0, list.Count);
			float num = R.SpawnSlotXPos(list[index]);
			FXManager.PlayFX("PriestSummon", new Vector3(num, 0f, zPos - 0.5f));
			SpawnOpponent(config, num, zPos, segment, 0f - R.SpawnIncrementLength(), increment, slot, insert: true);
		}
	}

	private void TrySpawnExtraOpponent(OpponentConfig config, int increment, int[] slots, int segment, float zPos, float offset)
	{
		int num = slots[Random.Range(0, slots.Length)];
		bool flag = true;
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].incrementID == increment && activeOpponents[i].slotID == num && activeOpponents[i].incrementID == increment)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			SpawnOpponent(config, R.SpawnSlotXPos(num), zPos, segment, offset, increment, num, insert: true);
		}
	}

	public void KillAllOpponents()
	{
		if (activeOpponents.Count < 1)
		{
			return;
		}
		for (int num = activeOpponents.Count - 1; num >= 0; num--)
		{
			if (activeOpponents[num].pool.config.type != OpponentType.boss)
			{
				activeOpponents[num].Die();
			}
		}
	}

	public void KillAllOpponentsInSegment(int segment)
	{
		if (activeOpponents.Count < 1)
		{
			return;
		}
		for (int num = activeOpponents.Count - 1; num >= 0; num--)
		{
			if (activeOpponents[num].pool.config.type != OpponentType.boss && activeOpponents[num].segmentID == segment)
			{
				activeOpponents[num].Die();
			}
		}
	}

	public List<OpponentBehavior> OpponentsInRevengeRange()
	{
		List<OpponentBehavior> list = new List<OpponentBehavior>();
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (validOpponentsForBullets[i].untargetable)
			{
				continue;
			}
			if (validOpponentsForBullets[i].pool.config.type == OpponentType.boss)
			{
				if (MainManager.I.gameState == GameState.boss)
				{
					list.Add(validOpponentsForBullets[i]);
				}
			}
			else if (!(validOpponentsForBullets[i].transform.position.z < 2f) && !(validOpponentsForBullets[i].health.hp <= 0f) && !(validOpponentsForBullets[i].transform.position.z > Player.RevengeRange()))
			{
				list.Add(validOpponentsForBullets[i]);
			}
		}
		return list;
	}

	public OpponentBehavior BestAvengeOpponent(OpponentBehavior ignored)
	{
		float num = 0f;
		int num2 = -1;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (validOpponentsForBullets[i] == ignored)
			{
				continue;
			}
			if (validOpponentsForBullets[i].pool.config.type == OpponentType.boss)
			{
				if (!(MainManager.I.bossT <= 0f))
				{
					return validOpponentsForBullets[i];
				}
			}
			else if (!(validOpponentsForBullets[i].transform.position.z > Player.AvengeRange()) && !(validOpponentsForBullets[i].transform.position.z < 2f))
			{
				if (validOpponentsForBullets[i].pool.config.opponentName.Contains("Priest"))
				{
					return validOpponentsForBullets[i];
				}
				if (!(validOpponentsForBullets[i].health.maxHp <= num))
				{
					num = validOpponentsForBullets[i].health.maxHp;
					num2 = i;
				}
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return validOpponentsForBullets[num2];
	}

	public void EpiphanyCharge()
	{
		bDance = false;
		StartCoroutine(EpiphanyChargeCoroutine());
	}

	public void ResetEpiphanyCharge()
	{
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			for (int j = 0; j < R.ls.altarSegments.Length; j++)
			{
				if (activeOpponents[i].segmentID == R.ls.altarSegments[j] + 1)
				{
					activeOpponents[i].movement.chargeDistance = 0f;
					activeOpponents[i].movement.chargeMultiplierBonus = 0f;
					break;
				}
			}
		}
	}

	private IEnumerator EpiphanyChargeCoroutine()
	{
		yield return new WaitForSeconds(0.5f);
		float endValue = Data.saveFile.sfxVolume * Data.saveFile.masterVolume * epiphanyCriesVolume;
		audioSource_epiphanyCries.DOFade(endValue, epiphanyCriesTweenSpeed);
		epiphanyCharging = true;
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			for (int j = 0; j < R.ls.altarSegments.Length; j++)
			{
				if (activeOpponents[i].segmentID == R.ls.altarSegments[j] + 1)
				{
					activeOpponents[i].movement.chargeDistance = 200f;
					activeOpponents[i].movement.chargeMultiplierBonus = R.CurrentLevelConfig().epiphanyChargeMultiplier;
					break;
				}
			}
		}
		StartCoroutine(ChargeAnimationCoroutine());
	}

	private IEnumerator ChargeAnimationCoroutine()
	{
		flip = false;
		while (MainManager.I.gameState == GameState.pause)
		{
			yield return new WaitForEndOfFrame();
		}
		yield return new WaitForSeconds(1f);
		for (int i = 0; i < 7; i++)
		{
			AllOpponentsChargeDance();
			float elapser = 0f;
			while (elapser < 1.75f)
			{
				while (MainManager.I.gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
		}
	}

	private void AllOpponentsChargeDance()
	{
		flip = !flip;
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			activeOpponents[i].animation.flipChargeDance = flip;
			activeOpponents[i].animation.ChargeDance();
		}
	}

	public void DropDance()
	{
		if (R.InTutorial())
		{
			return;
		}
		if (Data.saveFile.currentGameSave.currentLevel == 1 && !bDance)
		{
			StartCoroutine(BDropDanceCoroutine());
			return;
		}
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].segmentID == MainManager.I.currentSegment && !activeOpponents[i].pool.config.doNotDance)
			{
				activeOpponents[i].animation.Dance();
			}
		}
	}

	private IEnumerator BDropDanceCoroutine()
	{
		bDance = true;
		up = false;
		for (int i = 0; i < 40; i++)
		{
			for (int j = 0; j < activeOpponents.Count; j++)
			{
				if (activeOpponents[j].segmentID == MainManager.I.currentSegment)
				{
					if (up)
					{
						activeOpponents[j].animation.DanceUp();
					}
					else
					{
						activeOpponents[j].animation.Dance();
					}
				}
			}
			yield return new WaitForSeconds(3.85f);
			up = !up;
		}
	}

	public void BossCharge()
	{
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].pool.config.type != OpponentType.boss)
			{
				activeOpponents[i].movement.chargeDistance = 200f;
				activeOpponents[i].movement.chargeMultiplierBonus = 1f;
			}
		}
	}

	public void ChargeAllImpsInSegment(int segment)
	{
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].pool.config.type != OpponentType.boss && activeOpponents[i].segmentID == segment && !(activeOpponents[i].pool.config.opponentName != "Imp_Scarce"))
			{
				activeOpponents[i].movement.chargeDistance = 200f;
				activeOpponents[i].movement.chargeMultiplierBonus = 1f;
			}
		}
	}

	public int NearestSerfDashSlot(int segment, int slot, int increment)
	{
		int num = -1;
		List<int> list = new List<int>();
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].segmentID != segment)
			{
				continue;
			}
			if (activeOpponents[i].incrementID == increment)
			{
				list.Add(activeOpponents[i].slotID);
				if (activeOpponents[i].CurrentSize() > 1)
				{
					list.Add(activeOpponents[i].slotID + 1);
				}
			}
			if (!(activeOpponents[i].transform.position.z < 3f) && !(activeOpponents[i].pool.config.opponentName != "Priest_Monk") && num == -1)
			{
				num = activeOpponents[i].slotID;
			}
		}
		if (num == -1)
		{
			return slot;
		}
		int num2 = -1;
		num2 = ((slot == num || slot == num - 1 || slot == num + 1) ? num : ((num <= slot) ? (slot - 1) : (slot + 1)));
		if (num2 == -1 || list.Contains(num2))
		{
			return slot;
		}
		return num2;
	}

	public void DashBestSerfToProtectMonk(OpponentBehavior monkBehavior)
	{
		float num = 999f;
		int num2 = -1;
		int num3 = 10;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (!(validOpponentsForBullets[i].pool.config.opponentName != "Imp_Scarce") && !(validOpponentsForBullets[i].transform.position.z >= monkBehavior.transform.position.z) && validOpponentsForBullets[i].slotID != monkBehavior.slotID)
			{
				int num4 = Mathf.Abs(validOpponentsForBullets[i].slotID - monkBehavior.slotID);
				if (num4 <= num3)
				{
					num3 = num4;
				}
			}
		}
		for (int j = 0; j < validOpponentsForBullets.Count; j++)
		{
			if (!(validOpponentsForBullets[j].pool.config.opponentName != "Imp_Scarce") && !(validOpponentsForBullets[j].transform.position.z >= monkBehavior.transform.position.z) && validOpponentsForBullets[j].slotID != monkBehavior.slotID && Mathf.Abs(validOpponentsForBullets[j].slotID - monkBehavior.slotID) <= num3)
			{
				float num5 = Vector3.Distance(validOpponentsForBullets[j].transform.position, PlayerMovement.I.transform.position);
				if (!(num5 > num) && (validOpponentsForBullets[j].health as OpponentHealth_DashToMonk).CanDash())
				{
					num = num5;
					num2 = j;
				}
			}
		}
		if (num2 >= 0)
		{
			(validOpponentsForBullets[num2].health as OpponentHealth_DashToMonk).DashToMonk();
		}
	}

	public int BestFleeAdjacentSlot(int segment, int slot, int increment, float zPos)
	{
		bool flag = slot > 0;
		bool flag2 = slot < 5;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (validOpponentsForBullets[i].segmentID != segment)
			{
				continue;
			}
			if (validOpponentsForBullets[i].incrementID == increment)
			{
				if (validOpponentsForBullets[i].slotID == slot + 1)
				{
					flag2 = false;
				}
				else if (validOpponentsForBullets[i].slotID == slot - 1)
				{
					flag = false;
				}
				if (!flag2 && !flag)
				{
					return slot;
				}
			}
			if ((validOpponentsForBullets[i].movement is OpponentMovement_WithCorridor || validOpponentsForBullets[i].pool.config.opponentName == "Undertaker") && (validOpponentsForBullets[i].slotID + 1 < slot || validOpponentsForBullets[i].slotID > slot) && validOpponentsForBullets[i].transform.position.z + 5f > zPos && validOpponentsForBullets[i].transform.position.z - 1f < zPos)
			{
				if (validOpponentsForBullets[i].slotID + 1 < slot)
				{
					flag = false;
				}
				else
				{
					flag2 = false;
				}
			}
			if (!flag2 && !flag)
			{
				return slot;
			}
		}
		if (flag && !flag2)
		{
			return slot - 1;
		}
		if (!flag & flag2)
		{
			return slot + 1;
		}
		float num = Mathf.Abs(R.SpawnSlotXPos(slot) - PlayerMovement.I.transform.position.x);
		int num2 = 0;
		if (num > 0.25f)
		{
			num2 = ((R.SpawnSlotXPos(slot) < PlayerMovement.I.transform.position.x) ? 1 : 2);
		}
		switch (num2)
		{
		case 0:
			if (Random.Range(0, 2) != 0)
			{
				return slot - 1;
			}
			return slot + 1;
		default:
			return slot - 1;
		case 2:
			return slot + 1;
		}
	}

	public int NearestSwarmDashSlot(int segment, int slot, int increment)
	{
		bool flag = slot > 0;
		bool flag2 = slot < 5;
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			if (activeOpponents[i].segmentID == segment && activeOpponents[i].incrementID == increment)
			{
				if (activeOpponents[i].slotID == slot + 1)
				{
					flag2 = false;
				}
				else if (activeOpponents[i].slotID == slot - 1)
				{
					flag = false;
				}
				if (!flag2 && !flag)
				{
					return slot;
				}
			}
		}
		if (flag & flag2)
		{
			if (Random.Range(0, 2) != 0)
			{
				return slot + 1;
			}
			return slot - 1;
		}
		if (flag)
		{
			return slot - 1;
		}
		return slot + 1;
	}

	public void RefreshAllOpponentsHPDisplay()
	{
		for (int i = 0; i < activeOpponents.Count; i++)
		{
			activeOpponents[i].health.RefreshHealthAmountDisplay();
		}
	}

	private void FillChainLightningPool()
	{
		for (int i = 0; i < 50; i++)
		{
			ChainLightning component = Object.Instantiate(chainLightningTemplate, base.transform).GetComponent<ChainLightning>();
			PoolChainLightning(component);
		}
	}

	public void PoolChainLightning(ChainLightning toPool)
	{
		toPool.gameObject.SetActive(value: false);
		chainLightningPool.Enqueue(toPool);
		if (activeChainLightningList.Contains(toPool))
		{
			activeChainLightningList.Remove(toPool);
		}
	}

	private ChainLightning DepoolChainLightning()
	{
		if (chainLightningPool.Count < 1)
		{
			FillChainLightningPool();
		}
		ChainLightning chainLightning = chainLightningPool.Dequeue();
		chainLightning.gameObject.SetActive(value: true);
		activeChainLightningList.Add(chainLightning);
		return chainLightning;
	}

	public void ChainLightning(OpponentBehavior firstOpponent, float damage, int bounces)
	{
		Vector3[] array = new Vector3[bounces * 2 + 1];
		Vector3 vector = new Vector3(0f, 0.5f, 0f);
		array[0] = firstOpponent.transform.position + vector;
		OpponentBehavior[] array2 = new OpponentBehavior[bounces];
		List<OpponentBehavior> list = new List<OpponentBehavior>();
		float num = damage;
		for (int i = 0; i < bounces; i++)
		{
			int num2 = i * 2;
			list.Clear();
			for (int j = 0; j < validOpponentsForBullets.Count; j++)
			{
				if (!array2.Contains(validOpponentsForBullets[j]) && !(validOpponentsForBullets[j] == firstOpponent) && !validOpponentsForBullets[j].dead && !(validOpponentsForBullets[j].transform.position.z < 2.6f) && !(validOpponentsForBullets[j].transform.position.z > R.player.bulletBound) && !(validOpponentsForBullets[j].health.hp <= 0f) && !(Mathf.Abs(validOpponentsForBullets[j].transform.position.x - array[num2].x) > 4.2f) && !(Mathf.Abs(validOpponentsForBullets[j].transform.position.z - array[num2].z) > 4.2f))
				{
					list.Add(validOpponentsForBullets[j]);
				}
			}
			if (Player.LightningBouncesDamageMultiplier() > 1f)
			{
				num *= Player.LightningBouncesDamageMultiplier();
			}
			if (list.Count < 1)
			{
				array[num2 + 1] = array[num2];
				array[num2 + 2] = array[num2];
				continue;
			}
			array2[i] = list[Random.Range(0, list.Count)];
			array[num2 + 2] = array2[i].transform.position + vector;
			array2[i].HandleNonBulletDamage(DamageType.lightning, num);
			array[num2 + 1] = array[num2] + (array[num2 + 2] - array[num2]) / Random.Range(1.5f, 2.5f) + new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(-0.6f, 0.6f), Random.Range(-0.6f, 0.6f));
		}
		StartCoroutine(ChainLightningCoroutine(array));
	}

	private IEnumerator ChainLightningCoroutine(Vector3[] positions)
	{
		ChainLightning chainLightning = DepoolChainLightning();
		chainLightning.lr.positionCount = positions.Length;
		chainLightning.lr.SetPositions(positions);
		for (int i = 0; i < positions.Length; i++)
		{
			FXManager.PlayFX("LightningImpact", positions[i]);
		}
		yield return new WaitForSeconds(0.4f);
		PoolChainLightning(chainLightning);
	}

	private void PickFocusTarget()
	{
		if (Player.FocusDamage() <= 0f)
		{
			focusSignal.SetActive(value: false);
			currentFocusTarget = null;
			return;
		}
		float num = 999f;
		int num2 = -1;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			validOpponentsForBullets[i].focusTarget = false;
			if (validOpponentsForBullets[i].slotID != PlayerMovement.I.CurrentWeaponSlot())
			{
				if (validOpponentsForBullets[i].CurrentSize() <= 1)
				{
					continue;
				}
				if (validOpponentsForBullets[i].CurrentSize() == 2)
				{
					if (validOpponentsForBullets[i].slotID + 1 != PlayerMovement.I.CurrentWeaponSlot())
					{
						continue;
					}
				}
				else if (validOpponentsForBullets[i].CurrentSize() == 3 && validOpponentsForBullets[i].slotID + 1 != PlayerMovement.I.CurrentWeaponSlot() && validOpponentsForBullets[i].slotID - 1 != PlayerMovement.I.CurrentWeaponSlot())
				{
					continue;
				}
			}
			if (validOpponentsForBullets[i].transform.position.z < num)
			{
				num = validOpponentsForBullets[i].transform.position.z;
				num2 = i;
			}
		}
		if (num2 < 0)
		{
			focusSignal.SetActive(value: false);
			currentFocusTarget = null;
			return;
		}
		currentFocusTarget = validOpponentsForBullets[num2];
		validOpponentsForBullets[num2].focusTarget = true;
		focusSignal.SetActive(value: true);
		focusSignal.transform.position = validOpponentsForBullets[num2].transform.position;
	}

	public OpponentBehavior BestDamoclesOpponent()
	{
		float num = 0f;
		int num2 = -1;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			bool flag = false;
			for (int j = 0; j < PlayerEffects.I.damoclesSwords.Count; j++)
			{
				if (PlayerEffects.I.damoclesSwords[j].currentOpponent == validOpponentsForBullets[i])
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				continue;
			}
			if (validOpponentsForBullets[i].pool.config.type == OpponentType.boss)
			{
				if (!(MainManager.I.bossT <= 0f))
				{
					num2 = i;
					break;
				}
			}
			else if (!(validOpponentsForBullets[i].transform.position.z > R.player.damoclesRange) && !(validOpponentsForBullets[i].transform.position.z < 3f) && !(validOpponentsForBullets[i].health.maxHp <= num) && !(validOpponentsForBullets[i].health.hp <= Player.Armor()) && !validOpponentsForBullets[i].InBloodlustRange())
			{
				if (validOpponentsForBullets[i].pool.config.opponentName.Contains("Priest"))
				{
					num2 = i;
					break;
				}
				num = validOpponentsForBullets[i].health.maxHp;
				num2 = i;
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return validOpponentsForBullets[num2];
	}

	public OpponentBehavior BestBatOpponent()
	{
		float num = 0f;
		int num2 = -1;
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (validOpponentsForBullets[i].hasBloodBat)
			{
				continue;
			}
			if (validOpponentsForBullets[i].pool.config.type == OpponentType.boss)
			{
				if (!(MainManager.I.bossT <= 0f))
				{
					num2 = i;
					break;
				}
			}
			else if (!(validOpponentsForBullets[i].transform.position.z > R.player.bloodBatRange) && !(validOpponentsForBullets[i].transform.position.z < 3f))
			{
				if (validOpponentsForBullets[i].pool.config.opponentName.Contains("Priest"))
				{
					num2 = i;
					break;
				}
				if (!(validOpponentsForBullets[i].health.maxHp <= num))
				{
					num = validOpponentsForBullets[i].health.maxHp;
					num2 = i;
				}
			}
		}
		if (num2 == -1)
		{
			return null;
		}
		return validOpponentsForBullets[num2];
	}

	public void HolyCollapseDamage(int row, float mult)
	{
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if ((validOpponentsForBullets[i].CurrentSize() != 1 || validOpponentsForBullets[i].slotID == row) && (validOpponentsForBullets[i].CurrentSize() != 2 || validOpponentsForBullets[i].slotID + 1 == row))
			{
				validOpponentsForBullets[i].HandleNonBulletDamage(DamageType.holyBash, Player.HolyCollapseDamage() * mult);
			}
		}
	}

	public void SpreadImp(OpponentConfig config)
	{
		spreadCandidates.Clear();
		for (int i = 0; i < validOpponentsForBullets.Count; i++)
		{
			if (validOpponentsForBullets[i].segmentID == MainManager.I.currentSegment && validOpponentsForBullets[i].pool.config.type == OpponentType.imp)
			{
				spreadCandidates.Add(validOpponentsForBullets[i]);
			}
		}
		if (spreadCandidates.Count >= 1)
		{
			OpponentBehavior opponentBehavior = spreadCandidates[Random.Range(0, spreadCandidates.Count)];
			float chargeMultiplierBonus = opponentBehavior.movement.chargeMultiplierBonus;
			float chargeDistance = opponentBehavior.movement.chargeDistance;
			bool charging = opponentBehavior.movement.charging;
			OpponentBehavior opponentBehavior2 = SpawnOpponentDirectly(config, opponentBehavior.transform.position.x, opponentBehavior.transform.position.z, opponentBehavior.segmentID, 0f, opponentBehavior.incrementID, opponentBehavior.slotID, insert: true);
			if (charging)
			{
				opponentBehavior2.movement.chargeMultiplierBonus = chargeMultiplierBonus;
				opponentBehavior2.movement.chargeDistance = chargeDistance;
			}
			if (config.opponentName == "MarkImp")
			{
				FXManager.PlayFX("Sell_Mark", opponentBehavior.transform.position);
			}
			else
			{
				FXManager.PlayFX("Sell_Gold", opponentBehavior.transform.position);
			}
			opponentBehavior.TryRemoveFromActiveOpponentsList();
			opponentBehavior.Despawn();
		}
	}
}
