using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Steamworks;
using UnityEngine;

public static class Analytics
{
	public static DiscordMessengerScriptableObject discordMessenger;

	public static GoogleSheetMessageScriptableObject googleSheetMessenger;

	public static OpponentsManager opponentsManager;

	public static Analytics_DataManagerScriptableObject dataManagerScriptableObject;

	private static ShopConfig ShopData_Rome;

	private static ShopConfig ShopData_Lisbon;

	private static ShopConfig ShopData_Naples;

	private static ShopConfig ShopData_Lyon;

	private static ShopConfig ShopData_Carcassonne;

	private static ShopConfig ShopData_Constantinople;

	public static string sessionId;

	public static int gameNumber;

	public static int winStreak;

	public static bool inGame;

	public static bool isContinuedGame;

	public static bool hasRegisteredBossKill;

	public static bool hasKilledPhilip;

	public static string playerID;

	public static string playerSteamID;

	public static bool hasCompletedBestiary;

	public static float currentBloodlustDuration;

	public static bool levelBossKilledInMelee;

	public static float levelBossKillDistance;

	public static bool bossPhilipKilled;

	public static bool bossHughKilled;

	public static bool bossAmauryKilled;

	public static bool bossJoanKilled;

	public static bool bossBernardKilled;

	public static bool bossSlothKilled;

	public static float gamePriestKillDistance;

	public static bool checkHasNotBeenHitBySlothZone;

	public static bool hasNotBeenHitBySlothZone;

	public static bool hasNotBeenHitDuringLevel;

	private static bool checkLevelPlayerNotBeingHit;

	private static bool checkHasKilledPriest;

	public static bool hasNotKilledPriest;

	public static bool bulletHasHitTwentyEnemies;

	public static bool bossKilledByHolyBullet;

	public static bool checkAllPriestKilledInLevel;

	public static bool allPriestInLevelKilled;

	public static bool allPriestInLevelKilled_Demo;

	public static int levelBossKillCount;

	public static Dictionary<string, int> gameCollectedGems;

	public static Dictionary<string, int> gameCollectedRunes_Temp;

	public static Dictionary<string, int> gameCollectedRunes_Perma;

	public static Dictionary<string, int> gameCollectedTrinket;

	public static bool playerInEpiphanyMode;

	public static bool levelKilledEverythingInEpiphany;

	public static bool enemyCrossedLineDuringEpiphany;

	public static bool hasStartedEpiphanyWithLowHealth;

	public static bool diedDuringEpiphany;

	public static int shotBulletPerSeconds;

	public static bool hasFlamethrowerBuild;

	public static bool diedFromLowHpImp;

	public static bool diedFromHolyPriest;

	public static bool notMovedForTwoMin;

	private static bool wasMovingLastFrame;

	private static bool playerIsMoving;

	private static float currentNonMoveTime;

	public static bool hasFinishedLevelWithBaseDamageOnly;

	public static bool hasCompletedLevelWithOneHp;

	public static List<string> obtainedHolyTypeDuringOneGame;

	public static bool hasHealedFastInTwoSeconds;

	private static float playerHpTwoSecondBefore;

	public static bool hasKilledTrollWithRevenge;

	public static bool hasKilledBossWithShadowAndPortal;

	public static bool hasKilledBossWithThreeBloodAndHoly;

	public static int absorbedDamageByArmor;

	public static int stageGoldFromGoldenImpKill;

	public static int Imp_KillCount;

	public static int Grunt_KillCount;

	public static int Troll_KillCount;

	public static int Priest_KillCount;

	public static int Gargoyle_KillCount;

	public static int Abomination_KillCount;

	public static int Centaur_KillCount;

	public static int Undertaker_KillCount;

	public static int Wheelbarrow_KillCount;

	public static int Flea_KillCount;

	public static int bossShieldKillCount;

	public static int oneHitBigPlayerDamage;

	public static int bloodBatDrain;

	public static int boughtItemCountInTheSameShop;

	public static Dictionary<string, bool> Purchases_Rome;

	public static Dictionary<string, bool> Purchases_Lisbon;

	public static Dictionary<string, bool> Purchases_Naples;

	public static Dictionary<string, bool> Purchases_Lyon;

	public static Dictionary<string, bool> Purchases_Carcassonne;

	public static Dictionary<string, bool> Purchases_Constantinople;

	public static bool hasDiscoveredShop_Rome;

	public static bool hasDiscoveredShop_Lisbon;

	public static bool hasDiscoveredShop_Naples;

	public static bool hasDiscoveredShop_Lyon;

	public static bool hasDiscoveredShop_Carcassonne;

	public static bool hasDiscoveredShop_Constantinople;

	public static bool hasDiscoveredAllShops;

	public static bool hasDiscoveredAllRooms;

	public static bool hasFoundSecretPassage;

	public static bool hasBoughtAllFromRome;

	public static bool hasBoughtAllFromLisbon;

	public static bool hasBoughtAllFromNaples;

	public static bool hasBoughtAllFromLyon;

	public static bool hasBoughtAllFromCarcassonne;

	public static bool hasBoughtAllFromConstantinople;

	public static bool hasBoughtAllItemsFromShops;

	public static bool hasUnlockedallBanPages;

	public static bool hasUnlockedGambler;

	public static bool hasUnlockedHildegarde;

	public static bool hasUnlockedMercenaries;

	public static bool hasUnlockedAllMercenariesType;

	public static bool hasRerolledRuneGate;

	public static int shopRerollCount;

	public static bool hasFoundTreasure_Gem;

	public static bool hasFoundTreasure_Mark;

	public static bool hasFoundTreasure_Reroll;

	public static bool hasFoundTreasure_AllType;

	public static bool hasOpenedDoorTo_Paris;

	public static bool hasOpenedDoorTo_Lisbon;

	public static bool hasOpenedDoorTo_Lyon;

	public static bool hasOpenedDoorTo_Constantinople;

	public static bool hasOpenedDoorTo_Avignon;

	public static bool hasOpenedDoorTo_Malta;

	public static bool hasStackedBigDamageOnDamocles;

	public static bool hasLaunchedGameSunday;

	public static bool isBestiaryComplete_A;

	public static bool isBestiaryComplete_B;

	public static bool isBestiaryComplete_C;

	public static bool isBestiaryComplete_D;

	public static bool isBestiaryComplete_E;

	public static bool isBestiaryComplete_O;

	public static bool isAllBestiaryComplete;

	public static bool hasBoughtUniqueGem;

	public static bool hasBoughtMeatDuringTheRun;

	public static bool hasKilledFinalBossWithoutMeat;

	public static string discoveredLevels;

	public static bool hasEnteredAll5BasicLevels;

	public static bool hasEnteredFinalLevel;

	public static int demoGameCollectedRunes;

	public static bool demoAnyRuneMoreThan7;

	public static bool demoPhilipKilledASunday;

	public static Dictionary<string, int> Gates;

	public static Dictionary<string, int> GatesPopularity;

	public static Dictionary<string, int> Runes;

	public static Dictionary<string, int> RunesPopularity;

	public static Dictionary<string, int> BannedRunes;

	public static Dictionary<string, int> Level_Gates;

	public static Dictionary<string, int> Level_GatesPopularity;

	public static Dictionary<string, int> Level_Runes;

	public static Dictionary<string, int> Level_RunesPopularity;

	public static Dictionary<string, int> KilledEnemyList;

	public static Dictionary<string, int> KilledByEnemyList;

	public static List<string> sessionPlayedGames;

	public static int ShopUsedGold;

	public static int totalEarnedGold;

	public static float cummulativeBreakTime;

	public static DateTime LevelStartPlayTime;

	public static float TotalPlayTime;

	private static DateTime startBreakTime;

	private static float breakTime;

	private static bool inBreakTime;

	public static DateTime BloodlustStartTime;

	public static List<float> BloodlustTimes;

	public static bool bloodlustIsActive;

	private static bool bossFightStarted;

	public static int levelMeleeKills;

	public static int totalMeleeKills;

	public static int highestDamageDealt;

	public static int totalHitTargets;

	public static int totalEnemyKills;

	public static int TotalKilledBoss;

	public static int LevelKilledBossCount;

	public static string EnemyNameThatKilledPlayer;

	public static int totalLevelKills;

	public static int hasWonGame;

	private static int checkHasKilledStageBoss;

	public static int CurrentStage;

	public static List<int> Stage_CurrentStage;

	public static List<string> Stage_LevelID;

	public static List<int> Stage_HasKilledBoss;

	public static List<int> Stage_LastSegmentPlayed;

	public static List<float> Stage_Clean;

	private static int stageTotalKill;

	public static List<int> Stage_TotalEnemyKills;

	public static List<int> Stage_BossKillCount;

	private static int stageHasPassedStage;

	public static List<int> Stage_HasPassedStage;

	public static List<int> Stage_TotalEarnedGold;

	public static List<int> Stage_GoldFromGoldenImp;

	public static List<int> Stage_UsedGold;

	public static List<int> Stage_MeleeKills;

	private static int stageEnemyThatCrossedLineCount;

	private static string stageSoldItems;

	public static List<string> Stage_SoldItems;

	private static string stageCollectedRunesList;

	public static List<string> Stage_CollectedRunesList;

	public static string gameCollectedPermaRunesList;

	public static string gameCollectedTrinketsList;

	public static int gamePlayerMarks;

	private static string stageGameCollectedTrinketList;

	private static string stageCollectedTrinketList;

	public static List<string> Stage_CollectedTrinketList;

	public static List<string> Stage_GameCollectedTrinketList;

	private static string stageOfferedTrinketList;

	public static List<string> Stage_OfferedTrinketList;

	private static string stageBannedRuneList;

	public static List<string> Stage_BannedRunesList;

	private static string stagePermaRuneList;

	public static List<string> Stage_PermaRunesList;

	public static List<int> Stage_Gem_Armor_Count;

	public static List<int> Stage_Gem_Damage_Count;

	public static List<int> Stage_Gem_Holy_Count;

	public static List<int> Stage_Gem_Reload_Count;

	public static List<int> Stage_Gem_Regen_Count;

	public static List<string> Stage_EnemyThatKilledPlayer;

	public static int stageCurrentKillCount_Imp_Normal;

	private static int stageCurrentKillCount_Imp_Gold;

	private static int stageCurrentKillCount_Imp_Boss;

	private static int stageCurrentKillCount_Imp_Mark;

	private static int stageCurrentKillCount_Grunt;

	private static int stageCurrentKillCount_Troll;

	private static int stageCurrentKillCount_Priest;

