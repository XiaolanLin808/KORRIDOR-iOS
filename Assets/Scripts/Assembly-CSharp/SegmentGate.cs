using UnityEngine;

public class SegmentGate : MonoBehaviour
{
	[SerializeField]
	private SegmentGateBonusPanelDisplay leftPanel;

	[SerializeField]
	private SegmentGateBonusPanelDisplay rightPanel;

	public string leftItemID;

	public string rightItemID;

	private SegmentRewardType type;

	public bool entered;

	public bool toFade;

	private bool removedZones;

	public int segment;

	public void SetupEmpty()
	{
		leftPanel.gameObject.SetActive(value: false);
		rightPanel.gameObject.SetActive(value: false);
		entered = false;
		removedZones = false;
		FadeOut(0f);
		type = SegmentRewardType.empty;
	}

	public void SetupRune()
	{
		string[] forbidden = LevelManager.I.currentRolledRunes.ToArray();
		SetupItems(R.RandomItemIDsFromPool(R.ls.runeItemPool, 2, forbidden));
		LevelManager.I.currentRolledRunes.Add(leftItemID);
		LevelManager.I.currentRolledRunes.Add(rightItemID);
	}

	public void SetupEndlessExtraRunes()
	{
		if (Player.endlessExtraRunes.Count <= 1)
		{
			SetupRune();
			return;
		}
		SetupItems(new string[2]
		{
			Player.endlessExtraRunes[0].ItemId,
			Player.endlessExtraRunes[1].ItemId
		});
		Player.endlessExtraRunes.RemoveAt(0);
		Player.endlessExtraRunes.RemoveAt(0);
	}

	public void SetupGates(string _leftItemID, string _rightItemID)
	{
		leftPanel.gameObject.SetActive(value: true);
		rightPanel.gameObject.SetActive(value: true);
		leftPanel.Display(_leftItemID);
		rightPanel.Display(_rightItemID);
		entered = false;
		removedZones = false;
		leftItemID = _leftItemID;
		rightItemID = _rightItemID;
		type = SegmentRewardType.gates;
		FadeOut(0f);
	}

	public void SetupItems(string[] itemIDs)
	{
		entered = false;
		removedZones = false;
		if (itemIDs.Length != 2)
		{
			Debug.LogError("Bonuses array length should be 2");
		}
		else
		{
			SetupGates(itemIDs[0], itemIDs[1]);
		}
	}

	public void MoveUpdate()
	{
		if (MainManager.I.gameState != GameState.boss || !(base.transform.position.z >= R.ls.bossFightDistance + PlayerMovement.I.transform.position.z - 2f))
		{
			Vector3 vector = new Vector3(0f, 0f, MainManager.I.ScrollSpeed());
			base.transform.localPosition -= vector;
			if (toFade && base.transform.localPosition.z <= 35f)
			{
				FadeIn();
			}
			if (!removedZones && base.transform.localPosition.z <= 7f)
			{
				FXManager.RemoveAllDamageZones();
				removedZones = true;
			}
		}
	}

	public void BoundUpdate()
	{
		if (base.transform.position.z < R.ls.gateBound)
		{
			LevelManager.I.PoolSegmentGate(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag != "Player" || entered || segment > 32 || MainManager.I.bossApproachingMult != 1f)
		{
			return;
		}
		entered = true;
		if (type == SegmentRewardType.gates)
		{
			if (PlayerMovement.I.transform.position.x < 0f)
			{
				Player.GetItem(leftItemID);
				Analytics.GetGateChoiceScore(leftItemID, rightItemID);
			}
			else
			{
				Player.GetItem(rightItemID);
				Analytics.GetGateChoiceScore(rightItemID, leftItemID);
			}
		}
		if (segment > 1)
		{
			OpponentsManager.I.TryIncreaseBossImps(MainManager.I.currentSegment);
			if (segment == 3)
			{
				MainManager.I.TryRerollTutorial();
			}
		}
		MainManager.I.currentSegment = segment;
		MusicManager.I.SetMusicAtCorrectTime();
		if (R.InTutorial())
		{
			LevelManager.I.TutorialPanelSequence(segment);
		}
		if (segment != 11 && segment != 22)
		{
			CorridorManager.I.InstantPulseReset();
		}
		for (int i = 0; i < R.CurrentLevelConfig().dancingChunks.Length; i++)
		{
			if (segment == R.CurrentLevelConfig().dancingChunks[i])
			{
				OpponentsManager.I.DropDance();
			}
		}
		LevelManager.I.GenerateNextSegment();
		FadeOut();
		toFade = false;
		MainManager.I.showingGold = false;
	}

	public void FadeOut(float speed = 0.15f)
	{
		toFade = true;
		leftPanel.FadeOut(speed);
		rightPanel.FadeOut(speed);
	}

	public void FadeIn()
	{
		toFade = false;
		leftPanel.FadeIn();
		rightPanel.FadeIn();
	}
}
