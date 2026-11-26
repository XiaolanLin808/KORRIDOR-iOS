using UnityEngine;

[CreateAssetMenu(fileName = "SteamLeaderboardSettings", menuName = "Steam/SteamLeaderboardSettings")]
public class SteamLeaderboardScriptableObject : ScriptableObject
{
	public string LeaderboardName = "Distance Traveled";

	public string LeaderboardName2 = "Max Win Streak";

	public string LeaderboardName3 = "Best Score";

	public bool UpdateLeaderboardFromEditor;
}
