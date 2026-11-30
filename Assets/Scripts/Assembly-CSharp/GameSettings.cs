using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Settings/Game", order = 0)]
public class GameSettings : ScriptableObject
{
	[Header("Version")]
	public int version;

	public int majorPatch;

	public int minorPatch;

	public GameMode gameMode;

	[Header("Build Settings")]
	public string startingScene;

	public bool useSteam;

	public bool sendPlayerData;

	public bool playTutorial;

	public bool doLoadingScreen;

	public bool enableMusic;

	public bool enableUI;

	[Header("Debug UI")]
	public bool steamDebugGUI;

	public bool canOpenConsole;

	[Header("Editor Debug")]
	public bool debugCommands;

	public bool resetOnPlay;

	public bool godMode;

	[Space]
	public int itemsUnlockedCount;

	public int banPagesUnlockedCount;

	public int permanentRerollsCount;

	[Space]
	public bool openCatacombs;

	public bool skipLevelsFromCatacombs;

	public bool unlockBook;

	public bool unlockBed;

	public bool instantKillBoss;

	[Header("Custom Start")]
	public bool customStart;

	public int customStart_stage;

	public int customStart_level;

	public int customStart_segment;

	public int currentCustomStartConfigID;

	public CustomStartConfig[] customStartConfigs;

	[Header("Items")]
	public GameObject priestGem;

	public BonusTypeConfig[] bonusTypeConfigs;

	[Header("Corridor")]
	public float baseScrollSpeed;

	public float corridorScrollSpeedMultiplier;

	public float boundsWidth;

	public float fadeInfoZ;

	public float fadeInfoSpeed;

	public float hpMeleeZ;

	[Header("Player Control")]
	public KeyCode[] leftKeys;

	public KeyCode[] rightKeys;

	public KeyCode[] holyKeys;

	public KeyCode[] rightClickKeys;

	public KeyCode[] toggleAutoHolyKeys;

	public KeyCode[] enterKeys;

	public KeyCode[] pauseKeys;

	public KeyCode[] rerollKeys;

	[Header("UI")]
	public float loadingScreenTime;

	public BestiaryParameters[] specialBestiaryParameters;

	public Vector2 specialBestiaryDescriptionPosition;

	[Header("Localization")]
	public TextAsset localizationSheet;

	[Header("On time commands")]
	public bool generateMusicCurves;

	public CustomStartConfig CurrentCustomStartConfig()
	{
		return customStartConfigs[currentCustomStartConfigID];
	}
}
