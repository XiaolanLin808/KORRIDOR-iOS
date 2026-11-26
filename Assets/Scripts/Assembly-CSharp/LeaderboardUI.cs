using System.Collections;
using System.Collections.Generic;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LeaderboardUI : MonoBehaviour
{
	public static LeaderboardUI I;

	public GameObject parent;

	[SerializeField]
	private TextMeshProUGUI tm_title;

	[SerializeField]
	private TextMeshProUGUI tm_context;

	[SerializeField]
	private GameObject playerRankingUITemplate;

	[SerializeField]
	private GameObject playerRankingsParent;

	private List<PlayerRankingUI> rankingUIs = new List<PlayerRankingUI>();

	[SerializeField]
	private Color color_normal;

	[SerializeField]
	private Color color_highlight;

	[SerializeField]
	private float distance;

	[SerializeField]
	private Image image_button_top;

	[SerializeField]
	private Image image_button_near;

	[SerializeField]
	private Image image_button_friends;

	[SerializeField]
	private TextMeshProUGUI tm_button_top;

	[SerializeField]
	private TextMeshProUGUI tm_button_near;

	[SerializeField]
	private TextMeshProUGUI tm_button_friends;

	[SerializeField]
	private GameObject DistanceButton;

	[SerializeField]
	private Color color_button_selected;

	[SerializeField]
	private Color color_button_unselected;

	[SerializeField]
	private Color color_buttonText_selected;

	[SerializeField]
	private Color color_buttonText_unselected;

	[SerializeField]
	private Image image_bookmark_dist;

	[SerializeField]
	private TextMeshProUGUI tm_bookmark_dist;

	[SerializeField]
	private Image image_bookmark_win;

	[SerializeField]
	private TextMeshProUGUI tm_bookmark_win;

	[SerializeField]
	private Image image_bookmark_score;

	[SerializeField]
	private TextMeshProUGUI tm_bookmark_score;

	[SerializeField]
	private GameObject winStreakExplainer;

	private int currentBoard;

	private int currentSubBoard;

	private bool isMsBoard;

	private CallResult<LeaderboardScoresDownloaded_t> m_distanceScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	private CallResult<LeaderboardScoresDownloaded_t> m_winStreakScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	private CallResult<LeaderboardScoresDownloaded_t> m_bestScoreScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	[SerializeField]
	private PanelMovementUI panelMovement;

	public bool displayed;

	private void Awake()
	{
		I = this;
		Hide(animate: false);
	}

	public void Display()
	{
		parent.SetActive(value: true);
		panelMovement.Lower(animate: true);
		displayed = true;
		winStreakExplainer.SetActive(value: false);
		StartCoroutine(DisplayCoroutine());
		if (R.gs.gameMode == GameMode.demo)
		{
			DistanceButton.SetActive(value: false);
		}
	}

	private IEnumerator DisplayCoroutine()
	{
		yield return new WaitForSeconds(panelMovement.panelLoweringSpeed);
		ClickTop();
		DisplayBestScore();
	}

	public void DisplayLeaderboard(LeaderboardScoresDownloaded_t entries, int icon)
	{
		for (int i = 0; i < entries.m_cEntryCount; i++)
		{
			if (rankingUIs.Count <= i)
			{
				rankingUIs.Add(Object.Instantiate(playerRankingUITemplate, playerRankingsParent.transform).GetComponent<PlayerRankingUI>());
			}
			rankingUIs[i].gameObject.SetActive(value: true);
			rankingUIs[i].Display(entries, i, icon);
			rankingUIs[i].image_background.color = color_normal;
			rankingUIs[i].rt.anchoredPosition = new Vector2(0f, distance * (float)i);
			HighlightPlayerRanking();
		}
		if (rankingUIs.Count > entries.m_cEntryCount)
		{
			for (int j = entries.m_cEntryCount; j < rankingUIs.Count; j++)
			{
				rankingUIs[j].gameObject.SetActive(value: false);
			}
		}
		playerRankingUITemplate.SetActive(value: false);
	}

	public void DisplayMsLeaderboard(LeaderboardScoresDownloaded_t entries)
	{
		for (int i = 0; i < entries.m_cEntryCount; i++)
		{
			if (rankingUIs.Count <= i)
			{
				rankingUIs.Add(Object.Instantiate(playerRankingUITemplate, playerRankingsParent.transform).GetComponent<PlayerRankingUI>());
			}
			rankingUIs[i].gameObject.SetActive(value: true);
			rankingUIs[i].DisplayMs(entries, i);
			rankingUIs[i].image_background.color = color_normal;
			rankingUIs[i].rt.anchoredPosition = new Vector2(0f, distance * (float)i);
			HighlightPlayerRanking();
		}
		if (rankingUIs.Count > entries.m_cEntryCount)
		{
			for (int j = entries.m_cEntryCount; j < rankingUIs.Count; j++)
			{
				rankingUIs[j].gameObject.SetActive(value: false);
			}
		}
		playerRankingUITemplate.SetActive(value: false);
	}

	public void DisplayMeterLeaderboard(LeaderboardScoresDownloaded_t entries)
	{
		for (int i = 0; i < entries.m_cEntryCount; i++)
		{
			if (rankingUIs.Count <= i)
			{
				rankingUIs.Add(Object.Instantiate(playerRankingUITemplate, playerRankingsParent.transform).GetComponent<PlayerRankingUI>());
			}
			rankingUIs[i].gameObject.SetActive(value: true);
			rankingUIs[i].DisplayMeter(entries, i);
			rankingUIs[i].image_background.color = color_normal;
			rankingUIs[i].rt.anchoredPosition = new Vector2(0f, distance * (float)i);
			HighlightPlayerRanking();
		}
		if (rankingUIs.Count > entries.m_cEntryCount)
		{
			for (int j = entries.m_cEntryCount; j < rankingUIs.Count; j++)
			{
				rankingUIs[j].gameObject.SetActive(value: false);
			}
		}
		playerRankingUITemplate.SetActive(value: false);
	}

	public void HighlightPlayerRanking()
	{
		for (int i = 0; i < rankingUIs.Count; i++)
		{
			if (SteamTools.MatchSteamID(rankingUIs[i].playerSteamID))
			{
				rankingUIs[i].image_background.color = color_highlight;
			}
		}
	}

	private void UnselectButtons()
	{
		image_button_top.color = color_button_unselected;
		tm_button_top.color = color_buttonText_unselected;
		image_button_near.color = color_button_unselected;
		tm_button_near.color = color_buttonText_unselected;
		image_button_friends.color = color_button_unselected;
		tm_button_friends.color = color_buttonText_unselected;
	}

	private void ClickTop_Distance()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.distanceLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, 1, 15);
			m_distanceScoreDownloadedResult.Set(hAPICall, OnDistanceLeaderboardTopScoreDownloaded);
		}
		tm_title.text = R.TranslationFromKey("top distances");
		tm_context.text = "";
		UnselectButtons();
		image_button_top.color = color_button_selected;
		tm_button_top.color = color_buttonText_selected;
	}

	private void OnDistanceLeaderboardTopScoreDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedTopScoreLeaderboardEntries = pCallback;
		DisplayMeterLeaderboard(SteamTools.downloadedTopScoreLeaderboardEntries);
	}

	private void ClickNear_Distance()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.distanceLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser, -7, 7);
			m_distanceScoreDownloadedResult.Set(hAPICall, OnDistanceLeaderboardAroundUserDownloaded);
		}
		tm_title.text = R.TranslationFromKey("best distances");
		tm_context.text = R.TranslationFromKey("near me");
		UnselectButtons();
		image_button_near.color = color_button_selected;
		tm_button_near.color = color_buttonText_selected;
	}

	private void OnDistanceLeaderboardAroundUserDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedAroundUserLeaderboardEntries = pCallback;
		DisplayMeterLeaderboard(SteamTools.downloadedAroundUserLeaderboardEntries);
	}

	private void ClickFriends_Distance()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.distanceLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 1, 15);
			m_distanceScoreDownloadedResult.Set(hAPICall, OnDistanceLeaderboardFriendsDownloaded);
		}
		tm_title.text = R.TranslationFromKey("best distances");
		tm_context.text = R.TranslationFromKey("near me");
		UnselectButtons();
		image_button_friends.color = color_button_selected;
		tm_button_friends.color = color_buttonText_selected;
	}

	private void OnDistanceLeaderboardFriendsDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedFriendsLeaderboardEntries = pCallback;
		DisplayMeterLeaderboard(SteamTools.downloadedFriendsLeaderboardEntries);
	}

	private void ClickTop_WinStreak()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.winStreakLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, 1, 15);
			m_winStreakScoreDownloadedResult.Set(hAPICall, OnWinStreakLeaderboardTopScoreDownloaded);
		}
		tm_title.text = R.TranslationFromKey("top win streaks");
		tm_context.text = "";
		UnselectButtons();
		image_button_top.color = color_button_selected;
		tm_button_top.color = color_buttonText_selected;
	}

	private void OnWinStreakLeaderboardTopScoreDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedTopScoreLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedTopScoreLeaderboardEntries, -1);
	}

	private void ClickNear_WinStreak()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.winStreakLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser, -7, 7);
			m_winStreakScoreDownloadedResult.Set(hAPICall, OnWinStreakLeaderboardAroundUserDownloaded);
		}
		tm_title.text = R.TranslationFromKey("best win streaks");
		tm_context.text = R.TranslationFromKey("near me");
		UnselectButtons();
		image_button_near.color = color_button_selected;
		tm_button_near.color = color_buttonText_selected;
	}

	private void OnWinStreakLeaderboardAroundUserDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedAroundUserLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedAroundUserLeaderboardEntries, -1);
	}

	private void ClickFriends_WinStreak()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.winStreakLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 1, 15);
			m_winStreakScoreDownloadedResult.Set(hAPICall, OnWinStreakLeaderboardFriendsDownloaded);
		}
		tm_title.text = R.TranslationFromKey("best win streaks");
		tm_context.text = R.TranslationFromKey("among friends");
		UnselectButtons();
		image_button_friends.color = color_button_selected;
		tm_button_friends.color = color_buttonText_selected;
	}

	private void OnWinStreakLeaderboardFriendsDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedFriendsLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedFriendsLeaderboardEntries, -1);
	}

	private void ClickTop_BestScore()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.bestScoreLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobal, 1, 15);
			m_bestScoreScoreDownloadedResult.Set(hAPICall, OnBestScoreLeaderboardTopScoreDownloaded);
		}
		tm_title.text = R.TranslationFromKey("most gold");
		tm_context.text = "";
		UnselectButtons();
		image_button_top.color = color_button_selected;
		tm_button_top.color = color_buttonText_selected;
	}

	private void OnBestScoreLeaderboardTopScoreDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedTopScoreLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedTopScoreLeaderboardEntries, 0);
	}

	private void ClickNear_BestScore()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.bestScoreLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestGlobalAroundUser, -7, 7);
			m_bestScoreScoreDownloadedResult.Set(hAPICall, OnBestScoreLeaderboardAroundUserDownloaded);
		}
		tm_title.text = R.TranslationFromKey("most gold");
		tm_context.text = R.TranslationFromKey("near me");
		UnselectButtons();
		image_button_near.color = color_button_selected;
		tm_button_near.color = color_buttonText_selected;
	}

	private void OnBestScoreLeaderboardAroundUserDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedAroundUserLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedAroundUserLeaderboardEntries, 0);
	}

	private void ClickFriends_BestScore()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntries(SteamTools.bestScoreLeaderboard, ELeaderboardDataRequest.k_ELeaderboardDataRequestFriends, 1, 15);
			m_bestScoreScoreDownloadedResult.Set(hAPICall, OnBestScoreLeaderboardTopScoreDownloaded);
		}
		tm_title.text = R.TranslationFromKey("most gold");
		tm_context.text = R.TranslationFromKey("among friends");
		UnselectButtons();
		image_button_friends.color = color_button_selected;
		tm_button_friends.color = color_buttonText_selected;
	}

	private void OnBestScoreLeaderboardFriendsDownloaded(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		SteamTools.ProcessDownloadedScores(pCallback);
		SteamTools.downloadedFriendsLeaderboardEntries = pCallback;
		DisplayLeaderboard(SteamTools.downloadedFriendsLeaderboardEntries, 0);
	}

	public void SelectBoard(int index)
	{
		currentBoard = index;
		winStreakExplainer.SetActive(value: false);
		switch (currentBoard)
		{
		case 0:
			DisplayBestScore();
			break;
		case 1:
			winStreakExplainer.SetActive(value: true);
			DisplayWinStreak();
			break;
		case 2:
			DisplayDistance();
			break;
		}
	}

	public void ClickTop()
	{
		currentSubBoard = 0;
		switch (currentBoard)
		{
		case 0:
			ClickTop_BestScore();
			break;
		case 1:
			ClickTop_WinStreak();
			break;
		case 2:
			ClickTop_Distance();
			break;
		}
	}

	public void ClickNear()
	{
		currentSubBoard = 1;
		switch (currentBoard)
		{
		case 0:
			ClickNear_BestScore();
			break;
		case 1:
			ClickNear_WinStreak();
			break;
		case 2:
			ClickNear_Distance();
			break;
		}
	}

	public void ClickFriends()
	{
		currentSubBoard = 2;
		switch (currentBoard)
		{
		case 0:
			ClickFriends_BestScore();
			break;
		case 1:
			ClickFriends_WinStreak();
			break;
		case 2:
			ClickFriends_Distance();
			break;
		}
	}

	private void DisplayCurrentSubBoard(int index)
	{
		switch (index)
		{
		case 0:
			ClickTop();
			break;
		case 1:
			ClickNear();
			break;
		case 2:
			ClickFriends();
			break;
		}
	}

	public void Hide(bool animate)
	{
		displayed = false;
		if (animate)
		{
			StartCoroutine(HideCoroutine());
		}
		else
		{
			parent.SetActive(value: false);
		}
	}

	private IEnumerator HideCoroutine()
	{
		panelMovement.Raise();
		yield return new WaitForSeconds(panelMovement.panelRaisingSpeed);
		parent.SetActive(value: false);
	}

	public void DisplayDistance()
	{
		DisplayCurrentSubBoard(currentSubBoard);
		UnselectBookmarks();
		image_bookmark_dist.color = color_button_selected;
		tm_bookmark_dist.color = color_buttonText_selected;
	}

	public void DisplayWinStreak()
	{
		DisplayCurrentSubBoard(currentSubBoard);
		UnselectBookmarks();
		image_bookmark_win.color = color_button_selected;
		tm_bookmark_win.color = color_buttonText_selected;
	}

	public void DisplayBestScore()
	{
		DisplayCurrentSubBoard(currentSubBoard);
		UnselectBookmarks();
		image_bookmark_score.color = color_button_selected;
		tm_bookmark_score.color = color_buttonText_selected;
	}

	public void UnselectBookmarks()
	{
		image_bookmark_dist.color = color_button_unselected;
		tm_bookmark_dist.color = color_buttonText_unselected;
		image_bookmark_win.color = color_button_unselected;
		tm_bookmark_win.color = color_buttonText_unselected;
		image_bookmark_score.color = color_button_unselected;
		tm_bookmark_score.color = color_buttonText_unselected;
	}
}
