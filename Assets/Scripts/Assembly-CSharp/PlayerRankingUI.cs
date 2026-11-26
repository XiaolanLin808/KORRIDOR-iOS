using System.Globalization;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerRankingUI : MonoBehaviour
{
	public CSteamID playerSteamID;

	[SerializeField]
	private TextMeshProUGUI tm_rank;

	[SerializeField]
	private TextMeshProUGUI tm_playerName;

	[SerializeField]
	private TextMeshProUGUI tm_score;

	public Image image_icon;

	public Sprite[] sprites_icons;

	public Image image_background;

	public RectTransform rt;

	private TMP_FontAsset font_latin;

	private void Awake()
	{
		font_latin = tm_playerName.font;
	}

	public void Display(LeaderboardScoresDownloaded_t leaderboardEntries, int i, int icon)
	{
		if (icon >= 0)
		{
			image_icon.gameObject.SetActive(value: true);
			image_icon.sprite = sprites_icons[icon];
			image_icon.color = Color.white;
		}
		else
		{
			image_icon.gameObject.SetActive(value: false);
			image_icon.sprite = null;
			image_icon.color = new Color(0f, 0f, 0f, 0f);
		}
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, null, 0);
		tm_rank.text = "#" + pLeaderboardEntry.m_nGlobalRank;
		tm_playerName.text = SteamFriends.GetFriendPersonaName(pLeaderboardEntry.m_steamIDUser);
		tm_playerName.font = GetFontForLanguage(tm_playerName.text);
		tm_score.text = pLeaderboardEntry.m_nScore.ToString();
		playerSteamID = pLeaderboardEntry.m_steamIDUser;
	}

	public void DisplayMs(LeaderboardScoresDownloaded_t leaderboardEntries, int i)
	{
		image_icon.gameObject.SetActive(value: false);
		image_icon.sprite = null;
		image_icon.color = new Color(0f, 0f, 0f, 0f);
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, null, 0);
		tm_rank.text = "#" + pLeaderboardEntry.m_nGlobalRank;
		tm_playerName.text = SteamFriends.GetFriendPersonaName(pLeaderboardEntry.m_steamIDUser);
		tm_score.text = ((float)pLeaderboardEntry.m_nScore / 1000f).ToString("F3", CultureInfo.InvariantCulture) + "s.";
		playerSteamID = pLeaderboardEntry.m_steamIDUser;
	}

	public void DisplayMeter(LeaderboardScoresDownloaded_t leaderboardEntries, int i)
	{
		image_icon.gameObject.SetActive(value: false);
		image_icon.sprite = null;
		image_icon.color = new Color(0f, 0f, 0f, 0f);
		SteamUserStats.GetDownloadedLeaderboardEntry(leaderboardEntries.m_hSteamLeaderboardEntries, i, out var pLeaderboardEntry, null, 0);
		tm_rank.text = "#" + pLeaderboardEntry.m_nGlobalRank;
		tm_playerName.text = SteamFriends.GetFriendPersonaName(pLeaderboardEntry.m_steamIDUser);
		tm_score.text = ((float)pLeaderboardEntry.m_nScore / 100f).ToString("F0", CultureInfo.InvariantCulture) + " m.";
		playerSteamID = pLeaderboardEntry.m_steamIDUser;
	}

	private TMP_FontAsset GetFontForLanguage(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return font_latin;
		}
		string text = input;
		foreach (char c in text)
		{
			if (c >= '一' && c <= '鿿')
			{
				return R.graphic.font_chinese;
			}
		}
		text = input;
		foreach (char c2 in text)
		{
			if ((c2 >= '\u3040' && c2 <= 'ゟ') || (c2 >= '゠' && c2 <= 'ヿ'))
			{
				return R.graphic.font_japanese;
			}
		}
		text = input;
		foreach (char c3 in text)
		{
			if (c3 >= 'Ѐ' && c3 <= 'ӿ')
			{
				return R.graphic.font_russian;
			}
		}
		text = input;
		foreach (char c4 in text)
		{
			if (c4 == 'ı' || c4 == 'İ' || c4 == 'ğ' || c4 == 'Ğ' || c4 == 'ş' || c4 == 'Ş')
			{
				return R.graphic.font_turkish;
			}
		}
		text = input;
		foreach (char c5 in text)
		{
			if ((c5 >= '가' && c5 <= '힣') || (c5 >= 'ᄀ' && c5 <= 'ᇿ') || (c5 >= '\u3130' && c5 <= '\u318f'))
			{
				return R.graphic.font_korean;
			}
		}
		return font_latin;
	}
}
