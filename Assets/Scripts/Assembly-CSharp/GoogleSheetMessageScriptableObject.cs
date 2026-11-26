using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[CreateAssetMenu(fileName = "GoogleSheetMessageSettings", menuName = "Analytics/GoogleSheetMessageSettings")]
public class GoogleSheetMessageScriptableObject : ScriptableObject
{
	[Serializable]
	public class SheetData
	{
		public int DataType;

		public int segmentCount;

		public string playerID;

		public string playerSteamID;

		public string gameVersion;

		public string country;

		public string language;

		public int sessionCount;

		public int gamesCount;

		public string sessionId;

		public string sessionPlayTime;

		public string enemyThatKilledPlayer;

		public int levelMeleeKills;

		public int levelTotalKills;

		public string gameCollectedTrinketList;

		public string gameCollectedPermaRuneList;

		public int gameShopUsedGold;

		public int gameTotalEarnedGold;

		public int gameMarks;

		public int gameWon;

		public int StageCount;

		public List<int> Stage_CurrentStage = new List<int>();

		public List<int> Stage_HasKilledBoss = new List<int>();

		public List<int> Stage_LastSegmentPlayed = new List<int>();

		public List<string> Stage_LevelID = new List<string>();

		public List<float> Stage_Clean = new List<float>();

		public List<int> Stage_TotalEnemyKills = new List<int>();

		public List<float> Stage_Dps = new List<float>();

		public List<int> Stage_TotalEarnedGold = new List<int>();

		public List<int> Stage_GoldFromGoldenImp = new List<int>();

		public int gameGimpGold;

		public string gameGems;

		public List<int> Stage_UsedGold = new List<int>();

		public List<int> Stage_MeleeKills = new List<int>();

		public List<float> Stage_TimeToKillBoss = new List<float>();

		public List<string> Stage_EnemyThatKilledPlayer = new List<string>();

		public List<string> Stage_SoldItems = new List<string>();

		public List<string> Stage_CollectedRunesList = new List<string>();

		public List<string> Stage_GameCollectedTrinketList = new List<string>();

		public List<string> Stage_CollectedTrinketList = new List<string>();

		public List<string> Stage_OfferedTrinketList = new List<string>();

		public List<string> Stage_BannedRunesList = new List<string>();

		public List<string> Stage_PermaRunesList = new List<string>();

		public List<int> Stage_Gem_Armor_Count = new List<int>();

		public List<int> Stage_Gem_Damage_Count = new List<int>();

		public List<int> Stage_Gem_Holy_Count = new List<int>();

		public List<int> Stage_Gem_Reload_Count = new List<int>();

		public List<int> Stage_Gem_Regen_Count = new List<int>();

		public List<int> Stage_KillCount_Imp_Normal = new List<int>();

		public List<int> Stage_KillCount_Imp_Gold = new List<int>();

		public List<int> Stage_KillCount_Imp_Boss = new List<int>();

		public List<int> Stage_KillCount_Imp_Mark = new List<int>();

		public List<int> Stage_KillCount_Grunt = new List<int>();

		public List<int> Stage_KillCount_Priest = new List<int>();

		public List<int> Stage_KillCount_Troll = new List<int>();

		public List<int> Stage_KillCount_Gargoyle = new List<int>();

		public List<int> Stage_KillCount_Abomination = new List<int>();

		public List<int> Stage_KillCount_Centaur = new List<int>();

		public List<int> Stage_KillCount_Undertaker = new List<int>();

		public List<int> Stage_KillCount_Wheelbarrow = new List<int>();

		public List<int> Stage_KillCount_Flea = new List<int>();

		public List<int> Stage_BossKillCount = new List<int>();
	}

	public string sheetUrl = "";

	public string FullSheetUrl = "https://script.google.com/macros/s/AKfycbzSSY-lyBgH3uVejxrNadldSSLax-pT2bZsxxGKiNY1SyfxxuJmUeQWSAcNbyK744rC/exec";

	public string BetaSheetUrl = "https://script.google.com/macros/s/AKfycbyoIkBjoJ46cD6CfX_WrREfOHNOj7y1DvqVeYTnZIUWV6LoyHCIUoTJM5LUdd-KT9gZnA/exec";

	public string DemoSheetUrl = "https://script.google.com/macros/s/AKfycbyf7FJ3mYebegFR1AThfq52mZyDOpRjkC5ep5GGQoRWIFFMW_hn9NPVN77dL8NbHsf1/exec";

	public SheetData sheetData = new SheetData();

	private int DataType;

