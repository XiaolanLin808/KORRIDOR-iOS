using System.Collections.Generic;
using Steamworks;
using UnityEngine;

public class SteamStatsAndAchievementsManager : MonoBehaviour
{
	private enum Achievement
	{
		ACH_ALL_BOSS_WIPED = 0,
		ACH_BOSS_MELEE = 1,
		ACH_UNLOCK_ALL_ITEMS = 2,
		ACH_UNLOCK_ALL_TRIVIA = 3,
		ACH_10K_GOLDS = 4,
		ACH_5_ITEM_ONE_SHOP = 5,
		ACH_PRIEST_SNIPE = 6,
		ACH_ONE_BULLET_X_KILLS = 7,
		ACH_NO_HIT = 8,
		ACH_NO_KILL_PRIEST = 9,
		ACH_EPIPHANY_CLEAR = 10,
		ACH_DIE_FROM_IMP = 11,
		ACH_HEAL_FAST = 12,
		ACH_FREEZE = 13,
		ACH_ALL_HOLY_RUN = 14,
		ACH_TRIVIA_A = 15,
		ACH_TRIVIA_B = 16,
		ACH_TRIVIA_C = 17,
		ACH_TRIVIA_D = 18,
		ACH_TRIVIA_E = 19,
		ACH_TRIVIA_O = 20,
		ACH_LOT_OF_HP = 21,
		ACH_LAST_BOSS_NO_ZONE = 22,
		ACH_LAST_BOSS_CHAIN = 23,
		ACH_HOLY_BULLET_BOSS = 24,
		ACH_EPI_LOW_HEALTH = 25,
		ACH_REVENGE_TROLL = 26,
		ACH_ABSORB_DAMAGE = 27,
		ACH_IMP_MARK = 28,
		ACH_ONE_HIT_DAMAGE = 29,
		ACH_EPI_DEATH = 30,
		ACH_GATLING = 31,
		ACH_HOLY_TIME = 32,
		ACH_KILL_ALL_PRIEST = 33,
		ACH_KILLCOUNT_IMPS = 34,
		ACH_KILLCOUNT_GRUNTS = 35,
		ACH_KILLCOUNT_TROLLS = 36,
		ACH_KILLCOUNT_PRIESTS = 37,
		ACH_TUTORIAL = 38,
		ACH_KILLED_BY_HOLY_PRIEST = 39,
		ACH_NO_BASE_DAMAGE = 40,
		ACH_BESTIARY = 41,
		ACH_ONE_HP = 42,
		ACH_ALL_GEM_20 = 43,
		ACH_ALL_RUNES = 44,
		ACH_GET_OUT = 45,
		ACH_BUYALL_ROME = 46,
		ACH_BUYALL_LYON = 47,
		ACH_BUYALL_NAPLES = 48,
		ACH_BUYALL_LISBON = 49,
		ACH_BUYALL_CARCASSONNE = 50,
		ACH_BUYALL_CONSTANTINOPLE = 51,
		ACH_GATE_PARIS = 52,
		ACH_GATE_LISBON = 53,
		ACH_GATE_CONSTANTINOPLE = 54,
		ACH_PASSAGE_AVIGNON = 55,
		ACH_PASSAGE_MALTA = 56,
		ACH_ALL_BANPAGES = 57,
		ACH_PAINT_ANAGNI = 58,
		ACH_PAINT_CLUNY = 59,
		ACH_PAINT_ALBENGENSIANS = 60,
		ACH_PAINT_BLACKDEATH = 61,
		ACH_PAINT_INAB = 62,
		ACH_PAINT_UNK = 63,
		ACH_FIND_PRESERVEDSCROLL = 64,
		ACH_RECRUIT_ALL_MERCENARYTYPE = 65,
		ACH_10PLUS_REROLLS = 66,
		ACH_BUY_ALL_ITEM = 67,
		ACH_REROLL_RUNEGATE = 68,
		ACH_FIND_CATACOMB_GEM = 69,
		ACH_FIND_CATACOMB_MARK = 70,
		ACH_FIND_CATACOMB_REROLL = 71,
		ACH_FIND_CATACOMB_ALL_ITEMTYPE = 72,
		ACH_SHADOW_KILLCOUNT_X = 73,
		ACH_HEALTH_DRAINED_X = 74,
		ACH_DAMOCLES_ACCUMULATE_X = 75,
		ACH_NO_MEAT_BODYPART_FINALBOSS_KILL = 76,
		ACH_BLOODLUST_DURATION = 77,
		ACH_PLAY_SUNDAY = 78,
		ACH_REROLL_X_SINGLERUN = 79,
		ACH_BOSSKILL_PORTAL_AND_SHADOW = 80,
		ACH_BOSSKILL_X_BLOOD_AND_HOLY_RUNES = 81,
		ACH_DISCOVER_ALL_CATACOMB_ROOM = 82,
		ACH_DISCOVER_ALL_CATACOMB_SHOP = 83,
		ACH_ENTER_FINAL_LEVEL = 84,
		ACH_ENTER_ALL_BASIC_LEVELS = 85,
		ACH_REACH_X_ENDLESS_LEVEL = 86,
		ACH_BUY_UNIQUE_GEM = 87,
		ACH_BOSS_PHILIP = 88,
		ACH_BOSS_HUGH = 89,
		ACH_BOSS_SIMON_AMAURY = 90,
		ACH_BOSS_PHILIP_JOAN = 91,
		ACH_BOSS_BERNARD = 92,
		ACH_BOSS_SLOTH = 93,
		ACH_BED = 94,
		ACH_BESTIARY_ANAGNI = 95,
		ACH_BESTIARY_CLUNY = 96,
		ACH_BESTIARY_TOULOUSE = 97,
		ACH_BESTIARY_MARSEILLE = 98,
		ACH_BESTIARY_INAB = 99,
		ACH_BESTIARY_SORBONNE = 100,
		ACH_BOOK_COMPLETE = 101,
		ACH_FIRE_AURA_NOISE = 102,
		ACH_GATE_LYON = 103
	}

	private enum DemoAchievement
	{
		ACH_DEMO_ITEMS = 0,
		ACH_DEMO_COMPLETE = 1,
		ACH_DEMO_ALL_ITEMS_RUN = 2,
		ACH_DEMO_FAVOURITE_ITEM = 3,
		ACH_DEMO_PRIEST_ALL_KILL = 4,
		ACH_DEMO_SUNDAY = 5
	}

