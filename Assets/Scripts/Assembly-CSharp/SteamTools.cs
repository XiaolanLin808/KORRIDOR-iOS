using System;
using System.Globalization;
using Steamworks;
using UnityEngine;

public static class SteamTools
{
	private static CSteamID connectedSteamUserID;

	public static bool distanceLeaderboardInitialized = false;

	public static bool winStreakLeaderboardInitialized = false;

	public static bool bestScoreLeaderboardInitialized = false;

	public static bool LeaderboardsInitialized = false;

	public static SteamLeaderboardScriptableObject mySteamLeaderboards;

	public static SteamLeaderboard_t distanceLeaderboard;

	public static SteamLeaderboard_t winStreakLeaderboard;

	public static SteamLeaderboard_t bestScoreLeaderboard;

	private static int maxEntries = 20;

	private static CallResult<LeaderboardFindResult_t> m_distancefindResult = new CallResult<LeaderboardFindResult_t>();

	private static CallResult<LeaderboardFindResult_t> m_winStreakfindResult = new CallResult<LeaderboardFindResult_t>();

	private static CallResult<LeaderboardFindResult_t> m_bestScorefindResult = new CallResult<LeaderboardFindResult_t>();

	private static CallResult<LeaderboardScoreUploaded_t> m_uploadResult = new CallResult<LeaderboardScoreUploaded_t>();

	private static CallResult<LeaderboardScoreUploaded_t> m_uploadResult_Distance = new CallResult<LeaderboardScoreUploaded_t>();

	private static CallResult<LeaderboardScoreUploaded_t> m_uploadResult_WinStreak = new CallResult<LeaderboardScoreUploaded_t>();

	private static CallResult<LeaderboardScoreUploaded_t> m_uploadResult_Score = new CallResult<LeaderboardScoreUploaded_t>();

	private const ELeaderboardUploadScoreMethod s_leaderboardUploadScoreMethod = ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest;

	private const ELeaderboardUploadScoreMethod s_leaderboardForceUploadScoreMethod = ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodForceUpdate;

	public static SteamLeaderboardEntries_t m_SteamLeaderboardEntries;

	public static LeaderboardScoresDownloaded_t downloadedTopScoreLeaderboardEntries;

	public static LeaderboardScoresDownloaded_t downloadedAroundUserLeaderboardEntries;

	public static LeaderboardScoresDownloaded_t downloadedFriendsLeaderboardEntries;

	public static LeaderboardScoresDownloaded_t downloadedUserScoreLeaderboardEntry;

	public static LeaderboardScoresDownloaded_t downloadedUserScoreLeaderboardEntry_Distance;

	public static LeaderboardScoresDownloaded_t downloadedUserScoreLeaderboardEntry_WinStreak;

	public static LeaderboardScoresDownloaded_t downloadedUserScoreLeaderboardEntry_Score;

	private static CallResult<LeaderboardScoresDownloaded_t> m_scoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();

	private static CallResult<LeaderboardScoresDownloaded_t> m_ScoreDownloadedResultUser_Distance = new CallResult<LeaderboardScoresDownloaded_t>();

	private static CallResult<LeaderboardScoresDownloaded_t> m_ScoreDownloadedResultUser_WinStreak = new CallResult<LeaderboardScoresDownloaded_t>();

	private static CallResult<LeaderboardScoresDownloaded_t> m_ScoreDownloadedResultUser_Score = new CallResult<LeaderboardScoresDownloaded_t>();

	public static int statAccumulatedDistance = 0;

	public static int statMaxWinStreak = 0;

	public static float statBestScore = 0f;

	private static int prevDistanceRank = 0;

	private static int prevWinStreakRank = 0;

	private static int prevScoreRank = 0;

	private static bool distanceRankReceived = false;

	private static bool winStreakRankReceived = false;

	private static bool bestScoreRankReceived = false;

	public static bool ranksReady = false;

	public static bool isInTopRank = false;

	public static int bestReceivedRank = 0;

	private static bool menuRefreshRequested = false;

	private static MonoBehaviour MainManagerMonobehaviour;

	public static event Action<bool, int> OnPlayerRankDownloaded;