	public void InitializeAnalytics()
	{
		sheetData.DataType = DataType;
		switch (DataType)
		{
		case 0:
			sheetData.playerID = Analytics.playerID;
			sheetData.playerSteamID = Analytics.playerSteamID;
			if (Application.isEditor)
			{
				sheetData.gameVersion = $"v{R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch} - E";
			}
			else
			{
				sheetData.gameVersion = $"v{R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch}";
			}
			sheetData.sessionCount = Data.saveFile.sessionsCount;
			sheetData.sessionId = Analytics.sessionId;
			sheetData.sessionPlayTime = Analytics.TotalPlayTime.ToString("F2", CultureInfo.InvariantCulture);
			sheetData.gamesCount = Analytics.gameNumber;
			break;
		case 1:
		{
			sheetData.sessionCount = Data.saveFile.sessionsCount;
			sheetData.gamesCount = Analytics.gameNumber;
			sheetData.playerSteamID = Analytics.playerSteamID;
			sheetData.StageCount = Analytics.CurrentStage;
			if (Application.isEditor)
			{
				sheetData.gameVersion = $"v{R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch} - E";
			}
			else
			{
				sheetData.gameVersion = $"v{R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch}";
			}
			sheetData.playerID = Analytics.playerID;
			sheetData.sessionId = Analytics.sessionId;
			sheetData.enemyThatKilledPlayer = Analytics.EnemyNameThatKilledPlayer;
			sheetData.levelMeleeKills = Analytics.levelMeleeKills;
			sheetData.levelTotalKills = Analytics.totalLevelKills;
			sheetData.gameCollectedTrinketList = Analytics.gameCollectedTrinketsList;
			sheetData.gameCollectedPermaRuneList = Analytics.gameCollectedPermaRunesList;
			int num = 0;
			for (int i = 0; i <= Analytics.CurrentStage; i++)
			{
				num += Analytics.Stage_UsedGold[i];
			}
			sheetData.gameShopUsedGold = num;
			sheetData.gameTotalEarnedGold = Analytics.totalEarnedGold;
			sheetData.gameMarks = Analytics.gamePlayerMarks;
			sheetData.gameWon = Analytics.hasWonGame;
			int num2 = 0;
			for (int j = 0; j <= Analytics.CurrentStage; j++)
			{
				num2 += Analytics.Stage_GoldFromGoldenImp[j];
			}
			sheetData.gameGimpGold = num2;
			string[] keys = new string[5] { "gem_armor", "gem_damage", "gem_holy", "gem_regen", "gem_reload" };
			sheetData.gameGems = DictToChain(Analytics.gameCollectedGems, keys);
			sheetData.Stage_CurrentStage = Analytics.Stage_CurrentStage.ToList();
			sheetData.Stage_HasKilledBoss = Analytics.Stage_HasKilledBoss.ToList();
			sheetData.Stage_LastSegmentPlayed = Analytics.Stage_LastSegmentPlayed.ToList();
			sheetData.Stage_LevelID = Analytics.Stage_LevelID.ToList();
			sheetData.Stage_Clean = Analytics.Stage_Clean.ToList();
			sheetData.Stage_TotalEnemyKills = Analytics.Stage_TotalEnemyKills.ToList();
			sheetData.Stage_TotalEarnedGold = Analytics.Stage_TotalEarnedGold.ToList();
			sheetData.Stage_GoldFromGoldenImp = Analytics.Stage_GoldFromGoldenImp.ToList();
			sheetData.Stage_UsedGold = Analytics.Stage_UsedGold.ToList();
			sheetData.Stage_MeleeKills = Analytics.Stage_MeleeKills.ToList();
			sheetData.Stage_BossKillCount = Analytics.Stage_BossKillCount.ToList();
			sheetData.Stage_EnemyThatKilledPlayer = Analytics.Stage_EnemyThatKilledPlayer.ToList();
			sheetData.Stage_SoldItems = Analytics.Stage_SoldItems.ToList();
			sheetData.Stage_CollectedRunesList = Analytics.Stage_CollectedRunesList.ToList();
			sheetData.Stage_GameCollectedTrinketList = Analytics.Stage_GameCollectedTrinketList.ToList();
			sheetData.Stage_CollectedTrinketList = Analytics.Stage_CollectedTrinketList.ToList();
			sheetData.Stage_OfferedTrinketList = Analytics.Stage_OfferedTrinketList.ToList();
			sheetData.Stage_BannedRunesList = Analytics.Stage_BannedRunesList.ToList();
			sheetData.Stage_PermaRunesList = Analytics.Stage_PermaRunesList.ToList();
			sheetData.Stage_Gem_Armor_Count = Analytics.Stage_Gem_Armor_Count.ToList();
			sheetData.Stage_Gem_Damage_Count = Analytics.Stage_Gem_Damage_Count.ToList();
			sheetData.Stage_Gem_Holy_Count = Analytics.Stage_Gem_Holy_Count.ToList();
			sheetData.Stage_Gem_Reload_Count = Analytics.Stage_Gem_Reload_Count.ToList();
			sheetData.Stage_Gem_Regen_Count = Analytics.Stage_Gem_Regen_Count.ToList();
			sheetData.Stage_KillCount_Imp_Normal = Analytics.Stage_KillCount_Imp_Normal.ToList();
			sheetData.Stage_KillCount_Imp_Gold = Analytics.Stage_KillCount_Imp_Gold.ToList();
			sheetData.Stage_KillCount_Imp_Boss = Analytics.Stage_KillCount_Imp_Boss.ToList();
			sheetData.Stage_KillCount_Imp_Mark = Analytics.Stage_KillCount_Imp_Mark.ToList();
			sheetData.Stage_KillCount_Grunt = Analytics.Stage_KillCount_Grunt.ToList();
			sheetData.Stage_KillCount_Priest = Analytics.Stage_KillCount_Priest.ToList();
			sheetData.Stage_KillCount_Troll = Analytics.Stage_KillCount_Troll.ToList();
			sheetData.Stage_KillCount_Gargoyle = Analytics.Stage_KillCount_Gargoyle.ToList();
			sheetData.Stage_KillCount_Abomination = Analytics.Stage_KillCount_Abomination.ToList();
			sheetData.Stage_KillCount_Centaur = Analytics.Stage_KillCount_Centaur.ToList();
			sheetData.Stage_KillCount_Undertaker = Analytics.Stage_KillCount_Undertaker.ToList();
			sheetData.Stage_KillCount_Wheelbarrow = Analytics.Stage_KillCount_Wheelbarrow.ToList();
			sheetData.Stage_KillCount_Flea = Analytics.Stage_KillCount_Flea.ToList();
			break;
		}
		case 2:
			sheetData.sessionCount = Data.saveFile.sessionsCount;
			sheetData.gamesCount = Analytics.gameNumber;
			sheetData.playerSteamID = Analytics.playerSteamID;
			sheetData.StageCount = Analytics.CurrentStage;
			sheetData.gameVersion = $"v{R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch}";
			sheetData.Stage_SoldItems = Analytics.Stage_SoldItems.ToList();
			sheetData.Stage_CollectedRunesList = Analytics.Stage_CollectedRunesList.ToList();
			break;
		}
	}