	private class Achievement_t
	{
		public Achievement m_eAchievementID;

		public string m_strName;

		public string m_strDescription;

		public bool m_bAchieved;

		public Achievement_t(Achievement achievementID, string name, string description)
		{
			m_eAchievementID = achievementID;
			m_strName = name;
			m_strDescription = description;
			m_bAchieved = false;
		}
	}

	private class DemoAchievement_t
	{
		public DemoAchievement m_eAchievementID;

		public string m_strName;

		public string m_strDescription;

		public bool m_bAchieved;

		public DemoAchievement_t(DemoAchievement achievementID, string name, string description)
		{
			m_eAchievementID = achievementID;
			m_strName = name;
			m_strDescription = description;
			m_bAchieved = false;
		}
	}

	private Achievement_t[] m_Achievements = new Achievement_t[104]
	{
		new Achievement_t(Achievement.ACH_ALL_BOSS_WIPED, "Pope Avenged", "Kill every boss"),
		new Achievement_t(Achievement.ACH_BOSS_MELEE, "Iron Fist", "Kill a boss in melee"),
		new Achievement_t(Achievement.ACH_UNLOCK_ALL_ITEMS, "Bibliomaniac", "Unlock all Runes"),
		new Achievement_t(Achievement.ACH_UNLOCK_ALL_TRIVIA, "Saint of Completion", "Unlock all Trivia"),
		new Achievement_t(Achievement.ACH_10K_GOLDS, "Greed", "Reach 10k gold in inventory"),
		new Achievement_t(Achievement.ACH_5_ITEM_ONE_SHOP, "Mine", "Buy at least 5 items in the same shop"),
		new Achievement_t(Achievement.ACH_PRIEST_SNIPE, "Leon", "Kill a Priest from 40 meters"),
		new Achievement_t(Achievement.ACH_ONE_BULLET_X_KILLS, "Silver Bullet", "Hit 20 enemies with one bullet"),
		new Achievement_t(Achievement.ACH_NO_HIT, "No Hit Challenge", "Finish a level without being hit"),
		new Achievement_t(Achievement.ACH_NO_KILL_PRIEST, "Man of Faith", "Finish a level without killing a priest"),
		new Achievement_t(Achievement.ACH_EPIPHANY_CLEAR, "Epiphany", "100% clear an epiphany segment"),
		new Achievement_t(Achievement.ACH_DIE_FROM_IMP, "Weakling", "Die from an Imp with less than 50hp"),
		new Achievement_t(Achievement.ACH_HEAL_FAST, "Healer", "Heal from 10% hp to 100% hp in less than 2 seconds"),
		new Achievement_t(Achievement.ACH_FREEZE, "No Move Challenge", "Do not move for 2 minutes"),
		new Achievement_t(Achievement.ACH_ALL_HOLY_RUN, "Holy Moly", "Obtain a Holy upgrade of each type in a single run"),
		new Achievement_t(Achievement.ACH_TRIVIA_A, "The Outrage of Anagni", "Trivia Anagni"),
		new Achievement_t(Achievement.ACH_TRIVIA_B, "The Construction of the Maior Ecclesia", "Trivia Cluny"),
		new Achievement_t(Achievement.ACH_TRIVIA_C, "The Albigensians Crusade", "Trivia Toulouse"),
		new Achievement_t(Achievement.ACH_TRIVIA_D, "Battle of Inab", "Trivia Inab"),
		new Achievement_t(Achievement.ACH_TRIVIA_E, "The Plague of Francia", "Trivia Marseille"),
		new Achievement_t(Achievement.ACH_TRIVIA_O, "The light is inwards, and still", "Trivia Sorbonne"),
		new Achievement_t(Achievement.ACH_LOT_OF_HP, "Sacred Meat", "Reach 6000 HP"),
		new Achievement_t(Achievement.ACH_LAST_BOSS_NO_ZONE, "Holy Step", "Kill Sloth without being hit by a KillingZone"),
		new Achievement_t(Achievement.ACH_LAST_BOSS_CHAIN, "Madness Loop", "Kill a Boss 3 times in a row"),
		new Achievement_t(Achievement.ACH_HOLY_BULLET_BOSS, "Holy Shot", "Kill a boss with Holy Bullet"),
		new Achievement_t(Achievement.ACH_EPI_LOW_HEALTH, "Epiphany Saved You", "Start Epiphany with less than 10% Health"),
		new Achievement_t(Achievement.ACH_REVENGE_TROLL, "Troll Revenger", "Kill a Troll with Revenge"),
		new Achievement_t(Achievement.ACH_ABSORB_DAMAGE, "Armor", "Absorb at least 800 damage with armor in a single instance"),
		new Achievement_t(Achievement.ACH_IMP_MARK, "Imp Mark 66", "Get 66 Marks in level 1"),
		new Achievement_t(Achievement.ACH_ONE_HIT_DAMAGE, "One Hit 1000 Damage", "Deal at least 1000 damage with one bullet hit"),
		new Achievement_t(Achievement.ACH_EPI_DEATH, "Epiphany Of The Death", "Die during an epiphany"),
		new Achievement_t(Achievement.ACH_GATLING, "Gatling Gun", "Shoot 666 bullets per seconds"),
		new Achievement_t(Achievement.ACH_HOLY_TIME, "Holy Master", "Holy cd inferor or equal 4s"),
		new Achievement_t(Achievement.ACH_KILL_ALL_PRIEST, "Clergycide", "Kill all priests in a level"),
		new Achievement_t(Achievement.ACH_KILLCOUNT_IMPS, "Purification: Imps", "Kill 6666 imps"),
		new Achievement_t(Achievement.ACH_KILLCOUNT_GRUNTS, "Purification: Grunts", "Kill 666 grunts"),
		new Achievement_t(Achievement.ACH_KILLCOUNT_TROLLS, "Purification: Trolls", "Kill 66 trolls"),
		new Achievement_t(Achievement.ACH_KILLCOUNT_PRIESTS, "Purification: Priest", "Kill 666 Priest"),
		new Achievement_t(Achievement.ACH_TUTORIAL, "Ready to Purify", "Complete Tutorial"),
		new Achievement_t(Achievement.ACH_KILLED_BY_HOLY_PRIEST, "Absolution", "Being killed by a Holy Priest"),
		new Achievement_t(Achievement.ACH_NO_BASE_DAMAGE, "Secret Damage Build", "Complete a level with 1 base damage"),
		new Achievement_t(Achievement.ACH_BESTIARY, "Encyclobeastia", "Complete Bestiary"),
		new Achievement_t(Achievement.ACH_ONE_HP, "The One", "Complete a level with only 1 HP (MaxHP = 1)"),
		new Achievement_t(Achievement.ACH_ALL_GEM_20, "Maximum Effort", "Maximum Effort - Get at least 20 of each gems in a game"),
		new Achievement_t(Achievement.ACH_ALL_RUNES, "Rune Collector", "Rune collector - Get 4 different permanent runes and 6 different runes in a level"),
		new Achievement_t(Achievement.ACH_GET_OUT, "Time to go Outside", "Complete every achievement"),
		new Achievement_t(Achievement.ACH_BUYALL_ROME, "The Romain Whale", "Buy every item from Rome"),
		new Achievement_t(Achievement.ACH_BUYALL_LYON, "The Celt Whale", "Buy every item from Lyon"),
		new Achievement_t(Achievement.ACH_BUYALL_NAPLES, "The Napolitain Whale", "Buy every item from Naples"),
		new Achievement_t(Achievement.ACH_BUYALL_LISBON, "The Portugal Whale", "Buy every item from Lisbon"),
		new Achievement_t(Achievement.ACH_BUYALL_CARCASSONNE, "The Fortified Whale", "Buy every item from Carcassonne"),
		new Achievement_t(Achievement.ACH_BUYALL_CONSTANTINOPLE, "The Constantin Whale", "Buy every item from Constantinople"),
		new Achievement_t(Achievement.ACH_GATE_PARIS, "Road to Paris", "Open the gate to Paris"),
		new Achievement_t(Achievement.ACH_GATE_LISBON, "Road to Lisbon", "Open the gate to Lisbon"),
		new Achievement_t(Achievement.ACH_GATE_CONSTANTINOPLE, "Road to Constantinople", "Open the gate to Constantinople"),
		new Achievement_t(Achievement.ACH_PASSAGE_AVIGNON, "Road to Avignon", "Open the passage to Avignon"),
		new Achievement_t(Achievement.ACH_PASSAGE_MALTA, "Road to Malta", "Open the passage to Malta"),
		new Achievement_t(Achievement.ACH_ALL_BANPAGES, "Serial Banner", "Unlock all ban pages"),
		new Achievement_t(Achievement.ACH_PAINT_ANAGNI, "The Painter - Anagni", "Finish the Outrage of Anagni painting"),
		new Achievement_t(Achievement.ACH_PAINT_CLUNY, "The Painter - Cluny", "Finish the Construction of Cluny III painting"),
		new Achievement_t(Achievement.ACH_PAINT_ALBENGENSIANS, "The Painter - Albengensian", "Finish the Albengensians Crusade painting"),
		new Achievement_t(Achievement.ACH_PAINT_BLACKDEATH, "The Painter - Black Death", "Finish the Black Death painting"),
		new Achievement_t(Achievement.ACH_PAINT_INAB, "The Painter - Inab", "Finish the Battle of Inab painting"),
		new Achievement_t(Achievement.ACH_PAINT_UNK, "The Painter - ???", "Finish the ??? painting"),
		new Achievement_t(Achievement.ACH_FIND_PRESERVEDSCROLL, "The Preserved Scroll", "Find the Preserved Scroll"),
		new Achievement_t(Achievement.ACH_RECRUIT_ALL_MERCENARYTYPE, "Hire Master", "Recruit every type of mercenary"),
		new Achievement_t(Achievement.ACH_10PLUS_REROLLS, "Insurance Policy", "Hold 10 rerolls or more at a time"),
		new Achievement_t(Achievement.ACH_BUY_ALL_ITEM, "I am THE WHALE", "Buy every item"),
		new Achievement_t(Achievement.ACH_REROLL_RUNEGATE, "Another Gate", "Reroll a rune gate"),
		new Achievement_t(Achievement.ACH_FIND_CATACOMB_GEM, "Catacombs Looter - Gem", "Find a gem in the Catacombs"),
		new Achievement_t(Achievement.ACH_FIND_CATACOMB_MARK, "Catacombs Looter - Mark", "Find a mark in the Catacombs"),
		new Achievement_t(Achievement.ACH_FIND_CATACOMB_REROLL, "Catacombs Looter - Reroll", "Find a reroll in the Catacombs"),
		new Achievement_t(Achievement.ACH_FIND_CATACOMB_ALL_ITEMTYPE, "I am The Catacombs Looter", "Find all types of hidden items in the Catacombs"),
		new Achievement_t(Achievement.ACH_SHADOW_KILLCOUNT_X, "Efficient Shadow", "Shadow Kill Count - 666 single run"),
		new Achievement_t(Achievement.ACH_HEALTH_DRAINED_X, "The Drainer", "Health Drained - 66666 during a signle run"),
		new Achievement_t(Achievement.ACH_DAMOCLES_ACCUMULATE_X, "Damocles", "Accumulate 6000 damage on a Damocles sword"),
		new Achievement_t(Achievement.ACH_NO_MEAT_BODYPART_FINALBOSS_KILL, "Veggie Run", "Kill the final boss without having ever bought meat or body parts"),
		new Achievement_t(Achievement.ACH_BLOODLUST_DURATION, "Van Helsing", "Have bloodlust last long (20 sec)"),
		new Achievement_t(Achievement.ACH_PLAY_SUNDAY, "Lord's Day", "Play the game a Sunday"),
		new Achievement_t(Achievement.ACH_REROLL_X_SINGLERUN, "Roulette", "Reroll 20 times in a single run "),
		new Achievement_t(Achievement.ACH_BOSSKILL_PORTAL_AND_SHADOW, "Bullet Hell", "Kill a Boss while holding both Shadow and Portals"),
		new Achievement_t(Achievement.ACH_BOSSKILL_X_BLOOD_AND_HOLY_RUNES, "Perfect Balance", "Kill a Boss while holding 3 Blood runes and 3 Holy runes"),
		new Achievement_t(Achievement.ACH_DISCOVER_ALL_CATACOMB_ROOM, "Catacomb Explorer", "Discover every Catacomb room"),
		new Achievement_t(Achievement.ACH_DISCOVER_ALL_CATACOMB_SHOP, "Vini, Vidi... Emi", "Discover every Catacomb shop"),
		new Achievement_t(Achievement.ACH_ENTER_FINAL_LEVEL, "The begenning of the End", "Enter the final level"),
		new Achievement_t(Achievement.ACH_ENTER_ALL_BASIC_LEVELS, "Vini, Vidi, Vici", "Enter all 5 basic levels"),
		new Achievement_t(Achievement.ACH_REACH_X_ENDLESS_LEVEL, "Damned to Wander", "Reach +2 endless level"),
		new Achievement_t(Achievement.ACH_BUY_UNIQUE_GEM, "The Gem", "Buy a Unique Gem"),
		new Achievement_t(Achievement.ACH_BOSS_PHILIP, "Defeat Philip the Fair", "Defeat Philip the Fair"),
		new Achievement_t(Achievement.ACH_BOSS_HUGH, "Hugh the Great", "Defeat Hugh the Great"),
		new Achievement_t(Achievement.ACH_BOSS_SIMON_AMAURY, "Defeat Simon and Amaury", "Defeat Simon and Amaury"),
		new Achievement_t(Achievement.ACH_BOSS_PHILIP_JOAN, "Defeat Philip and Joan", "Defeat Philip and Joan"),
		new Achievement_t(Achievement.ACH_BOSS_BERNARD, "Defeat Bernard of Clairvaux", "Defeat Bernard of Clairvaux"),
		new Achievement_t(Achievement.ACH_BOSS_SLOTH, "Defeat (?) Sloth", "Defeat (?) Sloth"),
		new Achievement_t(Achievement.ACH_BED, "Dream  Walk", "Unlock the Bed"),
		new Achievement_t(Achievement.ACH_BESTIARY_ANAGNI, "Anagni Purged", "Complete the Anagni Bestiary"),
		new Achievement_t(Achievement.ACH_BESTIARY_CLUNY, "Cluny Purged", "Complete the Cluny Bestiary"),
		new Achievement_t(Achievement.ACH_BESTIARY_TOULOUSE, "Toulouse Purged", "Complete the Toulouse Bestiary"),
		new Achievement_t(Achievement.ACH_BESTIARY_MARSEILLE, "Marseille Purged", "Complete the Marseille Bestiary"),
		new Achievement_t(Achievement.ACH_BESTIARY_INAB, "Inab Purged", "Complete the Inab Bestiary"),
		new Achievement_t(Achievement.ACH_BESTIARY_SORBONNE, "Sorbonne Purged", "Complete the Sorbonne Bestiary"),
		new Achievement_t(Achievement.ACH_BOOK_COMPLETE, "Codex Complete", "Complete the Book"),
		new Achievement_t(Achievement.ACH_FIRE_AURA_NOISE, "Flamethrower", "Equip Fire, Aura & Noise runes at the same time"),
		new Achievement_t(Achievement.ACH_GATE_LYON, "Road to Lyon", "Open the gate to Lyon")
	};