	private static int stageCurrentKillCount_Gargoyle;

	private static int stageCurrentKillCount_Abomination;

	private static int stageCurrentKillCount_Centaur;

	private static int stageCurrentKillCount_Undertaker;

	private static int stageCurrentKillCount_Wheelbarrow;

	private static int stageCurrentKillCount_Flea;

	public static List<int> Stage_KillCount_Imp_Normal;

	public static List<int> Stage_KillCount_Imp_Gold;

	public static List<int> Stage_KillCount_Imp_Boss;

	public static List<int> Stage_KillCount_Imp_Mark;

	public static List<int> Stage_KillCount_Grunt;

	public static List<int> Stage_KillCount_Troll;

	public static List<int> Stage_KillCount_Priest;

	public static List<int> Stage_KillCount_Gargoyle;

	public static List<int> Stage_KillCount_Abomination;

	public static List<int> Stage_KillCount_Centaur;

	public static List<int> Stage_KillCount_Undertaker;

	public static List<int> Stage_KillCount_Wheelbarrow;

	public static List<int> Stage_KillCount_Flea;

	private static CallResult<LeaderboardScoresDownloaded_t> m_distanceScoreDownloadedResult;

	private static CallResult<LeaderboardScoresDownloaded_t> m_bestScoreDownloadedResult;