	public void SendData(MonoBehaviour coroutineInstance, int SentDataType)
	{
		DataType = SentDataType;
		coroutineInstance.StartCoroutine(SendDataCoroutine(coroutineInstance));
	}

	private IEnumerator SendDataCoroutine(MonoBehaviour coroutineInstance)
	{
		yield return coroutineInstance.StartCoroutine(SendSheetPayload(sheetUrl, "content", (bool success) =>
		{
			if (success)
			{
				Debug.Log("Data sent to google sheet successfully.");
			}
		}));
	}

	public IEnumerator SendSheetPayload(string link, string content, Action<bool> action)
	{
		InitializeAnalytics();
		string s = JsonUtility.ToJson(sheetData);
		UnityWebRequest request = new UnityWebRequest(link, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		request.uploadHandler = new UploadHandlerRaw(bytes);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");
		yield return request.SendWebRequest();
		if (request.result == UnityWebRequest.Result.Success)
		{
			Debug.Log("Success: Data sent to Google Sheet");
		}
		else
		{
			Debug.LogError("Error: " + request.error);
		}
	}

	private string ListToStringComma(List<string> theList)
	{
		string text = "";
		foreach (string the in theList)
		{
			text += the;
			if (the != theList.Last())
			{
				text += (text += " | ");
			}
		}
		return text;
	}

	private string ListToStringNoSpace(List<string> theList)
	{
		string text = "";
		foreach (string the in theList)
		{
			text += the;
		}
		return text;
	}

	private string DictToChain(Dictionary<string, int> dico, string[] keys)
	{
		List<string> list = new List<string>();
		foreach (string key in keys)
		{
			int num = 0;
			if (dico.ContainsKey(key))
			{
				num = dico[key];
			}
			list.Add(num.ToString());
		}
		return string.Join(" / ", list);
	}
}