	private DemoAchievement_t[] m_DemoAchievements = new DemoAchievement_t[6]
	{
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_ITEMS, "all demo item unlocked", ""),
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_COMPLETE, "demo boss killed", ""),
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_ALL_ITEMS_RUN, "win with at least one of all runes", ""),
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_FAVOURITE_ITEM, "win with 8 units of a rune", ""),
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_PRIEST_ALL_KILL, "win a game with all of the priest killed", ""),
		new DemoAchievement_t(DemoAchievement.ACH_DEMO_SUNDAY, "kill demo boss a sunday", "")
	};

	private CGameID m_GameID;

	private bool allAchievementHasBeenUnlocked;

	private float baseTimer = 1f;

	private float currentTime = 1f;

	private float twoSecTime = 2f;

	private float fiveSecTime = 5f;

	private bool bloodlustUpdated;

	private Vector2 scrollPos;

	private bool m_bRequestedStats;

	private bool m_bStatsValid;

	private bool m_bStoreStats;

	private float m_fMaxBloodlustDuration;

	private int m_nGoldInOneGame;

	private int m_nImpMark;

	private int m_nMaxWinStreak;

	private int m_nBossKillCount;

	private int m_nKillCategoryImp;

	private int m_nKillCategoryGrunt;

	private int m_nKillCategoryTroll;

	private int m_nKillCategoryPriest;

	private int m_nPlayerMaxHP;

	private bool hasUnlockedTrivia_Anagni;

	private bool hasUnlockedTrivia_Cluny;

	private bool hasUnlockedTrivia_Toulouse;

	private bool hasUnlockedTrivia_Inab;

	private bool hasUnlockedTrivia_Marseille;

	private bool hasUnlockedTrivia_Sorbonne;

	private bool hasUnlockedTrivia_All;

	private bool hasCompletedPaint_Anagni;

	private bool hasCompletedPaint_Cluny;

	private bool hasCompletedPaint_Toulouse;

	private bool hasCompletedPaint_Inab;

	private bool hasCompletedPaint_Marseille;

	private bool hasCompletedPaint_Sorbonne;

	protected Callback<UserStatsReceived_t> m_UserStatsReceived;

	protected Callback<UserStatsStored_t> m_UserStatsStored;

	protected Callback<UserAchievementStored_t> m_UserAchievementStored;

	public static SteamStatsAndAchievementsManager Instance { get; private set; }

	private void Awake()
	{
		if ((Instance != null) & (Instance != this))
		{
			Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
		Init();
	}

	private void OnGUI()
	{
		Render();
	}

	private void Init()
	{
		m_GameID = new CGameID(SteamUtils.GetAppID());
		m_UserStatsReceived = Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
		m_UserStatsStored = Callback<UserStatsStored_t>.Create(OnUserStatsStored);
		m_UserAchievementStored = Callback<UserAchievementStored_t>.Create(OnAchievementStored);
		SteamUserStats.RequestUserStats(SteamUser.GetSteamID());
		m_bRequestedStats = false;
		m_bStatsValid = false;
	}

	private void Update()
	{
		if (R.gs.gameMode == GameMode.video || !SteamManager.Initialized)
		{
			return;
		}
		if (R.gs.gameMode != GameMode.demo)
		{
			currentTime -= Time.deltaTime;
			if (currentTime < 0f)
			{
				currentTime += baseTimer;
				if (!m_bRequestedStats)
				{
					if (!SteamManager.Initialized)
					{
						m_bRequestedStats = true;
						return;
					}
					m_bRequestedStats = true;
				}
				if (!m_bStatsValid)
				{
					return;
				}
				if (!allAchievementHasBeenUnlocked)
				{
					int num = 0;
					Achievement_t[] achievements = m_Achievements;
					foreach (Achievement_t achievement_t in achievements)
					{
						if (achievement_t.m_bAchieved)
						{
							num++;
							continue;
						}
						switch (achievement_t.m_eAchievementID)
						{
						case Achievement.ACH_ONE_BULLET_X_KILLS:
							if (Analytics.bulletHasHitTwentyEnemies)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BLOODLUST_DURATION:
							if (m_fMaxBloodlustDuration >= 20f)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PRIEST_SNIPE:
							if (Analytics.gamePriestKillDistance >= 40f)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_5_ITEM_ONE_SHOP:
							if (Analytics.boughtItemCountInTheSameShop >= 5)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_MELEE:
							if (Analytics.levelBossKilledInMelee)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_PHILIP:
							if (Analytics.bossPhilipKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_HUGH:
							if (Analytics.bossHughKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_SIMON_AMAURY:
							if (Analytics.bossAmauryKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_PHILIP_JOAN:
							if (Analytics.bossJoanKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_BERNARD:
							if (Analytics.bossBernardKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSS_SLOTH:
							if (Analytics.bossSlothKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ALL_BOSS_WIPED:
							if (Analytics.bossPhilipKilled && Analytics.bossHughKilled && Analytics.bossAmauryKilled && Analytics.bossJoanKilled && Analytics.bossBernardKilled && Analytics.bossSlothKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_10K_GOLDS:
							if (m_nGoldInOneGame >= 10000)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_NO_HIT:
							if (Analytics.hasNotBeenHitDuringLevel)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_NO_KILL_PRIEST:
							if (Analytics.hasNotKilledPriest)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_EPIPHANY_CLEAR:
							if (Analytics.levelKilledEverythingInEpiphany)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_DIE_FROM_IMP:
							if (Analytics.diedFromLowHpImp)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FREEZE:
							if (Analytics.notMovedForTwoMin)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_HEAL_FAST:
							if (Analytics.hasHealedFastInTwoSeconds)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ALL_HOLY_RUN:
							if (Analytics.obtainedHolyTypeDuringOneGame.Count == 6)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_A:
							if (hasUnlockedTrivia_Anagni)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_B:
							if (hasUnlockedTrivia_Cluny)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_C:
							if (hasUnlockedTrivia_Toulouse)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_D:
							if (hasUnlockedTrivia_Inab)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_E:
							if (hasUnlockedTrivia_Marseille)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TRIVIA_O:
							if (hasUnlockedTrivia_Sorbonne)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_UNLOCK_ALL_TRIVIA:
							if (hasUnlockedTrivia_All)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_UNLOCK_ALL_ITEMS:
							if (Data.saveFile.unlockedItems.Count == R.ls.runeItemPool.items.Length)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_HOLY_BULLET_BOSS:
							if (Analytics.bossKilledByHolyBullet)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_EPI_LOW_HEALTH:
							if (Analytics.hasStartedEpiphanyWithLowHealth)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_REVENGE_TROLL:
							if (Analytics.hasKilledTrollWithRevenge)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ABSORB_DAMAGE:
							if (Analytics.absorbedDamageByArmor >= 800)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_IMP_MARK:
							if (m_nImpMark >= 66 && Analytics.CurrentStage == 0)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ONE_HIT_DAMAGE:
							if (Analytics.oneHitBigPlayerDamage >= 1000)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_EPI_DEATH:
							if (Analytics.diedDuringEpiphany)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GATLING:
							if (Analytics.shotBulletPerSeconds >= 666)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_HOLY_TIME:
							if (Player.HolyCooldown() <= 4f && Player.epiphanyT == 0f && MainManager.I.currentBoss == null)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILL_ALL_PRIEST:
							if (Analytics.allPriestInLevelKilled)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_LAST_BOSS_NO_ZONE:
							if (Analytics.hasNotBeenHitBySlothZone)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_LAST_BOSS_CHAIN:
							if (Analytics.levelBossKillCount >= 3)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILLCOUNT_IMPS:
							if (m_nKillCategoryImp >= 6666)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILLCOUNT_GRUNTS:
							if (m_nKillCategoryGrunt >= 666)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILLCOUNT_TROLLS:
							if (m_nKillCategoryTroll >= 66)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILLCOUNT_PRIESTS:
							if (m_nKillCategoryPriest >= 666)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_TUTORIAL:
							if (Data.saveFile.playedTutorial)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_KILLED_BY_HOLY_PRIEST:
							if (Analytics.diedFromHolyPriest)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_NO_BASE_DAMAGE:
							if (Analytics.hasFinishedLevelWithBaseDamageOnly)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY:
							if (Analytics.hasCompletedBestiary)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ONE_HP:
							if (Analytics.hasCompletedLevelWithOneHp)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ALL_GEM_20:
							if (Analytics.CheckOwnedGemCountAre20() == 5)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ALL_RUNES:
							if (Analytics.CheckOwnedRuneCount())
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GET_OUT:
							if (num >= 101)
							{
								UnlockAchievement(achievement_t);
								allAchievementHasBeenUnlocked = true;
							}
							break;
						case Achievement.ACH_LOT_OF_HP:
							if (m_nPlayerMaxHP >= 6000)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_ROME:
							if (Analytics.hasBoughtAllFromRome)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_LISBON:
							if (Analytics.hasBoughtAllFromLisbon)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_NAPLES:
							if (Analytics.hasBoughtAllFromNaples)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_LYON:
							if (Analytics.hasBoughtAllFromLyon)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_CARCASSONNE:
							if (Analytics.hasBoughtAllFromCarcassonne)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUYALL_CONSTANTINOPLE:
							if (Analytics.hasBoughtAllFromConstantinople)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GATE_PARIS:
							if (Analytics.hasOpenedDoorTo_Paris)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GATE_LISBON:
							if (Analytics.hasOpenedDoorTo_Lisbon)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GATE_LYON:
							if (Analytics.hasOpenedDoorTo_Lisbon)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_GATE_CONSTANTINOPLE:
							if (Analytics.hasOpenedDoorTo_Constantinople)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PASSAGE_AVIGNON:
							if (Analytics.hasOpenedDoorTo_Avignon)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PASSAGE_MALTA:
							if (Analytics.hasOpenedDoorTo_Malta)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ALL_BANPAGES:
							if (Analytics.hasUnlockedallBanPages)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_ANAGNI:
							if (hasCompletedPaint_Anagni)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_CLUNY:
							if (hasCompletedPaint_Cluny)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_ALBENGENSIANS:
							if (hasCompletedPaint_Toulouse)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_INAB:
							if (hasCompletedPaint_Inab)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_BLACKDEATH:
							if (hasCompletedPaint_Marseille)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PAINT_UNK:
							if (hasCompletedPaint_Sorbonne)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIND_PRESERVEDSCROLL:
							if (Data.saveFile.currentGameSave.bossScrolls.Count >= 5)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_RECRUIT_ALL_MERCENARYTYPE:
							if (Analytics.hasUnlockedAllMercenariesType)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_10PLUS_REROLLS:
							if (Data.saveFile.currentGameSave.rerolls >= 10)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUY_ALL_ITEM:
							if (Analytics.hasBoughtAllItemsFromShops)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_REROLL_RUNEGATE:
							if (Analytics.hasRerolledRuneGate)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIND_CATACOMB_GEM:
							if (Analytics.hasFoundTreasure_Gem)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIND_CATACOMB_MARK:
							if (Analytics.hasFoundTreasure_Mark)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIND_CATACOMB_REROLL:
							if (Analytics.hasFoundTreasure_Reroll)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIND_CATACOMB_ALL_ITEMTYPE:
							if (Analytics.hasFoundTreasure_AllType)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_HEALTH_DRAINED_X:
							if (Analytics.bloodBatDrain >= 66666)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_DAMOCLES_ACCUMULATE_X:
							if (Analytics.hasStackedBigDamageOnDamocles)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_NO_MEAT_BODYPART_FINALBOSS_KILL:
							if (Analytics.hasKilledFinalBossWithoutMeat)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_PLAY_SUNDAY:
							if (Analytics.hasLaunchedGameSunday)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_REROLL_X_SINGLERUN:
							if (Analytics.shopRerollCount >= 20)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOSSKILL_PORTAL_AND_SHADOW:
							if (Analytics.hasKilledBossWithShadowAndPortal)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_DISCOVER_ALL_CATACOMB_SHOP:
							if (Analytics.hasDiscoveredAllShops)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_DISCOVER_ALL_CATACOMB_ROOM:
							if (Analytics.hasDiscoveredAllRooms)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ENTER_FINAL_LEVEL:
							if (Analytics.hasEnteredFinalLevel)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_ENTER_ALL_BASIC_LEVELS:
							if (Analytics.hasEnteredAll5BasicLevels)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_REACH_X_ENDLESS_LEVEL:
							if (MainManager.I.endlessLevel >= 2)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BUY_UNIQUE_GEM:
							if (Analytics.hasBoughtUniqueGem)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BED:
							if (Data.saveFile.obtainedUniqueObjects.Contains(CatacombsUniqueObjectName.bed))
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_ANAGNI:
							if (Analytics.isBestiaryComplete_A)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_CLUNY:
							if (Analytics.isBestiaryComplete_B)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_TOULOUSE:
							if (Analytics.isBestiaryComplete_C)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_INAB:
							if (Analytics.isBestiaryComplete_D)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_MARSEILLE:
							if (Analytics.isBestiaryComplete_E)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BESTIARY_SORBONNE:
							if (Analytics.isBestiaryComplete_O)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_BOOK_COMPLETE:
							if (hasUnlockedTrivia_All)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						case Achievement.ACH_FIRE_AURA_NOISE:
							if (Analytics.hasFlamethrowerBuild)
							{
								UnlockAchievement(achievement_t);
							}
							break;
						}
					}
				}
				OnConstantStatChange();
			}
			twoSecTime -= Time.deltaTime;
			if (twoSecTime < 0f)
			{
				twoSecTime += 2f;
				if ((bool)MainManager.I && MainManager.I.gameState == GameState.play && !Analytics.hasHealedFastInTwoSeconds)
				{
					Analytics.CheckPlayerHealth();
				}
				CheckUnlockedTrivia();
				CheckDrawnPaint();
			}
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			DemoAchievement_t[] demoAchievements = m_DemoAchievements;
			foreach (DemoAchievement_t demoAchievement_t in demoAchievements)
			{
				switch (demoAchievement_t.m_eAchievementID)
				{
				case DemoAchievement.ACH_DEMO_ITEMS:
					if (Data.saveFile.unlockedItems.Count >= 2)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				case DemoAchievement.ACH_DEMO_COMPLETE:
					if (Analytics.hasKilledPhilip)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				case DemoAchievement.ACH_DEMO_ALL_ITEMS_RUN:
					if (Analytics.demoGameCollectedRunes == 6)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				case DemoAchievement.ACH_DEMO_FAVOURITE_ITEM:
					if (Analytics.demoAnyRuneMoreThan7)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				case DemoAchievement.ACH_DEMO_PRIEST_ALL_KILL:
					if (Analytics.allPriestInLevelKilled_Demo)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				case DemoAchievement.ACH_DEMO_SUNDAY:
					if (Analytics.demoPhilipKilledASunday)
					{
						UnlockDemoAchievement(demoAchievement_t);
					}
					break;
				}
			}
		}
		if (m_bStoreStats)
		{
			StoreStats();
		}
	}

	public void StoreStats()
	{
		if (R.gs.gameMode != GameMode.video)
		{
			if (R.gs.gameMode != GameMode.demo)
			{
				SteamUserStats.SetStat("MaxBloodlustDuration", m_fMaxBloodlustDuration);
				SteamUserStats.SetStat("GoldInOneGame", m_nGoldInOneGame);
				SteamUserStats.SetStat("ImpMark", m_nImpMark);
				SteamUserStats.SetStat("MaxWinStreak", m_nMaxWinStreak);
				SteamUserStats.SetStat("BestBossKillCount", m_nBossKillCount);
				SteamUserStats.SetStat("KilledImps", m_nKillCategoryImp);
				SteamUserStats.SetStat("KilledGrunts", m_nKillCategoryGrunt);
				SteamUserStats.SetStat("KilledTrolls", m_nKillCategoryTroll);
				SteamUserStats.SetStat("KilledPriests", m_nKillCategoryPriest);
				SteamUserStats.SetStat("Player_HP", m_nPlayerMaxHP);
			}
			else
			{
				SteamUserStats.SetStat("MaxWinStreak", m_nMaxWinStreak);
				SteamUserStats.SetStat("BestBossKillCount", m_nBossKillCount);
			}
			bool flag = SteamUserStats.StoreStats();
			m_bStoreStats = !flag;
		}
	}

	private void OnUserStatsReceived(UserStatsReceived_t pCallback)
	{
		if (!SteamManager.Initialized || (ulong)m_GameID != pCallback.m_nGameID || EResult.k_EResultOK != pCallback.m_eResult)
		{
			return;
		}
		m_bStatsValid = true;
		if (R.gs.gameMode != GameMode.demo)
		{
			Achievement_t[] achievements = m_Achievements;
			foreach (Achievement_t achievement_t in achievements)
			{
				if (SteamUserStats.GetAchievement(achievement_t.m_eAchievementID.ToString(), out achievement_t.m_bAchieved))
				{
					achievement_t.m_strName = SteamUserStats.GetAchievementDisplayAttribute(achievement_t.m_eAchievementID.ToString(), "name");
					achievement_t.m_strDescription = SteamUserStats.GetAchievementDisplayAttribute(achievement_t.m_eAchievementID.ToString(), "desc");
				}
			}
			SteamUserStats.GetStat("MaxBloodlustDuration", out m_fMaxBloodlustDuration);
			SteamUserStats.GetStat("GoldInOneGame", out m_nGoldInOneGame);
			SteamUserStats.GetStat("ImpMark", out m_nImpMark);
			SteamUserStats.GetStat("MaxWinStreak", out m_nMaxWinStreak);
			SteamUserStats.GetStat("BestBossKillCount", out m_nBossKillCount);
			SteamUserStats.GetStat("KilledImps", out m_nKillCategoryImp);
			SteamUserStats.GetStat("KilledGrunts", out m_nKillCategoryGrunt);
			SteamUserStats.GetStat("KilledTrolls", out m_nKillCategoryTroll);
			SteamUserStats.GetStat("KilledPriests", out m_nKillCategoryPriest);
			SteamUserStats.GetStat("Player_HP", out m_nPlayerMaxHP);
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			DemoAchievement_t[] demoAchievements = m_DemoAchievements;
			foreach (DemoAchievement_t demoAchievement_t in demoAchievements)
			{
				if (SteamUserStats.GetAchievement(demoAchievement_t.m_eAchievementID.ToString(), out demoAchievement_t.m_bAchieved))
				{
					demoAchievement_t.m_strName = SteamUserStats.GetAchievementDisplayAttribute(demoAchievement_t.m_eAchievementID.ToString(), "name");
					demoAchievement_t.m_strDescription = SteamUserStats.GetAchievementDisplayAttribute(demoAchievement_t.m_eAchievementID.ToString(), "desc");
				}
			}
		}
		else
		{
			SteamUserStats.GetStat("MaxWinStreak", out m_nMaxWinStreak);
			SteamUserStats.GetStat("BestBossKillCount", out m_nBossKillCount);
		}
	}

	private void OnUserStatsStored(UserStatsStored_t pCallback)
	{
		if ((ulong)m_GameID == pCallback.m_nGameID)
		{
			if (EResult.k_EResultOK == pCallback.m_eResult)
			{
				Debug.Log("StoreStats - Success");
			}
			else if (EResult.k_EResultInvalidParam == pCallback.m_eResult)
			{
				OnUserStatsReceived(new UserStatsReceived_t
				{
					m_eResult = EResult.k_EResultOK,
					m_nGameID = (ulong)m_GameID
				});
			}
		}
	}

	public void OnStatChange()
	{
		m_bStoreStats = true;
	}

	public void OnConstantStatChange()
	{
		if (Object.FindFirstObjectByType<MainManager>() == null)
		{
			Object.FindFirstObjectByType<MainManager>();
			return;
		}
		if ((m_fMaxBloodlustDuration <= Analytics.currentBloodlustDuration) & (Analytics.currentBloodlustDuration != 0f))
		{
			float currentBloodlustDuration = Analytics.currentBloodlustDuration;
			if (m_fMaxBloodlustDuration < currentBloodlustDuration)
			{
				bloodlustUpdated = false;
			}
			m_fMaxBloodlustDuration = currentBloodlustDuration;
			if ((m_fMaxBloodlustDuration == currentBloodlustDuration) & !bloodlustUpdated)
			{
				StoreStats();
				bloodlustUpdated = true;
			}
		}
		if ((float)m_nGoldInOneGame <= Data.saveFile.currentGameSave.gold && Data.saveFile.currentGameSave.gold != 0f)
		{
			m_nGoldInOneGame = (int)Data.saveFile.currentGameSave.gold;
		}
		if (m_nImpMark < Data.saveFile.currentGameSave.marks && Analytics.CurrentStage == 0)
		{
			m_nImpMark = Data.saveFile.currentGameSave.marks;
		}
		if (m_nMaxWinStreak < Analytics.winStreak)
		{
			m_nMaxWinStreak = Analytics.winStreak;
			if (R.gs.gameMode == GameMode.demo)
			{
				StoreStats();
			}
		}
		if (m_nKillCategoryImp < Analytics.Imp_KillCount)
		{
			m_nKillCategoryImp = Analytics.Imp_KillCount;
		}
		if (m_nKillCategoryGrunt < Analytics.Grunt_KillCount)
		{
			m_nKillCategoryGrunt = Analytics.Grunt_KillCount;
		}
		if (m_nKillCategoryTroll < Analytics.Troll_KillCount)
		{
			m_nKillCategoryTroll = Analytics.Troll_KillCount;
		}
		if (m_nKillCategoryPriest < Analytics.Priest_KillCount)
		{
			m_nKillCategoryPriest = Analytics.Priest_KillCount;
		}
		if ((float)m_nPlayerMaxHP < Player.MaxHP())
		{
			m_nPlayerMaxHP = (int)Player.MaxHP();
		}
	}

	public void OnStatReset()
	{
		m_fMaxBloodlustDuration = 0f;
		m_nGoldInOneGame = 0;
		m_nMaxWinStreak = 0;
		m_nBossKillCount = 0;
		m_nKillCategoryImp = 0;
		m_nKillCategoryGrunt = 0;
		m_nKillCategoryTroll = 0;
		m_nKillCategoryPriest = 0;
		m_nPlayerMaxHP = 0;
	}

	public void UpdateBossKillCount(int killCount)
	{
		m_nBossKillCount = killCount;
	}

	private void OnAchievementStored(UserAchievementStored_t pCallback)
	{
		if ((ulong)m_GameID == pCallback.m_nGameID)
		{
			_ = pCallback.m_nMaxProgress;
		}
	}

	private void UnlockAchievement(Achievement_t achievement)
	{
		if (!achievement.m_bAchieved)
		{
			achievement.m_bAchieved = true;
			SteamUserStats.SetAchievement(achievement.m_eAchievementID.ToString());
			m_bStoreStats = true;
		}
	}

	private void UnlockDemoAchievement(DemoAchievement_t achievement)
	{
		if (!achievement.m_bAchieved)
		{
			achievement.m_bAchieved = true;
			SteamUserStats.SetAchievement(achievement.m_eAchievementID.ToString());
			m_bStoreStats = true;
		}
	}

	private bool HasAllAchievementBeenUnlocked()
	{
		Achievement_t[] achievements = m_Achievements;
		for (int i = 0; i < achievements.Length; i++)
		{
			if (!achievements[i].m_bAchieved)
			{
				return false;
			}
		}
		return true;
	}

	public void Render()
	{
		if (!R.gs.steamDebugGUI)
		{
			return;
		}
		if (!SteamManager.Initialized)
		{
			GUILayout.Label("Steamworks not Initialized");
			return;
		}
		GUILayout.Label("FPS: " + (1f / Time.deltaTime).ToString("F1"));
		GUILayout.Label("AllPriestKilled???: " + Analytics.allPriestInLevelKilled);
		if (GUILayout.Button("RESET STATS AND ACHIEVEMENTS"))
		{
			SteamUserStats.ResetAllStats(bAchievementsToo: true);
		}
		GUILayout.Space(10f);
		if (GUILayout.Button("Force Discord Win"))
		{
			Analytics.SendMessageToDiscord(this, "", "** :crown: __taros80__ just beat the #1 Boss Time by scoring 2.181s!  :crown: They truly are SLAYING**", isSilent: true);
		}
		GUILayout.Space(10f);
		GUILayout.BeginArea(new Rect(Screen.width - 300, 0f, 300f, 900f));
		scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.Width(300f), GUILayout.Height(Screen.height - 20));
		Achievement_t[] achievements = m_Achievements;
		foreach (Achievement_t achievement_t in achievements)
		{
			GUILayout.Label(achievement_t.m_eAchievementID.ToString());
			GUILayout.Label(achievement_t.m_strName + " - " + achievement_t.m_strDescription);
			GUILayout.Label("Achieved: " + achievement_t.m_bAchieved);
			GUILayout.Space(20f);
		}
		GUILayout.EndScrollView();
		GUILayout.EndArea();
	}

	private void CheckUnlockedTrivia()
	{
		if (Analytics.inGame)
		{
			return;
		}
		List<string> unlockedTrivia = Data.saveFile.unlockedTrivia;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		for (int i = 0; i < unlockedTrivia.Count; i++)
		{
			string text = unlockedTrivia[i];
			if (!string.IsNullOrEmpty(text))
			{
				switch (text[0])
				{
				case 'A':
					num++;
					break;
				case 'B':
					num2++;
					break;
				case 'C':
					num3++;
					break;
				case 'D':
					num4++;
					break;
				case 'E':
					num5++;
					break;
				case 'O':
					num6++;
					break;
				}
			}
		}
		if (num >= 14)
		{
			hasUnlockedTrivia_Anagni = true;
		}
		if (num2 >= 12)
		{
			hasUnlockedTrivia_Cluny = true;
		}
		if (num3 >= 12)
		{
			hasUnlockedTrivia_Toulouse = true;
		}
		if (num4 >= 12)
		{
			hasUnlockedTrivia_Inab = true;
		}
		if (num5 >= 12)
		{
			hasUnlockedTrivia_Marseille = true;
		}
		if (num6 >= 12)
		{
			hasUnlockedTrivia_Sorbonne = true;
		}
		if (hasUnlockedTrivia_Anagni && hasUnlockedTrivia_Cluny && hasUnlockedTrivia_Toulouse && hasUnlockedTrivia_Marseille && hasUnlockedTrivia_Inab && hasUnlockedTrivia_Sorbonne)
		{
			hasUnlockedTrivia_All = true;
		}
	}

	private void CheckDrawnPaint()
	{
		LevelStatsData levelStatsData = Data.saveFile.LevelStatsByLevelID(0);
		LevelStatsData levelStatsData2 = Data.saveFile.LevelStatsByLevelID(1);
		LevelStatsData levelStatsData3 = Data.saveFile.LevelStatsByLevelID(2);
		LevelStatsData levelStatsData4 = Data.saveFile.LevelStatsByLevelID(3);
		LevelStatsData levelStatsData5 = Data.saveFile.LevelStatsByLevelID(4);
		LevelStatsData levelStatsData6 = Data.saveFile.LevelStatsByLevelID(5);
		if (levelStatsData.titleRevealed)
		{
			hasCompletedPaint_Anagni = true;
		}
		if (levelStatsData2.titleRevealed)
		{
			hasCompletedPaint_Cluny = true;
		}
		if (levelStatsData3.titleRevealed)
		{
			hasCompletedPaint_Toulouse = true;
		}
		if (levelStatsData4.titleRevealed)
		{
			hasCompletedPaint_Inab = true;
		}
		if (levelStatsData5.titleRevealed)
		{
			hasCompletedPaint_Marseille = true;
		}
		if (levelStatsData6.titleRevealed)
		{
			hasCompletedPaint_Sorbonne = true;
		}
	}
}