	static Analytics()
	{
		sessionId = "NoValidId";
		gameNumber = 0;
		winStreak = 0;
		inGame = false;
		isContinuedGame = false;
		hasRegisteredBossKill = false;
		hasKilledPhilip = false;
		playerID = "NoID";
		playerSteamID = "0";
		hasCompletedBestiary = false;
		currentBloodlustDuration = 0f;
		levelBossKilledInMelee = false;
		levelBossKillDistance = 0f;
		bossPhilipKilled = false;
		bossHughKilled = false;
		bossAmauryKilled = false;
		bossJoanKilled = false;
		bossBernardKilled = false;
		bossSlothKilled = false;
		gamePriestKillDistance = 0f;
		checkHasNotBeenHitBySlothZone = true;
		hasNotBeenHitBySlothZone = false;
		hasNotBeenHitDuringLevel = false;
		checkLevelPlayerNotBeingHit = true;
		checkHasKilledPriest = false;
		hasNotKilledPriest = false;
		bulletHasHitTwentyEnemies = false;
		bossKilledByHolyBullet = false;
		checkAllPriestKilledInLevel = true;
		allPriestInLevelKilled = false;
		allPriestInLevelKilled_Demo = false;
		levelBossKillCount = 0;
		gameCollectedGems = new Dictionary<string, int>();
		gameCollectedRunes_Temp = new Dictionary<string, int>();
		gameCollectedRunes_Perma = new Dictionary<string, int>();
		gameCollectedTrinket = new Dictionary<string, int>();
		playerInEpiphanyMode = false;
		levelKilledEverythingInEpiphany = false;
		enemyCrossedLineDuringEpiphany = false;
		hasStartedEpiphanyWithLowHealth = false;
		diedDuringEpiphany = false;
		shotBulletPerSeconds = 0;
		hasFlamethrowerBuild = false;
		diedFromLowHpImp = false;
		diedFromHolyPriest = false;
		notMovedForTwoMin = false;
		wasMovingLastFrame = true;
		playerIsMoving = false;
		hasFinishedLevelWithBaseDamageOnly = false;
		hasCompletedLevelWithOneHp = false;
		obtainedHolyTypeDuringOneGame = new List<string>();
		hasHealedFastInTwoSeconds = false;
		playerHpTwoSecondBefore = 0f;
		hasKilledTrollWithRevenge = false;
		hasKilledBossWithShadowAndPortal = false;
		hasKilledBossWithThreeBloodAndHoly = false;
		absorbedDamageByArmor = 0;
		stageGoldFromGoldenImpKill = 0;
		Imp_KillCount = 0;
		Grunt_KillCount = 0;
		Troll_KillCount = 0;
		Priest_KillCount = 0;
		Gargoyle_KillCount = 0;
		Abomination_KillCount = 0;
		Centaur_KillCount = 0;
		Undertaker_KillCount = 0;
		Wheelbarrow_KillCount = 0;
		Flea_KillCount = 0;
		bossShieldKillCount = 0;
		oneHitBigPlayerDamage = 0;
		bloodBatDrain = 0;
		boughtItemCountInTheSameShop = 0;
		Purchases_Rome = new Dictionary<string, bool>();
		Purchases_Lisbon = new Dictionary<string, bool>();
		Purchases_Naples = new Dictionary<string, bool>();
		Purchases_Lyon = new Dictionary<string, bool>();
		Purchases_Carcassonne = new Dictionary<string, bool>();
		Purchases_Constantinople = new Dictionary<string, bool>();
		hasDiscoveredShop_Rome = false;
		hasDiscoveredShop_Lisbon = false;
		hasDiscoveredShop_Naples = false;
		hasDiscoveredShop_Lyon = false;
		hasDiscoveredShop_Carcassonne = false;
		hasDiscoveredShop_Constantinople = false;
		hasDiscoveredAllShops = false;
		hasDiscoveredAllRooms = false;
		hasFoundSecretPassage = false;
		hasBoughtAllFromRome = false;
		hasBoughtAllFromLisbon = false;
		hasBoughtAllFromNaples = false;
		hasBoughtAllFromLyon = false;
		hasBoughtAllFromCarcassonne = false;
		hasBoughtAllFromConstantinople = false;
		hasBoughtAllItemsFromShops = false;
		hasUnlockedallBanPages = false;
		hasUnlockedGambler = false;
		hasUnlockedHildegarde = false;
		hasUnlockedMercenaries = false;
		hasUnlockedAllMercenariesType = false;
		hasRerolledRuneGate = false;
		shopRerollCount = 0;
		hasFoundTreasure_Gem = false;
		hasFoundTreasure_Mark = false;
		hasFoundTreasure_Reroll = false;
		hasFoundTreasure_AllType = false;
		hasOpenedDoorTo_Paris = false;
		hasOpenedDoorTo_Lisbon = false;
		hasOpenedDoorTo_Lyon = false;
		hasOpenedDoorTo_Constantinople = false;
		hasOpenedDoorTo_Avignon = false;
		hasOpenedDoorTo_Malta = false;
		hasStackedBigDamageOnDamocles = false;
		hasLaunchedGameSunday = false;
		isBestiaryComplete_A = false;
		isBestiaryComplete_B = false;
		isBestiaryComplete_C = false;
		isBestiaryComplete_D = false;
		isBestiaryComplete_E = false;
		isBestiaryComplete_O = false;
		isAllBestiaryComplete = false;
		hasBoughtUniqueGem = false;
		hasBoughtMeatDuringTheRun = false;
		hasKilledFinalBossWithoutMeat = false;
		discoveredLevels = "";
		hasEnteredAll5BasicLevels = false;
		hasEnteredFinalLevel = false;
		demoGameCollectedRunes = 0;
		demoAnyRuneMoreThan7 = false;
		demoPhilipKilledASunday = false;
		Gates = new Dictionary<string, int>();
		GatesPopularity = new Dictionary<string, int>();
		Runes = new Dictionary<string, int>();
		RunesPopularity = new Dictionary<string, int>();
		BannedRunes = new Dictionary<string, int>();
		Level_Gates = new Dictionary<string, int>();
		Level_GatesPopularity = new Dictionary<string, int>();
		Level_Runes = new Dictionary<string, int>();
		Level_RunesPopularity = new Dictionary<string, int>();
		KilledEnemyList = new Dictionary<string, int>();
		KilledByEnemyList = new Dictionary<string, int>();
		sessionPlayedGames = new List<string>();
		ShopUsedGold = 0;
		totalEarnedGold = 0;
		cummulativeBreakTime = 0f;
		breakTime = 0f;
		inBreakTime = false;
		BloodlustTimes = new List<float>();
		bloodlustIsActive = false;
		bossFightStarted = false;
		levelMeleeKills = 0;
		totalMeleeKills = 0;
		highestDamageDealt = 0;
		totalHitTargets = 0;
		totalEnemyKills = 0;
		TotalKilledBoss = 0;
		LevelKilledBossCount = 0;
		EnemyNameThatKilledPlayer = "";
		totalLevelKills = 0;
		hasWonGame = 0;
		checkHasKilledStageBoss = 0;
		CurrentStage = 0;
		Stage_CurrentStage = new List<int>();
		Stage_LevelID = new List<string>();
		Stage_HasKilledBoss = new List<int>();
		Stage_LastSegmentPlayed = new List<int>();
		Stage_Clean = new List<float>();
		stageTotalKill = 0;
		Stage_TotalEnemyKills = new List<int>();
		Stage_BossKillCount = new List<int>();
		stageHasPassedStage = 0;
		Stage_HasPassedStage = new List<int>();
		Stage_TotalEarnedGold = new List<int>();
		Stage_GoldFromGoldenImp = new List<int>();
		Stage_UsedGold = new List<int>();
		Stage_MeleeKills = new List<int>();
		stageEnemyThatCrossedLineCount = 0;
		stageSoldItems = "";
		Stage_SoldItems = new List<string>();
		stageCollectedRunesList = "";
		Stage_CollectedRunesList = new List<string>();
		gameCollectedPermaRunesList = "";
		gameCollectedTrinketsList = "";
		gamePlayerMarks = 0;
		stageGameCollectedTrinketList = "";
		stageCollectedTrinketList = "";
		Stage_CollectedTrinketList = new List<string>();
		Stage_GameCollectedTrinketList = new List<string>();
		stageOfferedTrinketList = "";
		Stage_OfferedTrinketList = new List<string>();
		stageBannedRuneList = "";
		Stage_BannedRunesList = new List<string>();
		stagePermaRuneList = "";
		Stage_PermaRunesList = new List<string>();
		Stage_Gem_Armor_Count = new List<int>();
		Stage_Gem_Damage_Count = new List<int>();
		Stage_Gem_Holy_Count = new List<int>();
		Stage_Gem_Reload_Count = new List<int>();
		Stage_Gem_Regen_Count = new List<int>();
		Stage_EnemyThatKilledPlayer = new List<string>();
		Stage_KillCount_Imp_Normal = new List<int>();
		Stage_KillCount_Imp_Gold = new List<int>();
		Stage_KillCount_Imp_Boss = new List<int>();
		Stage_KillCount_Imp_Mark = new List<int>();
		Stage_KillCount_Grunt = new List<int>();
		Stage_KillCount_Troll = new List<int>();
		Stage_KillCount_Priest = new List<int>();
		Stage_KillCount_Gargoyle = new List<int>();
		Stage_KillCount_Abomination = new List<int>();
		Stage_KillCount_Centaur = new List<int>();
		Stage_KillCount_Undertaker = new List<int>();
		Stage_KillCount_Wheelbarrow = new List<int>();
		Stage_KillCount_Flea = new List<int>();
		m_distanceScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();
		m_bestScoreDownloadedResult = new CallResult<LeaderboardScoresDownloaded_t>();
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetAchievement("ACH_FREEZE", out notMovedForTwoMin);
		}
		if (SteamManager.Initialized)
		{
			SteamUserStats.GetAchievement("ACH_HEAL_FAST", out hasHealedFastInTwoSeconds);
		}
	}

	public static void Init()
	{
		discordMessenger = Resources.Load<DiscordMessengerScriptableObject>("Analytics/DiscordMessengerSettings");
		googleSheetMessenger = Resources.Load<GoogleSheetMessageScriptableObject>("Analytics/GoogleSheetMessageSettings");
		opponentsManager = UnityEngine.Object.FindFirstObjectByType<OpponentsManager>();
		dataManagerScriptableObject = Resources.Load<Analytics_DataManagerScriptableObject>("Analytics/Analytics_DataManager");
		ShopData_Rome = dataManagerScriptableObject.ShopsData[0];
		ShopData_Lisbon = dataManagerScriptableObject.ShopsData[1];
		ShopData_Naples = dataManagerScriptableObject.ShopsData[2];
		ShopData_Lyon = dataManagerScriptableObject.ShopsData[3];
		ShopData_Carcassonne = dataManagerScriptableObject.ShopsData[4];
		ShopData_Constantinople = dataManagerScriptableObject.ShopsData[5];
		InitializePuchasesItemDictionnaries();
		if (R.gs.gameMode == GameMode.demo)
		{
			googleSheetMessenger.sheetUrl = googleSheetMessenger.DemoSheetUrl;
		}
		else if (R.gs.gameMode == GameMode.beta)
		{
			googleSheetMessenger.sheetUrl = googleSheetMessenger.BetaSheetUrl;
		}
		else if (R.gs.gameMode == GameMode.full)
		{
			googleSheetMessenger.sheetUrl = googleSheetMessenger.FullSheetUrl;
		}
		Data.Save();
		GenerateSessionId(8);
		if (DateTime.Now.DayOfWeek.ToString() == "Sunday")
		{
			hasLaunchedGameSunday = true;
		}
	}

	public static void GenerateSessionId(int length)
	{
		int num = 8;
		sessionId = "";
		num = ((length > 3) ? length : 8);
		new StringBuilder(num);
		System.Random random = new System.Random();
		for (int i = 0; i < num; i++)
		{
			sessionId += "abcdefghijklmnopqrstuvwxyz0123456789"[random.Next("abcdefghijklmnopqrstuvwxyz0123456789".Length)];
		}
	}

	public static void LevelStart()
	{
		if (CurrentStage == 0)
		{
			ResetGameData();
			cummulativeBreakTime = 0f;
		}
		LevelStartPlayTime = DateTime.UtcNow;
		inGame = true;
		SetDiscoveredLevels(R.CurrentLevelConfig().levelID);
	}

	public static void InitializeSteam()
	{
		GetSteamPlayerData();
	}

	public static void SendDataToDiscord(MonoBehaviour coroutineInstance)
	{
		if (R.gs.gameMode != GameMode.video && !Application.isEditor && discordMessenger != null && R.gs.sendPlayerData)
		{
			discordMessenger.SendData(coroutineInstance);
		}
	}

	public static void SendDataToGoogleSheet(MonoBehaviour coroutineInstance, int DataType)
	{
		if (R.gs.gameMode != GameMode.video && !Application.isEditor && googleSheetMessenger != null && R.gs.sendPlayerData)
		{
			googleSheetMessenger.SendData(coroutineInstance, DataType);
		}
	}

	public static void SendEnhancedDiscordData(MonoBehaviour coroutineInstance)
	{
		if (R.gs.gameMode != GameMode.video && !Application.isEditor && discordMessenger != null && R.gs.sendPlayerData)
		{
			discordMessenger.SendEnhancedDiscordMessage(coroutineInstance);
		}
	}

	public static void SendMessageToDiscord(MonoBehaviour coroutineInstance, string URL, string Content, bool isSilent)
	{
		if (R.gs.gameMode != GameMode.video && !Application.isEditor && discordMessenger != null && R.gs.sendPlayerData)
		{
			discordMessenger.SendDiscordMessage(coroutineInstance, URL, Content, isSilent);
		}
	}

	public static void AnalyticsDataInitialization()
	{
		SaveFile saveFile = Data.saveFile;
		if (discordMessenger == null || googleSheetMessenger == null || opponentsManager == null)
		{
			Init();
		}
		KilledEnemyList.Clear();
		KilledByEnemyList.Clear();
		KilledEnemyList = ToSip(saveFile.KilledEnemyListString);
		KilledByEnemyList = ToSip(saveFile.KilledByEnemyListString);
		Gates.Clear();
		Gates = ToSip(saveFile.Gates);
		Runes.Clear();
		BannedRunes.Clear();
		Runes = ToSip(saveFile.Runes);
		BannedRunes = ToSip(saveFile.BannedRunes);
		GatesPopularity.Clear();
		GatesPopularity = ToSip(saveFile.GatesPopularity);
		RunesPopularity.Clear();
		RunesPopularity = ToSip(saveFile.RunesPopularity);
		winStreak = saveFile.winStreak;
		highestDamageDealt = saveFile.highestDamageDealt;
		discoveredLevels = saveFile.discoveredLevels;
		hasDiscoveredShop_Rome = saveFile.hasDiscoveredShop_Rome;
		hasDiscoveredShop_Lisbon = saveFile.hasDiscoveredShop_Lisbon;
		hasDiscoveredShop_Lyon = saveFile.hasDiscoveredShop_Lyon;
		hasDiscoveredShop_Naples = saveFile.hasDiscoveredShop_Naples;
		hasDiscoveredShop_Carcassonne = saveFile.hasDiscoveredShop_Carcassonne;
		hasDiscoveredShop_Constantinople = saveFile.hasDiscoveredShop_Constantinople;
		LoadPuchasesItemDictionnaries();
		InitializeEnemyKilledCategories();
		InitializeBossKillCategory();
	}

	public static void UpdateSaveFileAnalyticsData()
	{
		SaveFile saveFile = Data.saveFile;
		saveFile.TotalPlayTime += TotalPlayTime;
		saveFile.totalBossesKilled += TotalKilledBoss;
		saveFile.totalMeleeKill += totalMeleeKills;
		saveFile.totalEnemyKilled += totalEnemyKills;
		saveFile.highestDamageDealt = highestDamageDealt;
		saveFile.sessionPlayTimes.Add(TotalPlayTime);
		if (winStreak > saveFile.bestWinStreak)
		{
			saveFile.bestWinStreak = winStreak;
		}
		if (levelBossKillCount > saveFile.maxLevelBossKillCount)
		{
			saveFile.maxLevelBossKillCount = levelBossKillCount;
		}
		saveFile.KilledByEnemyListString = ToList(KilledByEnemyList);
		saveFile.Gates = ToList(Gates);
		saveFile.Runes = ToList(Runes);
		saveFile.BannedRunes = ToList(BannedRunes);
		saveFile.GatesPopularity = ToList(GatesPopularity);
		saveFile.RunesPopularity = ToList(RunesPopularity);
		SavePuchasesItemDictionnaries();
		saveFile.KilledEnemyListString = ToList(KilledEnemyList);
		saveFile.winStreak = winStreak;
		saveFile.discoveredLevels = discoveredLevels;
	}

	public static void InitializeEnemyKilledCategories()
	{
		Imp_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("imp")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Grunt_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("grunt")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Troll_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("troll")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Priest_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("priest")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Gargoyle_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("gargoyle")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Abomination_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("abomination")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Centaur_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("centaur")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Undertaker_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("undertaker")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Wheelbarrow_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("wheelbarrow")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		Flea_KillCount = KilledEnemyList.Where((KeyValuePair<string, int> pair) => pair.Key.ToLower().Contains("flea")).Sum((KeyValuePair<string, int> pair) => pair.Value);
		if (KilledEnemyList.ContainsKey("Philip Shield"))
		{
			bossShieldKillCount = KilledEnemyList["Philip Shield"];
		}
	}

	public static void InitializeBossKillCategory()
	{
		if (!KilledEnemyList.ContainsKey("Philip the Fair"))
		{
			KilledEnemyList.Add("Philip the Fair", 0);
		}
		if (!KilledEnemyList.ContainsKey("Hugh of Semur"))
		{
			KilledEnemyList.Add("Hugh of Semur", 0);
		}
		if (!KilledEnemyList.ContainsKey("Simon and Amaury"))
		{
			KilledEnemyList.Add("Simon and Amaury", 0);
		}
		if (!KilledEnemyList.ContainsKey("Philip and Joan"))
		{
			KilledEnemyList.Add("Philip and Joan", 0);
		}
		if (!KilledEnemyList.ContainsKey("Bernard of Clairvaux"))
		{
			KilledEnemyList.Add("Bernard of Clairvaux", 0);
		}
		if (!KilledEnemyList.ContainsKey("Sloth"))
		{
			KilledEnemyList.Add("Sloth", 0);
		}
	}

	public static void GetGateChoiceScore(string A, string B)
	{
		A.ToLower();
		if (A.Contains("gem"))
		{
			GateScore(A, B);
		}
		else if (A.Contains("rune"))
		{
			RuneScore(A, B);
		}
	}

	public static void GateScore(string A, string B)
	{
		if (Gates.ContainsKey(A))
		{
			Gates[A]++;
		}
		else
		{
			Gates.Add(A, 1);
			GatesPopularity.Add(A, 1000);
		}
		if (!Gates.ContainsKey(B))
		{
			Gates.Add(B, 0);
			GatesPopularity.Add(B, 1000);
		}
		int ratingA = GatesPopularity[A];
		int ratingB = GatesPopularity[B];
		CalculateElo(ratingA, ratingB, aWin: true, out var resultA, out var resultB);
		GatesPopularity[A] = Mathf.RoundToInt(resultA);
		GatesPopularity[B] = Mathf.RoundToInt(resultB);
		if (Level_Gates.ContainsKey(A))
		{
			Level_Gates[A]++;
		}
		else
		{
			Level_Gates.Add(A, 1);
			Level_GatesPopularity.Add(A, 1000);
		}
		if (!Level_Gates.ContainsKey(B))
		{
			Level_Gates.Add(B, 0);
			Level_GatesPopularity.Add(B, 1000);
		}
		int ratingA2 = Level_GatesPopularity[A];
		int ratingB2 = Level_GatesPopularity[B];
		CalculateElo(ratingA2, ratingB2, aWin: true, out var resultA2, out var resultB2);
		Level_GatesPopularity[A] = Mathf.RoundToInt(resultA2);
		Level_GatesPopularity[B] = Mathf.RoundToInt(resultB2);
	}

	public static void RuneScore(string A, string B)
	{
		if (Runes.ContainsKey(A))
		{
			Runes[A]++;
		}
		else
		{
			Runes.Add(A, 1);
			RunesPopularity.Add(A, 1000);
		}
		if (!Runes.ContainsKey(B))
		{
			Runes.Add(B, 0);
			RunesPopularity.Add(B, 1000);
		}
		int ratingA = RunesPopularity[A];
		int ratingB = RunesPopularity[B];
		CalculateElo(ratingA, ratingB, aWin: true, out var resultA, out var resultB);
		RunesPopularity[A] = Mathf.RoundToInt(resultA);
		RunesPopularity[B] = Mathf.RoundToInt(resultB);
		if (Level_Runes.ContainsKey(A))
		{
			Level_Runes[A]++;
		}
		else
		{
			Level_Runes.Add(A, 1);
			Level_RunesPopularity.Add(A, 1000);
		}
		if (!Level_Runes.ContainsKey(B))
		{
			Level_Runes.Add(B, 0);
			Level_RunesPopularity.Add(B, 1000);
		}
		int ratingA2 = Level_RunesPopularity[A];
		int ratingB2 = Level_RunesPopularity[B];
		CalculateElo(ratingA2, ratingB2, aWin: true, out var resultA2, out var resultB2);
		Level_RunesPopularity[A] = Mathf.RoundToInt(resultA2);
		Level_RunesPopularity[B] = Mathf.RoundToInt(resultB2);
	}

	private static void CalculateElo(int ratingA, int ratingB, bool aWin, out float resultA, out float resultB)
	{
		float num = 1f / (1f + Mathf.Pow(10f, (float)(ratingB - ratingA) / 400f));
		float num2 = 0f;
		if (aWin)
		{
			num2 = 1f;
		}
		resultA = (float)ratingA + 20f * (num2 - num);
		resultB = (float)ratingB - 20f * (num2 - num);
	}

	public static int CheckOwnedGemCountAre20()
	{
		int num = 0;
		foreach (KeyValuePair<string, int> gameCollectedGem in gameCollectedGems)
		{
			if (gameCollectedGem.Value >= 20)
			{
				num++;
			}
		}
		return num;
	}

	public static bool CheckOwnedRuneCount()
	{
		int num = 0;
		int num2 = 0;
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<string, int> item in gameCollectedRunes_Temp)
		{
			if (item.Value > 0)
			{
				num2++;
			}
			if (num2 >= 6)
			{
				flag2 = true;
			}
		}
		foreach (KeyValuePair<string, int> item2 in gameCollectedRunes_Perma)
		{
			if (item2.Value > 0)
			{
				num++;
			}
			if (num >= 4)
			{
				flag = true;
			}
		}
		if (flag & flag2)
		{
			return true;
		}
		return false;
	}

	public static int CheckOwnedRuneCount_Demo()
	{
		int num = 0;
		foreach (KeyValuePair<string, int> item in gameCollectedRunes_Temp)
		{
			if (item.Value > 0)
			{
				num++;
			}
		}
		return num;
	}

	public static bool CheckOwnedRuneMaxCount_Demo()
	{
		bool result = false;
		foreach (KeyValuePair<string, int> item in gameCollectedRunes_Temp)
		{
			if (item.Value > 7)
			{
				result = true;
			}
		}
		return result;
	}

	public static void LevelComplete()
	{
		inGame = false;
		if (playerInEpiphanyMode)
		{
			diedDuringEpiphany = true;
		}
		playerInEpiphanyMode = false;
		allPriestInLevelKilled = false;
		allPriestInLevelKilled_Demo = false;
		if (MainManager.I.gameState == GameState.defeat)
		{
			ProcessLevelPlayTime();
			gameNumber++;
			gamePlayerMarks = 0;
			obtainedHolyTypeDuringOneGame.Clear();
			hasBoughtMeatDuringTheRun = false;
			UpdateStageData();
			sessionPlayedGames.Add(GetPlayedLevels());
			ClearInterStageData();
			if (!hasKilledPhilip)
			{
				ResetWinStreak();
			}
			SaveAnalytics();
		}
		_ = MainManager.I.gameState;
		_ = 3;
	}

	public static void BackToMenu()
	{
		inGame = false;
	}

	public static void SaveAnalytics()
	{
		UpdateSaveFileAnalyticsData();
	}

	public static void GameRestarted()
	{
		if (inGame)
		{
			ResetWinStreak();
		}
		ChangeStage();
	}

	public static void NewGame()
	{
		inGame = true;
		CurrentStage = 0;
		gameCollectedPermaRunesList = "";
		gameCollectedTrinketsList = "";
		gamePlayerMarks = 0;
		TotalPlayTime = 0f;
		ClearStageData();
		ClearInterStageData();
		ResetGameData();
	}

	public static void ResetGameData()
	{
		hasKilledPhilip = false;
		levelMeleeKills = 0;
		totalEarnedGold = 0;
		ShopUsedGold = 0;
		LevelKilledBossCount = 0;
		bloodlustIsActive = false;
		EnemyNameThatKilledPlayer = "";
		totalLevelKills = 0;
		bossFightStarted = false;
		hasWonGame = 0;
		Level_Gates.Clear();
		Level_GatesPopularity.Clear();
		levelBossKilledInMelee = false;
		checkHasNotBeenHitBySlothZone = true;
		hasNotBeenHitDuringLevel = false;
		checkLevelPlayerNotBeingHit = true;
		checkHasKilledPriest = false;
		hasNotKilledPriest = false;
		playerInEpiphanyMode = false;
		levelKilledEverythingInEpiphany = false;
		enemyCrossedLineDuringEpiphany = false;
		diedDuringEpiphany = false;
		bossKilledByHolyBullet = false;
		hasStartedEpiphanyWithLowHealth = false;
		absorbedDamageByArmor = 0;
		shotBulletPerSeconds = 0;
		checkAllPriestKilledInLevel = true;
		allPriestInLevelKilled = false;
		levelBossKillCount = 0;
		allPriestInLevelKilled_Demo = false;
		obtainedHolyTypeDuringOneGame.Clear();
		hasRegisteredBossKill = false;
		checkHasKilledStageBoss = 0;
		gameCollectedGems.Clear();
		gameCollectedRunes_Temp.Clear();
		gameCollectedRunes_Perma.Clear();
		gameCollectedTrinket.Clear();
		playerHpTwoSecondBefore = 0f;
		boughtItemCountInTheSameShop = 0;
		stageGameCollectedTrinketList = "";
		isContinuedGame = false;
		shopRerollCount = 0;
		bloodBatDrain = 0;
		CalculateShotBulletPerSeconds();
	}

	public static void ResetWinStreak()
	{
		if (CurrentStage == 0 && !hasKilledPhilip)
		{
			winStreak = 0;
		}
	}

	public static void ChangeStage()
	{
		CurrentStage++;
		ClearInterStageData();
	}

	public static void EndOfStageProcess()
	{
		ProcessLevelPlayTime();
	}

	public static void UpdateStageData()
	{
		Stage_CurrentStage.Add(CurrentStage);
		if (CurrentStage == 0)
		{
			Stage_LevelID.Add(R.CurrentLevelConfig().levelID + "0");
		}
		else if (CurrentStage == 5)
		{
			Stage_LevelID.Add(R.CurrentLevelConfig().levelID + MainManager.I.endlessLevel);
		}
		else
		{
			Stage_LevelID.Add(R.CurrentLevelConfig().levelID);
		}
		if (Data.saveFile.currentGameSave.hp <= 0f)
		{
			Stage_EnemyThatKilledPlayer.Add(EnemyNameThatKilledPlayer);
		}
		else
		{
			Stage_EnemyThatKilledPlayer.Add("");
		}
		Stage_HasKilledBoss.Add(checkHasKilledStageBoss);
		Stage_LastSegmentPlayed.Add(MainManager.I.currentSegment);
		Stage_TotalEnemyKills.Add(stageTotalKill);
		Stage_BossKillCount.Add(levelBossKillCount);
		Stage_HasPassedStage.Add(stageHasPassedStage);
		Stage_TotalEarnedGold.Add(totalEarnedGold - Stage_TotalEarnedGold.Sum());
		Stage_GoldFromGoldenImp.Add(stageGoldFromGoldenImpKill);
		Stage_UsedGold.Add(ShopUsedGold - Stage_UsedGold.Sum());
		Stage_MeleeKills.Add(levelMeleeKills - Stage_MeleeKills.Sum());
		Stage_SoldItems.Add(stageSoldItems);
		Stage_CollectedRunesList.Add(stageCollectedRunesList);
		Stage_GameCollectedTrinketList.Add(stageGameCollectedTrinketList);
		Stage_CollectedTrinketList.Add(stageCollectedTrinketList);
		Stage_OfferedTrinketList.Add(stageOfferedTrinketList);
		Stage_BannedRunesList.Add(stageBannedRuneList);
		Stage_PermaRunesList.Add(stagePermaRuneList);
		gamePlayerMarks = Data.saveFile.currentGameSave.marks;
		Stage_Gem_Armor_Count.Add(GetDicValueCount1(Level_Gates, "armor") - Stage_Gem_Armor_Count.Sum());
		Stage_Gem_Damage_Count.Add(GetDicValueCount1(Level_Gates, "gem_damage") - Stage_Gem_Damage_Count.Sum());
		Stage_Gem_Holy_Count.Add(GetDicValueCount1(Level_Gates, "holy") - Stage_Gem_Holy_Count.Sum());
		Stage_Gem_Reload_Count.Add(GetDicValueCount1(Level_Gates, "reload") - Stage_Gem_Reload_Count.Sum());
		Stage_Gem_Regen_Count.Add(GetDicValueCount1(Level_Gates, "regen") - Stage_Gem_Regen_Count.Sum());
		Stage_Clean.Add(GetStageClean());
		Stage_KillCount_Imp_Normal.Add(stageCurrentKillCount_Imp_Normal);
		Stage_KillCount_Imp_Gold.Add(stageCurrentKillCount_Imp_Gold);
		Stage_KillCount_Imp_Boss.Add(stageCurrentKillCount_Imp_Boss);
		Stage_KillCount_Imp_Mark.Add(stageCurrentKillCount_Imp_Mark);
		Stage_KillCount_Grunt.Add(stageCurrentKillCount_Grunt);
		Stage_KillCount_Troll.Add(stageCurrentKillCount_Troll);
		Stage_KillCount_Priest.Add(stageCurrentKillCount_Priest);
		Stage_KillCount_Gargoyle.Add(stageCurrentKillCount_Gargoyle);
		Stage_KillCount_Abomination.Add(stageCurrentKillCount_Abomination);
		Stage_KillCount_Centaur.Add(stageCurrentKillCount_Centaur);
		Stage_KillCount_Undertaker.Add(stageCurrentKillCount_Undertaker);
		Stage_KillCount_Wheelbarrow.Add(stageCurrentKillCount_Wheelbarrow);
		Stage_KillCount_Flea.Add(stageCurrentKillCount_Flea);
	}

	private static void ClearInterStageData()
	{
		stageSoldItems = "";
		stageGoldFromGoldenImpKill = 0;
		stageCurrentKillCount_Imp_Normal = 0;
		stageCurrentKillCount_Imp_Gold = 0;
		stageCurrentKillCount_Imp_Boss = 0;
		stageCurrentKillCount_Imp_Mark = 0;
		stageCurrentKillCount_Grunt = 0;
		stageCurrentKillCount_Troll = 0;
		stageCurrentKillCount_Priest = 0;
		stageCurrentKillCount_Gargoyle = 0;
		stageCurrentKillCount_Abomination = 0;
		stageCurrentKillCount_Centaur = 0;
		stageCurrentKillCount_Undertaker = 0;
		stageCurrentKillCount_Wheelbarrow = 0;
		stageCurrentKillCount_Flea = 0;
		bloodlustIsActive = false;
		levelBossKilledInMelee = false;
		checkHasNotBeenHitBySlothZone = true;
		checkLevelPlayerNotBeingHit = true;
		hasNotBeenHitDuringLevel = false;
		checkHasKilledPriest = false;
		hasNotKilledPriest = false;
		playerInEpiphanyMode = false;
		levelKilledEverythingInEpiphany = false;
		enemyCrossedLineDuringEpiphany = false;
		bossKilledByHolyBullet = false;
		hasStartedEpiphanyWithLowHealth = false;
		absorbedDamageByArmor = 0;
		shotBulletPerSeconds = 0;
		checkAllPriestKilledInLevel = true;
		allPriestInLevelKilled = false;
		checkHasKilledStageBoss = 0;
		hasRegisteredBossKill = false;
		hasFinishedLevelWithBaseDamageOnly = false;
		stageTotalKill = 0;
		levelBossKillCount = 0;
		stageHasPassedStage = 0;
		stageCollectedRunesList = "";
		stageCollectedTrinketList = "";
		stageOfferedTrinketList = "";
		stageBannedRuneList = "";
		stagePermaRuneList = "";
		boughtItemCountInTheSameShop = 0;
	}

	private static void ClearStageData()
	{
		Stage_CurrentStage.Clear();
		Stage_LevelID.Clear();
		Stage_HasKilledBoss.Clear();
		Stage_LastSegmentPlayed.Clear();
		Stage_Clean.Clear();
		Stage_TotalEnemyKills.Clear();
		Stage_EnemyThatKilledPlayer.Clear();
		Stage_TotalEarnedGold.Clear();
		Stage_GoldFromGoldenImp.Clear();
		Stage_UsedGold.Clear();
		Stage_MeleeKills.Clear();
		stageEnemyThatCrossedLineCount = 0;
		Stage_BossKillCount.Clear();
		Stage_HasPassedStage.Clear();
		Stage_Gem_Armor_Count.Clear();
		Stage_Gem_Damage_Count.Clear();
		Stage_Gem_Holy_Count.Clear();
		Stage_Gem_Reload_Count.Clear();
		Stage_Gem_Regen_Count.Clear();
		Stage_SoldItems.Clear();
		Stage_CollectedRunesList.Clear();
		Stage_GameCollectedTrinketList.Clear();
		Stage_CollectedTrinketList.Clear();
		Stage_OfferedTrinketList.Clear();
		Stage_BannedRunesList.Clear();
		Stage_PermaRunesList.Clear();
		stageGoldFromGoldenImpKill = 0;
		Stage_KillCount_Imp_Normal.Clear();
		Stage_KillCount_Imp_Gold.Clear();
		Stage_KillCount_Imp_Boss.Clear();
		Stage_KillCount_Imp_Mark.Clear();
		Stage_KillCount_Grunt.Clear();
		Stage_KillCount_Troll.Clear();
		Stage_KillCount_Priest.Clear();
		Stage_KillCount_Gargoyle.Clear();
		Stage_KillCount_Abomination.Clear();
		Stage_KillCount_Centaur.Clear();
		Stage_KillCount_Undertaker.Clear();
		Stage_KillCount_Wheelbarrow.Clear();
		Stage_KillCount_Flea.Clear();
	}

	public static string GetPlayedLevels()
	{
		string text = "";
		foreach (string item in Stage_LevelID)
		{
			text += item;
		}
		return text;
	}

	public static (string name, int rating) GetMostPopularGateRune()
	{
		if (RunesPopularity.Count != 0)
		{
			KeyValuePair<string, int> keyValuePair = RunesPopularity.Aggregate((KeyValuePair<string, int> x, KeyValuePair<string, int> y) => (x.Value <= y.Value) ? y : x);
			return (name: keyValuePair.Key, rating: keyValuePair.Value);
		}
		return (name: "None", rating: 0);
	}

	public static (string name, int rating) GetMostPopularGem()
	{
		if (GatesPopularity.Count != 0)
		{
			KeyValuePair<string, int> keyValuePair = GatesPopularity.Aggregate((KeyValuePair<string, int> x, KeyValuePair<string, int> y) => (x.Value <= y.Value) ? y : x);
			return (name: keyValuePair.Key, rating: keyValuePair.Value);
		}
		return (name: "None", rating: 0);
	}

	public static string GetMostPopularGemDesc()
	{
		if (GatesPopularity.Count != 0)
		{
			return R.ItemDescription(GatesPopularity.Aggregate((KeyValuePair<string, int> x, KeyValuePair<string, int> y) => (x.Value <= y.Value) ? y : x).Key);
		}
		return "None";
	}

	public static string GetMostLethalEnemy()
	{
		if (KilledByEnemyList.Count != 0)
		{
			return KilledByEnemyList.Aggregate((KeyValuePair<string, int> x, KeyValuePair<string, int> y) => (x.Value <= y.Value) ? y : x).Key;
		}
		return "None";
	}

	public static string GetTop3RunesNames()
	{
		string text = "";
		new List<string>();
		foreach (string item in GetTop3DictionaryValue(RunesPopularity))
		{
			text = text + R.ItemConfigByID(item).ItemNameTranslated() + "\n";
		}
		return text;
	}

	public static string GetTop3BannedRunesNames()
	{
		string text = "";
		new List<string>();
		foreach (string item in GetTop3DictionaryValue(BannedRunes))
		{
			text = text + R.ItemConfigByID(item).ItemNameTranslated() + "\n";
		}
		return text;
	}

	public static string GetTopBannedRunesNames()
	{
		List<string> list = new List<string>();
		list = GetTop3DictionaryValue(BannedRunes);
		if (list.Count > 0)
		{
			return R.ItemConfigByID(list[0]).ItemNameTranslated();
		}
		return "";
	}

	public static void GemToSell(string itemId)
	{
		if (itemId.Contains("gem") && !itemId.Contains("rune") && !itemId.Contains("trinket") && gameCollectedGems.TryGetValue(itemId, out var value) && value > 0)
		{
			gameCollectedGems[itemId]--;
		}
		GemSold(itemId);
	}

	public static void GemSold(string ChosenItem)
	{
		stageSoldItems = stageSoldItems + ChosenItem + " | ";
		if (gameCollectedGems.ContainsKey(ChosenItem))
		{
			gameCollectedGems[ChosenItem]--;
			if (gameCollectedGems[ChosenItem] < 0)
			{
				gameCollectedGems[ChosenItem] = 0;
			}
		}
	}

	public static void AcquiredItem(string itemId)
	{
		CalculateShotBulletPerSeconds();
		CheckPurchasedItemInDictionnaries(itemId);
		if (itemId.Contains("gem") && !itemId.Contains("rune"))
		{
			if (gameCollectedGems.ContainsKey(itemId))
			{
				gameCollectedGems[itemId]++;
			}
			else
			{
				gameCollectedGems.Add(itemId, 1);
			}
		}
		if (itemId.Contains("-permanent"))
		{
			if (itemId.Contains("rune") && !itemId.Contains("trinket"))
			{
				if (gameCollectedRunes_Perma.ContainsKey(itemId))
				{
					gameCollectedRunes_Perma[itemId]++;
				}
				else
				{
					gameCollectedRunes_Perma.Add(itemId, 1);
				}
				gameCollectedPermaRunesList = gameCollectedPermaRunesList + itemId + " | ";
				stagePermaRuneList = stagePermaRuneList + itemId + " | ";
				CheckIfFlamethrowerBuild();
				ClearGameRuneDictionnary();
			}
		}
		else if (itemId.Contains("rune") && !itemId.Contains("trinket"))
		{
			if (gameCollectedRunes_Temp.ContainsKey(itemId))
			{
				gameCollectedRunes_Temp[itemId]++;
			}
			else
			{
				gameCollectedRunes_Temp.Add(itemId, 1);
			}
			stageCollectedRunesList = stageCollectedRunesList + itemId + " | ";
			CheckIfFlamethrowerBuild();
			if (itemId.Contains("_holy") && !obtainedHolyTypeDuringOneGame.Contains(itemId))
			{
				obtainedHolyTypeDuringOneGame.Add(itemId);
			}
		}
		if (itemId.Contains("trinket"))
		{
			if (gameCollectedTrinket.ContainsKey(itemId))
			{
				gameCollectedTrinket[itemId]++;
			}
			else
			{
				gameCollectedTrinket.Add(itemId, 1);
			}
			gameCollectedTrinketsList = gameCollectedTrinketsList + itemId + " | ";
			stageGameCollectedTrinketList = stageGameCollectedTrinketList + itemId + " | ";
			stageCollectedTrinketList = stageCollectedTrinketList + itemId + " | ";
			if (itemId.Contains("trinket_extension"))
			{
				hasBoughtUniqueGem = true;
			}
		}
		if (CheckIfItemIsMeat(itemId))
		{
			hasBoughtMeatDuringTheRun = true;
		}
	}

	private static void CheckIfFlamethrowerBuild()
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (stageCollectedRunesList.Contains("noise"))
		{
			flag2 = true;
		}
		if (gameCollectedPermaRunesList.Contains("noise"))
		{
			flag2 = true;
		}
		if (stageCollectedRunesList.Contains("aura"))
		{
			flag = true;
		}
		if (gameCollectedPermaRunesList.Contains("aura"))
		{
			flag = true;
		}
		if (stageCollectedRunesList.Contains("fire"))
		{
			flag3 = true;
		}
		if (gameCollectedPermaRunesList.Contains("fire"))
		{
			flag3 = true;
		}
		if (flag2 & flag & flag3)
		{
			hasFlamethrowerBuild = true;
		}
	}

	private static bool CheckIfItemIsMeat(string itemId)
	{
		if (itemId.Contains("Ham") || itemId.Contains("Sausage Omelette") || itemId.Contains("Sausages") || itemId.Contains("Studded Die") || itemId.Contains("Spit Roast"))
		{
			return true;
		}
		return false;
	}

	public static void AddBannedItem(string item)
	{
		stageBannedRuneList = stageBannedRuneList + item + " | ";
		if (BannedRunes.ContainsKey(item))
		{
			BannedRunes[item]++;
		}
		else
		{
			BannedRunes.Add(item, 1);
		}
	}

	public static void AddOfferedItem(string item)
	{
		stageOfferedTrinketList = stageOfferedTrinketList + item + " | ";
	}

	private static void ClearGameRuneDictionnary()
	{
		gameCollectedRunes_Temp.Clear();
	}

	public static void ProcessLevelPlayTime()
	{
		float num = (float)(DateTime.UtcNow - LevelStartPlayTime).TotalSeconds - cummulativeBreakTime;
		TotalPlayTime += num;
	}

	public static void BloodLustStarted()
	{
		if (!bloodlustIsActive)
		{
			breakTime = 0f;
			BloodlustStartTime = DateTime.UtcNow;
			bloodlustIsActive = true;
		}
	}

	public static void BloodlustEnded()
	{
		float num = 0f;
		num = (float)(DateTime.UtcNow - BloodlustStartTime).TotalSeconds - breakTime;
		BloodlustTimes.Add(num);
		bloodlustIsActive = false;
		currentBloodlustDuration = Mathf.Round(num * 100f) / 100f;
	}

	public static void BreakTimeStarted()
	{
		breakTime = 0f;
		startBreakTime = DateTime.UtcNow;
		inBreakTime = true;
	}

	public static void BreakTimeEnded()
	{
		if (inBreakTime)
		{
			breakTime = (float)(DateTime.UtcNow - startBreakTime).TotalSeconds;
			startBreakTime = DateTime.UtcNow;
			inBreakTime = false;
			cummulativeBreakTime += breakTime;
		}
	}

	public static void BossFightIsStarted(bool isBoss)
	{
		if (isBoss && !bossFightStarted)
		{
			bossFightStarted = true;
		}
	}

	public static void BossFightEnded()
	{
		if (!R.InTutorial())
		{
			bossFightStarted = false;
			stageHasPassedStage = 1;
			if (Stage_HasPassedStage.Sum() >= 4)
			{
				hasWonGame = 1;
			}
			levelBossKillCount = MainManager.I.bossKillCount;
		}
	}

	public static void StartTrackEpiphany()
	{
		playerInEpiphanyMode = true;
		enemyCrossedLineDuringEpiphany = false;
		CalculateShotBulletPerSeconds();
		if ((double)Data.saveFile.currentGameSave.hp <= (double)Player.MaxHP() * 0.1)
		{
			hasStartedEpiphanyWithLowHealth = true;
		}
		else
		{
			hasStartedEpiphanyWithLowHealth = false;
		}
	}

	public static void EndTrackEpiphany()
	{
		if (playerInEpiphanyMode)
		{
			playerInEpiphanyMode = false;
			CalculateShotBulletPerSeconds();
			if (!enemyCrossedLineDuringEpiphany)
			{
				levelKilledEverythingInEpiphany = true;
			}
		}
	}

	public static void isPlayerMoving()
	{
		if (notMovedForTwoMin)
		{
			return;
		}
		bool flag = In.LeftHeld() || In.RightHeld();
		if (flag != wasMovingLastFrame)
		{
			if (!flag)
			{
				StartTrackMove();
			}
			else
			{
				EndTrackMove();
			}
		}
		playerIsMoving = flag;
		wasMovingLastFrame = flag;
		if (!playerIsMoving)
		{
			currentNonMoveTime += Time.deltaTime;
			if (!notMovedForTwoMin && currentNonMoveTime > 120f)
			{
				notMovedForTwoMin = true;
			}
		}
	}

	public static void StartTrackMove()
	{
		breakTime = 0f;
	}

	public static void EndTrackMove()
	{
		currentNonMoveTime = 0f;
	}

	public static void CheckOpenedDoor(string doorName)
	{
		string text = doorName.ToLower();
		if (text.Contains("paris"))
		{
			hasOpenedDoorTo_Paris = true;
		}
		if (text.Contains("instanbul"))
		{
			hasOpenedDoorTo_Constantinople = true;
		}
		if (text.Contains("avignon"))
		{
			hasOpenedDoorTo_Avignon = true;
		}
		if (text.Contains("malta"))
		{
			hasOpenedDoorTo_Malta = true;
		}
	}

	public static void CheckCurrentShopName(string shopName)
	{
		if (shopName == "rome")
		{
			hasDiscoveredShop_Rome = true;
			Data.saveFile.hasDiscoveredShop_Rome = true;
		}
		if (shopName == "lisbon")
		{
			hasDiscoveredShop_Lisbon = true;
			Data.saveFile.hasDiscoveredShop_Lisbon = true;
		}
		if (shopName == "lyon")
		{
			hasDiscoveredShop_Lyon = true;
			Data.saveFile.hasDiscoveredShop_Lyon = true;
		}
		if (shopName == "naples")
		{
			hasDiscoveredShop_Naples = true;
			Data.saveFile.hasDiscoveredShop_Naples = true;
		}
		if (shopName == "mercs")
		{
			hasDiscoveredShop_Carcassonne = true;
			Data.saveFile.hasDiscoveredShop_Carcassonne = true;
		}
		if (shopName == "constantinople")
		{
			hasDiscoveredShop_Constantinople = true;
			Data.saveFile.hasDiscoveredShop_Constantinople = true;
		}
		if (hasDiscoveredShop_Rome && hasDiscoveredShop_Lisbon && hasDiscoveredShop_Lyon && hasDiscoveredShop_Naples && hasDiscoveredShop_Carcassonne && hasDiscoveredShop_Constantinople)
		{
			hasDiscoveredAllShops = true;
		}
	}

	public static void CheckOpenedPassage(string passageName)
	{
		if (passageName == "lisbon")
		{
			hasOpenedDoorTo_Lisbon = true;
		}
		if (passageName == "lyon")
		{
			hasOpenedDoorTo_Lyon = true;
		}
	}

	public static void CheckHasDiscoveredAllRooms(string roomName)
	{
		List<string> visitedCatacombRooms = Data.saveFile.visitedCatacombRooms;
		if (!visitedCatacombRooms.Contains(roomName))
		{
			visitedCatacombRooms.Add(roomName);
			if (visitedCatacombRooms.Count >= 18)
			{
				hasDiscoveredAllRooms = true;
			}
		}
	}

	public static void CheckHasRerolledRuneGate()
	{
		hasRerolledRuneGate = true;
	}

	public static void CheckLootedCatacombTreasure(string type)
	{
		if (type == "Gem")
		{
			hasFoundTreasure_Gem = true;
		}
		if (type == "Mark")
		{
			hasFoundTreasure_Mark = true;
		}
		if (type == "Reroll")
		{
			hasFoundTreasure_Reroll = true;
		}
		if (hasFoundTreasure_Gem && hasFoundTreasure_Mark && hasFoundTreasure_Reroll)
		{
			hasFoundTreasure_AllType = true;
		}
	}

	public static void AddUsedGolds(int UsedGoldCount)
	{
		ShopUsedGold += UsedGoldCount;
		boughtItemCountInTheSameShop++;
	}

	public static void AddTotalEarnedGolds(int amount)
	{
		totalEarnedGold += amount;
	}

	public static void AddGoldFromGoldenImp(float amount)
	{
		stageGoldFromGoldenImpKill += (int)(amount * Player.GoldMultiplier());
	}

	private static void InitializePuchasesItemDictionnaries()
	{
		if (Purchases_Rome.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Rome.offeredItems;
			foreach (ItemConfig itemConfig in offeredItems)
			{
				Purchases_Rome.Add(itemConfig.ItemId, value: false);
			}
		}
		if (Purchases_Lisbon.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Lisbon.offeredItems;
			foreach (ItemConfig itemConfig2 in offeredItems)
			{
				Purchases_Lisbon.Add(itemConfig2.ItemId, value: false);
			}
		}
		if (Purchases_Naples.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Naples.offeredItems;
			foreach (ItemConfig itemConfig3 in offeredItems)
			{
				Purchases_Naples.Add(itemConfig3.ItemId, value: false);
			}
		}
		if (Purchases_Lyon.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Lyon.offeredItems;
			foreach (ItemConfig itemConfig4 in offeredItems)
			{
				Purchases_Lyon.Add(itemConfig4.ItemId, value: false);
			}
		}
		if (Purchases_Carcassonne.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Carcassonne.offeredItems;
			foreach (ItemConfig itemConfig5 in offeredItems)
			{
				Purchases_Carcassonne.Add(itemConfig5.ItemId, value: false);
			}
		}
		if (Purchases_Constantinople.Count == 0)
		{
			ItemConfig[] offeredItems = ShopData_Constantinople.offeredItems;
			foreach (ItemConfig itemConfig6 in offeredItems)
			{
				Purchases_Constantinople.Add(itemConfig6.ItemId, value: false);
			}
		}
	}

	private static void LoadPuchasesItemDictionnaries()
	{
		LoadSavedStringBoolList(Purchases_Rome, Data.saveFile.PurchasedIn_Rome);
		LoadSavedStringBoolList(Purchases_Lisbon, Data.saveFile.PurchasedIn_Lisbon);
		LoadSavedStringBoolList(Purchases_Naples, Data.saveFile.PurchasedIn_Naples);
		LoadSavedStringBoolList(Purchases_Lyon, Data.saveFile.PurchasedIn_Lyon);
		LoadSavedStringBoolList(Purchases_Carcassonne, Data.saveFile.PurchasedIn_Carcassonne);
		LoadSavedStringBoolList(Purchases_Constantinople, Data.saveFile.PurchasedIn_Constantinople);
	}

	private static void SavePuchasesItemDictionnaries()
	{
		Data.saveFile.PurchasedIn_Rome = ToList_Bool(Purchases_Rome);
		Data.saveFile.PurchasedIn_Lisbon = ToList_Bool(Purchases_Lisbon);
		Data.saveFile.PurchasedIn_Naples = ToList_Bool(Purchases_Naples);
		Data.saveFile.PurchasedIn_Lyon = ToList_Bool(Purchases_Lyon);
		Data.saveFile.PurchasedIn_Carcassonne = ToList_Bool(Purchases_Carcassonne);
		Data.saveFile.PurchasedIn_Constantinople = ToList_Bool(Purchases_Constantinople);
	}

	private static void CheckPurchasedItemInDictionnaries(string itemId)
	{
		int num = itemId.LastIndexOf('-');
		string key = itemId;
		if (num >= 0)
		{
			key = itemId.Substring(0, num);
		}
		if (Purchases_Rome.ContainsKey(key))
		{
			Purchases_Rome[key] = true;
			hasBoughtAllFromRome = CheckHasBoughtAllItemFromShop(Purchases_Rome);
		}
		else if (Purchases_Lisbon.ContainsKey(key))
		{
			Purchases_Lisbon[key] = true;
			hasBoughtAllFromLisbon = CheckHasBoughtAllItemFromShop(Purchases_Lisbon);
		}
		else if (Purchases_Naples.ContainsKey(key))
		{
			Purchases_Naples[key] = true;
			hasBoughtAllFromNaples = CheckHasBoughtAllItemFromShop(Purchases_Naples);
		}
		else if (Purchases_Lyon.ContainsKey(key))
		{
			Purchases_Lyon[key] = true;
			hasBoughtAllFromLyon = CheckHasBoughtAllItemFromShop(Purchases_Lyon);
		}
		else if (Purchases_Carcassonne.ContainsKey(key))
		{
			Purchases_Carcassonne[key] = true;
			hasBoughtAllFromCarcassonne = CheckHasBoughtAllItemFromShop(Purchases_Carcassonne);
		}
		else if (Purchases_Constantinople.ContainsKey(key))
		{
			Purchases_Constantinople[key] = true;
			hasBoughtAllFromConstantinople = CheckHasBoughtAllItemFromShop(Purchases_Constantinople);
		}
		else if (hasBoughtAllFromRome && hasBoughtAllFromLisbon && hasBoughtAllFromNaples && hasBoughtAllFromLyon && hasBoughtAllFromCarcassonne && hasBoughtAllFromConstantinople)
		{
			hasBoughtAllItemsFromShops = true;
		}
	}

	public static bool CheckHasBoughtAllItemFromShop(Dictionary<string, bool> Dict)
	{
		return Dict.Values.All((bool bought) => bought);
	}

	public static void CheckUnlockedBanPage()
	{
		if (Data.saveFile.banPages.All((bool x) => x))
		{
			hasUnlockedallBanPages = true;
		}
	}

	public static void MakingDeal()
	{
		hasUnlockedGambler = true;
	}

	public static void CheckUnlockedMercenaries(string mercName)
	{
		List<string> mercenaries = Data.saveFile.currentGameSave.mercenaries;
		if (mercenaries.Count() >= 1)
		{
			hasUnlockedMercenaries = true;
		}
		if (mercenaries.Count() >= 6)
		{
			hasUnlockedAllMercenariesType = true;
		}
	}

	public static void CheckRerollCount()
	{
		shopRerollCount++;
	}

	public static void AddFullyAbsorbedDamage(int amount)
	{
		if (amount > absorbedDamageByArmor)
		{
			absorbedDamageByArmor = amount;
			oneHitBigPlayerDamage = amount;
		}
	}

	public static void CheckBigDamageFromOneBullet(int amount)
	{
		oneHitBigPlayerDamage = amount;
		UpdateHighestDamageDealt(amount);
	}

	public static void AddMeleeDamage(int amount)
	{
		levelMeleeKills++;
		totalMeleeKills++;
		checkLevelPlayerNotBeingHit = false;
		if (amount > highestDamageDealt)
		{
			highestDamageDealt = amount;
		}
		if ((float)amount * Player.RevengeMultiplier() > (float)highestDamageDealt)
		{
			highestDamageDealt = (int)((float)amount * Player.RevengeMultiplier());
		}
	}

	public static void CalculateShotBulletPerSeconds()
	{
		int num = Player.SideCannonsPairAmount();
		shotBulletPerSeconds = Mathf.RoundToInt((float)Mathf.RoundToInt(1f / Player.ReloadTime() * 100f) / 100f * (float)(1 + num));
	}

	public static void UpdateHighestDamageDealt(int amount)
	{
		if (amount > highestDamageDealt)
		{
			highestDamageDealt = amount;
		}
	}

	public static void GetKillData(float zVal, OpponentPool pool)
	{
		totalEnemyKills++;
		totalLevelKills++;
		stageTotalKill++;
		float num = 2.6f;
		Mathf.Abs(zVal - num);
		string opponentName = pool.config.opponentName;
		pool.config.opponentName.ToLower();
		if (pool.config.opponentName.Equals("Philip the Fair"))
		{
			bossPhilipKilled = true;
			levelBossKillDistance = zVal;
		}
		if (pool.config.opponentName.Equals("Hugh of Semur"))
		{
			bossHughKilled = true;
			levelBossKillDistance = zVal;
		}
		if (pool.config.opponentName.Equals("Simon and Amaury"))
		{
			bossAmauryKilled = true;
			levelBossKillDistance = zVal;
		}
		if (pool.config.opponentName.Equals("Philip and Joan"))
		{
			bossJoanKilled = true;
			levelBossKillDistance = zVal;
		}
		if (pool.config.opponentName.Equals("Bernard of Clairvaux"))
		{
			bossBernardKilled = true;
			levelBossKillDistance = zVal;
		}
		if (pool.config.opponentName.Equals("Sloth"))
		{
			bossSlothKilled = true;
			levelBossKillDistance = zVal;
			if (!hasBoughtMeatDuringTheRun)
			{
				hasKilledFinalBossWithoutMeat = true;
			}
		}
		if (pool.config.opponentName.ToLower().Contains("priest"))
		{
			gamePriestKillDistance = zVal;
			checkHasKilledPriest = true;
		}
		if (KilledEnemyList.ContainsKey(opponentName))
		{
			KilledEnemyList[opponentName]++;
			AddCategoryKill(opponentName);
		}
		else
		{
			KilledEnemyList.Add(opponentName, 1);
			AddCategoryKill(opponentName);
		}
		if (pool.config.opponentName.Equals("Philip Shield"))
		{
			bossShieldKillCount++;
		}
	}

	public static void AddCategoryKill(string EnemyName)
	{
		if (EnemyName.ToLower().Contains("imp"))
		{
			Imp_KillCount++;
			if (EnemyName.ToLower().Contains("philip") || EnemyName.ToLower().Contains("hugh") || EnemyName.ToLower().Contains("amaury") || EnemyName.ToLower().Contains("joan") || EnemyName.ToLower().Contains("sloth"))
			{
				stageCurrentKillCount_Imp_Boss++;
			}
			else if (EnemyName.ToLower().Contains("gold"))
			{
				stageCurrentKillCount_Imp_Gold++;
			}
			else if (EnemyName.ToLower().Contains("mark"))
			{
				stageCurrentKillCount_Imp_Mark++;
			}
			else
			{
				stageCurrentKillCount_Imp_Normal++;
			}
		}
		else if (EnemyName.ToLower().Contains("grunt"))
		{
			Grunt_KillCount++;
			stageCurrentKillCount_Grunt++;
		}
		else if (EnemyName.ToLower().Contains("troll"))
		{
			Troll_KillCount++;
			stageCurrentKillCount_Troll++;
		}
		else if (EnemyName.ToLower().Contains("priest"))
		{
			Priest_KillCount++;
			stageCurrentKillCount_Priest++;
		}
		else if (EnemyName.ToLower().Contains("gargoyle"))
		{
			Gargoyle_KillCount++;
			stageCurrentKillCount_Gargoyle++;
		}
		else if (EnemyName.ToLower().Contains("abomination"))
		{
			Abomination_KillCount++;
			stageCurrentKillCount_Abomination++;
		}
		else if (EnemyName.ToLower().Contains("centaur"))
		{
			Centaur_KillCount++;
			stageCurrentKillCount_Centaur++;
		}
		else if (EnemyName.ToLower().Contains("undertaker"))
		{
			Undertaker_KillCount++;
			stageCurrentKillCount_Undertaker++;
		}
		else if (EnemyName.ToLower().Contains("wheelbarrow"))
		{
			Wheelbarrow_KillCount++;
			stageCurrentKillCount_Wheelbarrow++;
		}
		else if (EnemyName.ToLower().Contains("flea"))
		{
			Flea_KillCount++;
			stageCurrentKillCount_Flea++;
		}
	}

	public static void KilledByHolyBullet(OpponentPool pool)
	{
		if (pool.config.opponentName.Equals("Philip the Fair") || pool.config.opponentName.Equals("Hugh of Semur") || pool.config.opponentName.Equals("Simon and Amaury") || pool.config.opponentName.Equals("Philip and Joan") || pool.config.opponentName.Equals("Bernard of Clairvaux") || pool.config.opponentName.Equals("Sloth"))
		{
			bossKilledByHolyBullet = true;
		}
	}

	public static void GetRevengeKillData(OpponentPool pool)
	{
		if (pool.config.opponentName.ToLower().Contains("troll"))
		{
			hasKilledTrollWithRevenge = true;
		}
	}

	public static void AddKilledBoss()
	{
		if (R.InTutorial())
		{
			return;
		}
		checkHasKilledStageBoss = 1;
		if (!hasRegisteredBossKill)
		{
			LevelKilledBossCount++;
			TotalKilledBoss++;
			if ((bool)SteamStatsAndAchievementsManager.Instance && SteamManager.Initialized)
			{
				SteamStatsAndAchievementsManager.Instance.UpdateBossKillCount(LevelKilledBossCount);
			}
			if (CurrentStage == 0 && !hasKilledPhilip)
			{
				hasKilledPhilip = true;
				winStreak++;
			}
			if ((double)levelBossKillDistance < 6.2)
			{
				levelBossKilledInMelee = true;
			}
			if (checkLevelPlayerNotBeingHit)
			{
				hasNotBeenHitDuringLevel = true;
			}
			if (!checkHasKilledPriest)
			{
				hasNotKilledPriest = true;
			}
			hasRegisteredBossKill = true;
			demoGameCollectedRunes = CheckOwnedRuneCount_Demo();
			demoAnyRuneMoreThan7 = CheckOwnedRuneMaxCount_Demo();
			if (checkAllPriestKilledInLevel)
			{
				allPriestInLevelKilled = true;
			}
			if (checkAllPriestKilledInLevel)
			{
				allPriestInLevelKilled_Demo = true;
			}
			if (Player.Damage() == R.player.baseDamage)
			{
				hasFinishedLevelWithBaseDamageOnly = true;
			}
			if (Data.saveFile.currentGameSave.hp <= 1f || Player.MaxHP() == 1f)
			{
				hasCompletedLevelWithOneHp = true;
			}
			if (Data.saveFile.currentGameSave.itemIDs.Any((string id) => id.Contains("portals")) && Data.saveFile.currentGameSave.itemIDs.Any((string id) => id.Contains("shadow")))
			{
				hasKilledBossWithShadowAndPortal = true;
			}
			int num = Data.saveFile.currentGameSave.itemIDs.Count((string id) => id.Contains("blood"));
			int num2 = Data.saveFile.currentGameSave.itemIDs.Count((string id) => id.Contains("holy"));
			if (num >= 3 && num2 >= 3)
			{
				hasKilledBossWithThreeBloodAndHoly = true;
			}
			if (DateTime.Now.DayOfWeek.ToString() == "Sunday")
			{
				demoPhilipKilledASunday = true;
			}
		}
	}

	public static void TouchedByKillingZone()
	{
		if (checkHasNotBeenHitBySlothZone && MainManager.I.currentSegment > 31 && MainManager.I.currentBoss.name.Contains("Sloth"))
		{
			checkHasNotBeenHitBySlothZone = false;
		}
	}

	public static void AddBloodlustUses()
	{
		BloodLustStarted();
	}

	public static float GetStageClean()
	{
		float num = 0f;
		num = ((stageTotalKill <= 0) ? 0f : ((float)stageTotalKill / ((float)stageEnemyThatCrossedLineCount + (float)stageTotalKill)));
		return num * 100f;
	}

	public static void CheckBloodbatDrainedHealth(int heal)
	{
		bloodBatDrain += heal;
	}

	public static void EnemyCrossedTheLine(string enemyName, float remainingHealth, float maxHealth)
	{
		stageEnemyThatCrossedLineCount++;
		_ = remainingHealth / maxHealth;
		if (playerInEpiphanyMode)
		{
			enemyCrossedLineDuringEpiphany = true;
		}
		if (enemyName.ToLower().Contains("priest"))
		{
			checkAllPriestKilledInLevel = false;
		}
	}

	public static void LastDamageToPlayer(OpponentPool enemyPool, int takenDamage, OpponentBehavior entity)
	{
		if (!opponentsManager)
		{
			opponentsManager = UnityEngine.Object.FindFirstObjectByType<OpponentsManager>();
		}
		SetLastNameThatDamagedPlayer(enemyPool.config.opponentName);
		if (enemyPool.config.opponentName.ToLower().Contains("imp") && takenDamage <= 49)
		{
			float num = Mathf.Max(0f, (float)takenDamage - Player.Armor());
			if (Data.saveFile.currentGameSave.hp - num <= 0f)
			{
				diedFromLowHpImp = true;
			}
		}
		if ((EnemyNameThatKilledPlayer.ToLower().Contains("priest") & (Data.saveFile.currentGameSave.hp + Player.Armor() <= (float)takenDamage)) && R.ItemConfigByID((entity as OpponentBehavior_Priest).itemID).ItemNameTranslated().ToLower()
			.Contains("holy"))
		{
			diedFromHolyPriest = true;
		}
		if (KilledByEnemyList.ContainsKey(EnemyNameThatKilledPlayer) & (Data.saveFile.currentGameSave.hp + Player.Armor() <= (float)takenDamage))
		{
			KilledByEnemyList[EnemyNameThatKilledPlayer]++;
			AddCategoryKill(EnemyNameThatKilledPlayer);
		}
		else if (Data.saveFile.currentGameSave.hp + Player.Armor() <= (float)takenDamage)
		{
			KilledByEnemyList.Add(EnemyNameThatKilledPlayer, 1);
			AddCategoryKill(EnemyNameThatKilledPlayer);
		}
	}

	public static void SetLastNameThatDamagedPlayer(string _name)
	{
		EnemyNameThatKilledPlayer = _name;
	}

	public static void CheckDamoclesAccumulation(float damage)
	{
		if (damage >= 6000f)
		{
			hasStackedBigDamageOnDamocles = true;
		}
	}

	private static int GetDicValueCount1(Dictionary<string, int> Dictionary, string testWord1)
	{
		int result = 0;
		testWord1.ToLower();
		foreach (KeyValuePair<string, int> item in Dictionary)
		{
			if (item.Key.ToLower().Contains(testWord1))
			{
				return item.Value;
			}
		}
		return result;
	}

	public static List<string> GetTop3DictionaryValue(Dictionary<string, int> Dictionary)
	{
		return (from pair in Dictionary.OrderByDescending((KeyValuePair<string, int> pair) => pair.Value).Take(3)
			select pair.Key).ToList();
	}

	private static bool DictAnyContains(Dictionary<string, int> dict, string name)
	{
		foreach (string key in dict.Keys)
		{
			if (key.Contains(name))
			{
				return true;
			}
		}
		return false;
	}

	public static void GetSteamPlayerData()
	{
		if (!SteamManager.Initialized)
		{
			playerID = "DefaultPlayerID";
			return;
		}
		playerID = SteamFriends.GetPersonaName().Replace(",", ";");
		playerSteamID = SteamUser.GetSteamID().ToString();
	}

	public static void CheckPlayerHealth()
	{
		if (!hasHealedFastInTwoSeconds)
		{
			if (playerHpTwoSecondBefore <= 0f)
			{
				playerHpTwoSecondBefore = Data.saveFile.currentGameSave.hp;
			}
			if (Data.saveFile.currentGameSave.hp - playerHpTwoSecondBefore >= Player.MaxHP() * 0.5f)
			{
				hasHealedFastInTwoSeconds = true;
			}
			playerHpTwoSecondBefore = Data.saveFile.currentGameSave.hp;
		}
	}

	public static void CheckBestiaryCompletion()
	{
		isBestiaryComplete_A = IsLevelBestiaryComplete(0);
		isBestiaryComplete_B = IsLevelBestiaryComplete(1);
		isBestiaryComplete_C = IsLevelBestiaryComplete(2);
		isBestiaryComplete_D = IsLevelBestiaryComplete(4);
		isBestiaryComplete_E = IsLevelBestiaryComplete(3);
		isBestiaryComplete_O = IsLevelBestiaryComplete(5);
		if (isBestiaryComplete_A && isBestiaryComplete_B && isBestiaryComplete_C && isBestiaryComplete_D && isBestiaryComplete_E && isBestiaryComplete_O)
		{
			isAllBestiaryComplete = true;
		}
	}

	private static bool IsBestiaryEntryComplete(BestiaryParameters parameters)
	{
		float num = 0f;
		if (KilledEnemyList.ContainsKey(parameters.dataName))
		{
			num = KilledEnemyList[parameters.dataName];
		}
		float num2 = parameters.killGoal;
		return num >= num2;
	}

	private static bool IsLevelBestiaryComplete(int levelID)
	{
		if (levelID < 0 || levelID >= R.ls.levels.Count())
		{
			return false;
		}
		BestiaryParameters[] bestiaryParameters = R.ls.levels[levelID].bestiaryParameters;
		if (bestiaryParameters == null || bestiaryParameters.Length == 0)
		{
			return false;
		}
		BestiaryParameters[] array = bestiaryParameters;
		for (int i = 0; i < array.Length; i++)
		{
			if (!IsBestiaryEntryComplete(array[i]))
			{
				return false;
			}
		}
		return true;
	}

	private static void SetDiscoveredLevels(string levelID)
	{
		if (!discoveredLevels.Contains(levelID))
		{
			discoveredLevels += levelID;
			CheckDiscoveredLevels(levelID);
		}
	}

	private static void CheckDiscoveredLevels(string levelID)
	{
		if (discoveredLevels.Contains("A") && discoveredLevels.Contains("B") && discoveredLevels.Contains("C") && discoveredLevels.Contains("D") && discoveredLevels.Contains("E"))
		{
			hasEnteredAll5BasicLevels = true;
		}
		if (discoveredLevels.Contains("O"))
		{
			hasEnteredFinalLevel = true;
		}
	}

	public static string CreateTextFile(string fileName, string content)
	{
		string text = Path.Combine(Application.persistentDataPath, fileName);
		File.WriteAllText(text, content);
		return text;
	}

	public static List<StringIntPair> ToList(Dictionary<string, int> dictionary)
	{
		List<StringIntPair> list = new List<StringIntPair>();
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<string, int> item in dictionary)
		{
			list.Add(new StringIntPair(item.Key, item.Value));
		}
		return list;
	}

	public static Dictionary<string, int> ToSip(List<StringIntPair> list)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if (list == null)
		{
			return dictionary;
		}
		foreach (StringIntPair item in list)
		{
			dictionary.TryAdd(item.str, item.n);
		}
		return dictionary;
	}

	public static List<StringInBool> ToList_Bool(Dictionary<string, bool> dictionary)
	{
		List<StringInBool> list = new List<StringInBool>();
		if (dictionary == null)
		{
			return list;
		}
		foreach (KeyValuePair<string, bool> item in dictionary)
		{
			list.Add(new StringInBool(item.Key, item.Value));
		}
		return list;
	}

	private static void LoadSavedStringBoolList(Dictionary<string, bool> dict, List<StringInBool> savedList)
	{
		if (savedList == null)
		{
			return;
		}
		foreach (StringInBool saved in savedList)
		{
			if (dict.ContainsKey(saved.str))
			{
				dict[saved.str] = saved.n;
			}
		}
	}
}
