using System.Collections;
using DG.Tweening;
using Steamworks;
using TMPro;
using UnityEngine;

public class EndGameUI : MonoBehaviour
{
	public static EndGameUI I;

	[SerializeField]
	private GameObject gameOverParent;

	[SerializeField]
	private GameObject restartButton;

	[SerializeField]
	private Transform transform_gameOver;

	[SerializeField]
	private GameObject menuButton;

	[SerializeField]
	private TextMeshProUGUI tm_gold;

	[SerializeField]
	private PanelMovementUI panelMovement;

	[SerializeField]
	private GameObject demoVictoryParent;

	[SerializeField]
	private TextMeshProUGUI tm_gold_demoVictory;

	[SerializeField]
	private GameObject newBestObject_demoVictory;

	[SerializeField]
	private TextMeshProUGUI tm_rank;

	[SerializeField]
	private TextMeshProUGUI tm_killedby;

	[SerializeField]
	private TextMeshProUGUI tm_killedby_ru;

	[SerializeField]
	private TextMeshProUGUI tm_distance;

	[SerializeField]
	private TextMeshProUGUI tm_distance_ru;

	private bool statsDisplayed;

	[SerializeField]
	private GameObject lostScrollsObjects;

	public bool scrollsLost;

	public bool newBest;

	public bool newBestTime;

	private CallResult<LeaderboardScoresDownloaded_t> m_ScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	private CallResult<LeaderboardScoresDownloaded_t> m_TimeScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	[SerializeField]
	private GameObject gameOver_defeatParent;

	[SerializeField]
	private GameObject newBestObject;

	private void Awake()
	{
		I = this;
		Hide();
	}

	public void DisplayDemoVictory()
	{
		demoVictoryParent.SetActive(value: true);
		LoadPlayerRank();
		tm_gold_demoVictory.text = MainManager.I.goldScored.ToString();
		newBestObject_demoVictory.SetActive(newBest);
		panelMovement.Lower(animate: true);
	}

	public void DisplayGameOver()
	{
		gameOverParent.SetActive(value: true);
		gameOver_defeatParent.SetActive(value: true);
		StartCoroutine(GameOverCoroutine_Defeat());
	}

	private IEnumerator GameOverCoroutine_Defeat()
	{
		restartButton.SetActive(value: true);
		menuButton.SetActive(value: true);
		tm_gold.text = MainManager.I.goldScored.ToString();
		transform_gameOver.localScale = Vector3.zero;
		newBestObject.SetActive(newBest);
		tm_killedby.text = "";
		tm_distance.text = "";
		lostScrollsObjects.SetActive(scrollsLost);
		if (Data.saveFile.language == Language.russian)
		{
			tm_distance.text = R.TranslationFromKey("distance:");
			tm_distance_ru.text = " " + MainManager.I.gameDistanceTraveled + "m";
			tm_killedby.text = R.TranslationFromKey("killed by:");
			if (Analytics.EnemyNameThatKilledPlayer == "Fire")
			{
				tm_killedby_ru.text += R.TranslationFromKey("RuneName_Fire");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Magic")
			{
				tm_killedby_ru.text += R.TranslationFromKey("Magic");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Plague")
			{
				tm_killedby_ru.text += R.TranslationFromKey("RuneName_Plague");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "A devious strike")
			{
				tm_killedby_ru.text += R.TranslationFromKey("A devious strike");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Jareed")
			{
				tm_killedby_ru.text += R.TranslationFromKey("Jareed");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == null)
			{
				tm_killedby_ru.text += R.TranslationFromKey("A devious strike");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "NULL")
			{
				tm_killedby_ru.text += R.TranslationFromKey("A devious strike");
			}
			else
			{
				tm_killedby_ru.text += R.OpponentLoreNameFromOpponentID(Analytics.EnemyNameThatKilledPlayer);
			}
		}
		else
		{
			tm_killedby.text = R.TranslationFromKey("killed by:") + " ";
			tm_killedby_ru.text = "";
			if (Analytics.EnemyNameThatKilledPlayer == "Fire")
			{
				tm_killedby.text += R.TranslationFromKey("RuneName_Fire");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Magic")
			{
				tm_killedby.text += R.TranslationFromKey("Magic");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Plague")
			{
				tm_killedby.text += R.TranslationFromKey("RuneName_Plague");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "A devious strike")
			{
				tm_killedby.text += R.TranslationFromKey("A devious strike");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "Jareed")
			{
				tm_killedby.text += R.TranslationFromKey("Jareed");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == null)
			{
				tm_killedby.text += R.TranslationFromKey("A devious strike");
			}
			else if (Analytics.EnemyNameThatKilledPlayer == "NULL")
			{
				tm_killedby.text += R.TranslationFromKey("A devious strike");
			}
			else
			{
				tm_killedby.text += R.OpponentLoreNameFromOpponentID(Analytics.EnemyNameThatKilledPlayer);
			}
			tm_distance.text = R.TranslationFromKey("distance:") + " " + MainManager.I.gameDistanceTraveled + "m";
			tm_distance_ru.text = "";
		}
		DisplayAnimation(transform_gameOver);
		panelMovement.Lower(animate: true);
		yield return new WaitForSeconds(0.8f);
		Data.saveFile.UnlockItems();
		yield return new WaitForSeconds(0.1f);
		if (ItemUnlockedUI.I.DisplayUpdate())
		{
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(0.5f);
		menuButton.SetActive(value: true);
	}

	public void Hide()
	{
		menuButton.SetActive(value: false);
		restartButton.SetActive(value: false);
		gameOverParent.SetActive(value: false);
		demoVictoryParent.SetActive(value: false);
	}

	private void DisplayAnimation(Transform transform)
	{
		transform.localScale = Vector3.one * 1.4f;
		transform.DOScale(Vector3.one, 0.3f);
	}

	private void LoadPlayerRank()
	{
		tm_gold.text = Data.saveFile.currentGameSave.gold.ToString();
		if (SteamManager.Initialized)
		{
			CSteamID[] prgUsers = new CSteamID[1] { SteamUser.GetSteamID() };
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(SteamTools.bestScoreLeaderboard, prgUsers, 1);
			m_ScoreDownloadedResult.Set(hAPICall, OnScoreLeaderboardDownloaded);
		}
	}

	private void OnScoreLeaderboardDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedUserScoreLeaderboardEntry = pCallback;
		tm_rank.text = "#" + GetLeaderboardUserRank(SteamTools.downloadedUserScoreLeaderboardEntry);
	}

	private static int GetLeaderboardUserRank(LeaderboardScoresDownloaded_t leaderboardEntries)
	{
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, 0, out var pLeaderboardEntry, null, 0);
		return pLeaderboardEntry.m_nGlobalRank;
	}
}