	public static void Init()
	{
		mySteamLeaderboards = Resources.Load<SteamLeaderboardScriptableObject>("Steam/SteamLeaderboards");
		SetUserData(SteamUser.GetSteamID());
		if (R.gs.gameMode != GameMode.demo)
		{
			GetDistanceLeaderboard();
		}
		GetWinStreakLeaderboard();
		GetBestScoreLeaderboard();
		InitStatsAndAchievementManager();
	}

	public static void SetUserData(CSteamID SteamID)
	{
		connectedSteamUserID = SteamID;
	}

	public static void GetUserRanks()
	{
		prevDistanceRank = Data.saveFile.distanceRank;
		prevWinStreakRank = Data.saveFile.winStreakRank;
		prevScoreRank = Data.saveFile.scoreRank;
	}

	public static void GetDistanceLeaderboard()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.FindLeaderboard(mySteamLeaderboards.LeaderboardName);
			m_distancefindResult.Set(hAPICall, OnDistanceLeaderboardFindResult);
		}
	}

	public static void GetWinStreakLeaderboard()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.FindLeaderboard(mySteamLeaderboards.LeaderboardName2);
			m_winStreakfindResult.Set(hAPICall, OnWinStreakLeaderboardFindResult);
		}
	}

	public static void GetBestScoreLeaderboard()
	{
		if (SteamManager.Initialized)
		{
			SteamAPICall_t hAPICall = SteamUserStats.FindLeaderboard(mySteamLeaderboards.LeaderboardName3);
			m_bestScorefindResult.Set(hAPICall, OnBestScoreLeaderboardFindResult);
		}
	}

	private static void OnDistanceLeaderboardFindResult(LeaderboardFindResult_t pCallBack, bool failure)
	{
		if (pCallBack.m_bLeaderboardFound == 1)
		{
			distanceLeaderboard = pCallBack.m_hSteamLeaderboard;
			distanceLeaderboardInitialized = true;
			CheckLeaderboardsInitialized();
		}
	}

	private static void OnWinStreakLeaderboardFindResult(LeaderboardFindResult_t pCallBack, bool failure)
	{
		if (pCallBack.m_bLeaderboardFound == 1)
		{
			winStreakLeaderboard = pCallBack.m_hSteamLeaderboard;
			winStreakLeaderboardInitialized = true;
			CheckLeaderboardsInitialized();
		}
	}

	private static void OnBestScoreLeaderboardFindResult(LeaderboardFindResult_t pCallBack, bool failure)
	{
		if (pCallBack.m_bLeaderboardFound == 1)
		{
			bestScoreLeaderboard = pCallBack.m_hSteamLeaderboard;
			bestScoreLeaderboardInitialized = true;
			CheckLeaderboardsInitialized();
		}
	}

	private static void CheckLeaderboardsInitialized()
	{
		if (R.gs.gameMode != GameMode.demo)
		{
			LeaderboardsInitialized = distanceLeaderboardInitialized && winStreakLeaderboardInitialized && bestScoreLeaderboardInitialized;
		}
		else
		{
			LeaderboardsInitialized = winStreakLeaderboardInitialized && bestScoreLeaderboardInitialized;
		}
		if (LeaderboardsInitialized && menuRefreshRequested)
		{
			menuRefreshRequested = false;
			RefreshPlayerRanks();
		}
	}

	public static void UpdateDistanceScore(MonoBehaviour coroutineInstance, float distance)
	{
		if (R.gs.gameMode != GameMode.video && (mySteamLeaderboards.UpdateLeaderboardFromEditor || !Application.isEditor) && SteamManager.Initialized)
		{
			MainManagerMonobehaviour = coroutineInstance;
			int nScore = Mathf.RoundToInt(distance * 100f);
			if (!distanceLeaderboardInitialized)
			{
				Init();
				return;
			}
			SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(distanceLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, nScore, null, 0);
			m_uploadResult_Distance.Set(hAPICall, OnLeaderboardUploadResult_Distance);
			SteamAPI.RunCallbacks();
		}
	}

	public static void ForceUpdateDistanceScore(int score)
	{
		if (R.gs.gameMode != GameMode.video && (mySteamLeaderboards.UpdateLeaderboardFromEditor || !Application.isEditor) && SteamManager.Initialized)
		{
			if (!distanceLeaderboardInitialized)
			{
				Init();
				return;
			}
			SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(distanceLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodForceUpdate, score, null, 0);
			m_uploadResult.Set(hAPICall, OnLeaderboardUploadResult);
			SteamAPI.RunCallbacks();
		}
	}

	public static void UpdateWinStreakScore(MonoBehaviour coroutineInstance, int score)
	{
		if (R.gs.gameMode != GameMode.video && (mySteamLeaderboards.UpdateLeaderboardFromEditor || !Application.isEditor) && SteamManager.Initialized)
		{
			MainManagerMonobehaviour = coroutineInstance;
			if (!winStreakLeaderboardInitialized)
			{
				Init();
				return;
			}
			SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(winStreakLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, score, null, 0);
			m_uploadResult_WinStreak.Set(hAPICall, OnLeaderboardUploadResult_WinStreak);
			SteamAPI.RunCallbacks();
		}
	}

	public static void UpdateBestScoreScore(MonoBehaviour coroutineInstance, int score)
	{
		if (R.gs.gameMode != GameMode.video && (mySteamLeaderboards.UpdateLeaderboardFromEditor || !Application.isEditor) && SteamManager.Initialized)
		{
			MainManagerMonobehaviour = coroutineInstance;
			if (!bestScoreLeaderboardInitialized)
			{
				Init();
			}
			else if (score > 0)
			{
				SteamAPICall_t hAPICall = SteamUserStats.UploadLeaderboardScore(bestScoreLeaderboard, ELeaderboardUploadScoreMethod.k_ELeaderboardUploadScoreMethodKeepBest, score, null, 0);
				m_uploadResult_Score.Set(hAPICall, OnLeaderboardUploadResult_Score);
				SteamAPI.RunCallbacks();
			}
		}
	}

	private static void OnLeaderboardUploadResult(LeaderboardScoreUploaded_t pCallback, bool failure)
	{
	}

	private static void OnLeaderboardUploadResult_Distance(LeaderboardScoreUploaded_t pCallback, bool failure)
	{
		TestPlayerRank_Distance(distanceLeaderboard);
	}

	private static void OnLeaderboardUploadResult_WinStreak(LeaderboardScoreUploaded_t pCallback, bool failure)
	{
		TestPlayerRank_WinStreak(winStreakLeaderboard);
	}

	private static void OnLeaderboardUploadResult_Score(LeaderboardScoreUploaded_t pCallback, bool failure)
	{
		TestPlayerRank_Score(bestScoreLeaderboard);
	}

	public static void TestPlayerRank_Distance(SteamLeaderboard_t Leaderboard)
	{
		CSteamID[] prgUsers = new CSteamID[1] { SteamUser.GetSteamID() };
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(Leaderboard, prgUsers, 1);
		m_ScoreDownloadedResultUser_Distance.Set(hAPICall, OnScoreLeaderboardDownloadedUser_Distance);
	}

	private static void OnScoreLeaderboardDownloadedUser_Distance(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		if (failure || pCallback.m_cEntryCount == 0)
		{
			Data.saveFile.distanceRank = 0;
			distanceRankReceived = true;
			CheckAllRanksReceived();
			return;
		}
		ProcessDownloadedScores(pCallback);
		downloadedUserScoreLeaderboardEntry_Distance = pCallback;
		string text = "";
		text = ((R.gs.gameMode != GameMode.demo) ? "https://discord.com/api/webhooks/1418597460137349182/ZH1kQX5A7XWLymB1WSINGSs2FJiME7MKDCe_MiydDkwXPMcCegOXKt_woy4kqhbPi1NE" : "https://discord.com/api/webhooks/1423662097505714250/CK0ollsJL4rKBrKn8weO9RRQ8JP8flQcOplFCIcgmzZ7PbNQnP0cwkeZ313AIbpqMTFX");
		int leaderboardUserRank = GetLeaderboardUserRank(downloadedUserScoreLeaderboardEntry_Distance);
		string content = discordContent(((float)GetLeaderboardUserScore(downloadedUserScoreLeaderboardEntry_Distance) / 100f).ToString("F0", CultureInfo.InvariantCulture), "Distance", "m", ":japanese_ogre:", " They truly are DAMNED!!");
		if (leaderboardUserRank == 1 && prevDistanceRank != 1)
		{
			Analytics.SendMessageToDiscord(MainManagerMonobehaviour, text, content, isSilent: false);
		}
		prevDistanceRank = leaderboardUserRank;
		Data.saveFile.distanceRank = leaderboardUserRank;
		distanceRankReceived = true;
		CheckAllRanksReceived();
	}

	public static void TestPlayerRank_WinStreak(SteamLeaderboard_t Leaderboard)
	{
		CSteamID[] prgUsers = new CSteamID[1] { SteamUser.GetSteamID() };
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(Leaderboard, prgUsers, 1);
		m_ScoreDownloadedResultUser_WinStreak.Set(hAPICall, OnScoreLeaderboardDownloadedUser_WinStreak);
	}

	private static void OnScoreLeaderboardDownloadedUser_WinStreak(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		if (failure || pCallback.m_cEntryCount == 0)
		{
			Data.saveFile.winStreakRank = 0;
			winStreakRankReceived = true;
			CheckAllRanksReceived();
			return;
		}
		ProcessDownloadedScores(pCallback);
		downloadedUserScoreLeaderboardEntry_WinStreak = pCallback;
		string text = "";
		text = ((R.gs.gameMode != GameMode.demo) ? "https://discord.com/api/webhooks/1418597460137349182/ZH1kQX5A7XWLymB1WSINGSs2FJiME7MKDCe_MiydDkwXPMcCegOXKt_woy4kqhbPi1NE" : "https://discord.com/api/webhooks/1423662097505714250/CK0ollsJL4rKBrKn8weO9RRQ8JP8flQcOplFCIcgmzZ7PbNQnP0cwkeZ313AIbpqMTFX");
		int leaderboardUserRank = GetLeaderboardUserRank(downloadedUserScoreLeaderboardEntry_WinStreak);
		string content = discordContent(GetLeaderboardUserScore(downloadedUserScoreLeaderboardEntry_WinStreak).ToString(), "Win Streak", "", ":heart_on_fire:", " Such GRIT!!!");
		if (leaderboardUserRank == 1 && prevWinStreakRank != 1)
		{
			Analytics.SendMessageToDiscord(MainManagerMonobehaviour, text, content, isSilent: false);
		}
		prevWinStreakRank = leaderboardUserRank;
		Data.saveFile.winStreakRank = leaderboardUserRank;
		winStreakRankReceived = true;
		CheckAllRanksReceived();
	}

	public static void TestPlayerRank_Score(SteamLeaderboard_t Leaderboard)
	{
		CSteamID[] prgUsers = new CSteamID[1] { SteamUser.GetSteamID() };
		SteamAPICall_t hAPICall = SteamUserStats.DownloadLeaderboardEntriesForUsers(Leaderboard, prgUsers, 1);
		m_ScoreDownloadedResultUser_Score.Set(hAPICall, OnScoreLeaderboardDownloadedUser_Score);
	}

	private static void OnScoreLeaderboardDownloadedUser_Score(LeaderboardScoresDownloaded_t pCallback, bool failure)
	{
		if (failure || pCallback.m_cEntryCount == 0)
		{
			Data.saveFile.scoreRank = 0;
			bestScoreRankReceived = true;
			CheckAllRanksReceived();
			return;
		}
		ProcessDownloadedScores(pCallback);
		downloadedUserScoreLeaderboardEntry_Score = pCallback;
		string text = "";
		text = ((R.gs.gameMode != GameMode.demo) ? "https://discord.com/api/webhooks/1418597460137349182/ZH1kQX5A7XWLymB1WSINGSs2FJiME7MKDCe_MiydDkwXPMcCegOXKt_woy4kqhbPi1NE" : "https://discord.com/api/webhooks/1423662097505714250/CK0ollsJL4rKBrKn8weO9RRQ8JP8flQcOplFCIcgmzZ7PbNQnP0cwkeZ313AIbpqMTFX");
		int leaderboardUserRank = GetLeaderboardUserRank(downloadedUserScoreLeaderboardEntry_Score);
		string content = discordContent(GetLeaderboardUserScore(downloadedUserScoreLeaderboardEntry_Score).ToString(), "Score", "", ":japanese_ogre:", " They truly are DAMNED!!");
		if (leaderboardUserRank == 1 && prevScoreRank != 1)
		{
			Analytics.SendMessageToDiscord(MainManagerMonobehaviour, text, content, isSilent: false);
		}
		prevScoreRank = leaderboardUserRank;
		Data.saveFile.scoreRank = leaderboardUserRank;
		bestScoreRankReceived = true;
		CheckAllRanksReceived();
	}

	private static int GetLeaderboardUserRank(LeaderboardScoresDownloaded_t leaderboardEntries)
	{
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, 0, out var pLeaderboardEntry, null, 0);
		return pLeaderboardEntry.m_nGlobalRank;
	}

	private static int GetLeaderboardUserScore(LeaderboardScoresDownloaded_t leaderboardEntries)
	{
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, 0, out var pLeaderboardEntry, null, 0);
		return pLeaderboardEntry.m_nScore;
	}

	private static string discordContent(string score, string leaderboardName, string unit, string emoji, string ending)
	{
		string text = "";
		string friendPersonaName = SteamFriends.GetFriendPersonaName(SteamUser.GetSteamID());
		string text2 = "";
		text2 = ((R.gs.gameMode != GameMode.demo) ? "" : "");
		return text + "** " + emoji + " __" + friendPersonaName + "__ just beat the #1 " + text2 + leaderboardName + " by scoring " + score + unit + "!  " + emoji + ending + "**";
	}

	public static void ProcessDownloadedScores(LeaderboardScoresDownloaded_t pCallback)
	{
		int cEntryCount = pCallback.m_cEntryCount;
		for (int i = 0; i < cEntryCount; i++)
		{
			SteamUserStats.GetDownloadedLeaderboardEntry(pCallback.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, null, 0);
			SteamFriends.GetFriendPersonaName(pLeaderboardEntry.m_steamIDUser);
		}
	}

	public static void InitStatsAndAchievementManager()
	{
		if (SteamStatsAndAchievementsManager.Instance == null)
		{
			new GameObject("SteamStatsAndAchievementsManager").AddComponent<SteamStatsAndAchievementsManager>();
		}
	}

	public static void ClearLevelAccumulatedStats()
	{
		statAccumulatedDistance = 0;
	}

	public static void RefreshPlayerRanks()
	{
		if (!SteamManager.Initialized)
		{
			return;
		}
		distanceRankReceived = false;
		winStreakRankReceived = false;
		bestScoreRankReceived = false;
		ranksReady = false;
		if (R.gs.gameMode != GameMode.demo)
		{
			if (distanceLeaderboardInitialized)
			{
				TestPlayerRank_Distance(distanceLeaderboard);
			}
			else
			{
				distanceRankReceived = true;
			}
		}
		else
		{
			distanceRankReceived = true;
		}
		if (winStreakLeaderboardInitialized)
		{
			TestPlayerRank_WinStreak(winStreakLeaderboard);
		}
		else
		{
			winStreakRankReceived = true;
		}
		if (bestScoreLeaderboardInitialized)
		{
			TestPlayerRank_Score(bestScoreLeaderboard);
		}
		else
		{
			bestScoreRankReceived = true;
		}
		CheckAllRanksReceived();
	}

	private static void CheckAllRanksReceived()
	{
		if (!distanceRankReceived || !winStreakRankReceived || !bestScoreRankReceived)
		{
			return;
		}
		int num = int.MaxValue;
		int[] array = new int[3]
		{
			Data.saveFile.distanceRank,
			Data.saveFile.winStreakRank,
			Data.saveFile.scoreRank
		};
		foreach (int num2 in array)
		{
			if (num2 > 0 && num2 < num)
			{
				num = num2;
			}
		}
		bestReceivedRank = ((num != int.MaxValue) ? num : 0);
		isInTopRank = bestReceivedRank > 0 && bestReceivedRank <= 15;
		ranksReady = true;
		OnPlayerRankDownloaded?.Invoke(isInTopRank, bestReceivedRank);
	}

	public static void RequestRankRefreshWhenReady()
	{
		menuRefreshRequested = true;
		if (LeaderboardsInitialized)
		{
			menuRefreshRequested = false;
			RefreshPlayerRanks();
		}
	}

	public static bool MatchSteamID(CSteamID from)
	{
		bool result = false;
		if (from == connectedSteamUserID)
		{
			result = true;
		}
		return result;
	}
}
