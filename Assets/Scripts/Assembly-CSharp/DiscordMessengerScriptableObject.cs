using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[CreateAssetMenu(fileName = "DiscordMessengerSettings", menuName = "Analytics/DiscordMessengerSettings")]
public class DiscordMessengerScriptableObject : ScriptableObject
{
	[Serializable]
	private class Wrapper
	{
		public string content;

		public int flags;

		public Wrapper(Dictionary<string, object> data)
		{
			if (data.TryGetValue("content", out var value))
			{
				content = value.ToString();
			}
			if (data.TryGetValue("flags", out var value2))
			{
				flags = (int)value2;
			}
		}
	}

	[Header("Data Settings")]
	public string webhookURL = "https://discord.com/api/webhooks/1368915813947670538/PMJFELE5bDnEKMCoW9fqM88WsHzCRYx4t3uzjaxC0Fvoq52fOu-yUKPXeg6WYUddP8Gm";

	public string segmentWebhookURL = "https://discord.com/api/webhooks/1368915813947670538/PMJFELE5bDnEKMCoW9fqM88WsHzCRYx4t3uzjaxC0Fvoq52fOu-yUKPXeg6WYUddP8Gm";

	private string content = "No Content";

	private string country = "Planet Earth";

	[Header("Project Settings")]
	public bool SendGameVersion;

	public bool SendDate;

	[Header("Player Data")]
	public bool SendRetention;

	public bool SendTotalPlayTime;

	public bool SendAvgSessionPlayTime;

	public bool SendAudioSettings;

	[Header("Player STEAM Data")]
	public bool SendPlayerID;

	[Header("Session Data")]
	public bool SendSessionID;

	public bool SendGameCount;

	public bool SendPlayedLevel;

	public bool SendDefeat;

	public bool SendGateData;

	public bool SendGateRuneData;

	public bool SendMostPopularGateRune;

	public bool SendMostPopularGem;

	public bool SendTotalSessionPlayedTime;

	public bool SendBossKilledCount;

	public bool SendPlayerAccuracy;

	public bool SendTotalMeleeKills;

	[Header("Enhanced Data")]
	[Tooltip("This will send the player Analytics.txt in the Discord's segment channel.")]
	public bool AttachTextFile;

	private bool isSilentMessage = true;

	private bool isCustomMessage;

	public IEnumerator SendWebhook(string link, string content, Action<bool> action)
	{
		WWWForm wWWForm = new WWWForm();
		wWWForm.AddField("content", content);
		if (isCustomMessage)
		{
			if (isSilentMessage)
			{
				wWWForm.AddField("flags", 4096);
			}
		}
		else
		{
			wWWForm.AddField("flags", 4096);
		}
		using UnityWebRequest www = UnityWebRequest.Post(link, wWWForm);
		yield return www.SendWebRequest();
		if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
		{
			Debug.Log(www.error);
			action(obj: false);
		}
		else
		{
			action(obj: true);
		}
	}

	public void SendData(MonoBehaviour coroutineInstance)
	{
		isCustomMessage = false;
		coroutineInstance.StartCoroutine(SendDataCoroutine(coroutineInstance));
	}

	private IEnumerator SendDataCoroutine(MonoBehaviour coroutineInstance)
	{
		if (SendSessionID)
		{
			content = "### " + Analytics.sessionId + " Report - ";
		}
		else
		{
			content = "### Game Stats Report - ";
		}
		if (SendGameVersion)
		{
			content += $"Version: {R.gs.version}.{R.gs.majorPatch}.{R.gs.minorPatch}";
		}
		content += "\n";
		if (SendDate)
		{
			content += $"*{DateTime.UtcNow} (UTC)*\n";
		}
		if (SendRetention)
		{
			content += $"Session Count *(Retention)*: {Data.saveFile.sessionsCount}\n";
		}
		if (SendTotalPlayTime)
		{
			content = content + "Total Played Time: " + Data.saveFile.TotalPlayTime.ToString("F2") + " s.\n";
		}
		if (SendAvgSessionPlayTime)
		{
			content = content + "Average Session playTime: " + (Data.saveFile.TotalPlayTime / (float)Data.saveFile.sessionsCount).ToString("F2") + " s.\n";
		}
		if (SendAudioSettings)
		{
			if (Data.saveFile.musicMuted)
			{
				content += "Music is Muted!";
			}
			else
			{
				content += $"Music Volume: {Data.saveFile.musicVolume}\n";
			}
			if (Data.saveFile.sfxMuted)
			{
				content += "SFX is Muted!";
			}
			else
			{
				content += $"SFX Volume: {Data.saveFile.sfxVolume}\n";
			}
		}
		content += "\n**STEAM Data**\n";
		if (SendPlayerID)
		{
			content = content + "Played ID: " + Analytics.playerID + "\n";
		}
		content += "\n**Session Data**\n";
		if (SendSessionID)
		{
			content = content + "Session ID: " + Analytics.sessionId + "\n";
		}
		if (SendTotalSessionPlayedTime)
		{
			content += $"Played Time: {Analytics.TotalPlayTime}\n";
		}
		if (SendGameCount)
		{
			content += $"Games Played: {Analytics.gameNumber}\n";
		}
		if (SendPlayedLevel)
		{
			content += "Levels Played:\n";
			int count = Analytics.sessionPlayedGames.Count;
			for (int i = 0; i < count; i++)
			{
				content += $"- Game {i}: {Analytics.sessionPlayedGames[i]} \n";
			}
			if (count == 0)
			{
				content += "- Main Menu \n";
			}
		}
		if (SendDefeat)
		{
			content += $"Total Defeat: {Data.saveFile.defeat}\n";
		}
		if (SendMostPopularGateRune)
		{
			(string, int) mostPopularGateRune = Analytics.GetMostPopularGateRune();
			content = content + "Most Popular Shop rune: " + mostPopularGateRune.Item1 + "\n";
		}
		if (SendMostPopularGem)
		{
			(string, int) mostPopularGem = Analytics.GetMostPopularGem();
			content = content + "Most Popular Shop rune: " + mostPopularGem.Item1 + "\n";
		}
		if (SendGateData)
		{
			content += "**Gate Data:**\n";
			content += "*Item Count:*\n";
			foreach (KeyValuePair<string, int> gate in Analytics.Gates)
			{
				content += $"{gate.Key}/{gate.Value}\n";
			}
			content += "\n*Item Popularity:*\n";
			foreach (KeyValuePair<string, int> item in Analytics.GatesPopularity)
			{
				content += $"{item.Key}/{item.Value}\n";
			}
		}
		if (SendGateRuneData)
		{
			content += "**Gate Rune Data:**\n";
			content += "*Rune Count:*\n";
			foreach (KeyValuePair<string, int> rune in Analytics.Runes)
			{
				content += $"{rune.Key}/{rune.Value}\n";
			}
			content += "\n*Rune Popularity:*\n";
			foreach (KeyValuePair<string, int> item2 in Analytics.RunesPopularity)
			{
				content += $"{item2.Key}/{item2.Value}\n";
			}
		}
		if (SendBossKilledCount || SendPlayerAccuracy || SendTotalMeleeKills)
		{
			content += "\n*Session Combat Data*\n";
			if (SendBossKilledCount)
			{
				content += $"Number of Bosses Killed: {Analytics.TotalKilledBoss}\n";
			}
			if (SendTotalMeleeKills)
			{
				content += $"Number of Melee Kills: {Analytics.totalMeleeKills}\n";
			}
		}
		coroutineInstance.StartCoroutine(SendWebhook(webhookURL, content, (bool success) =>
		{
			if (success)
			{
				Debug.Log("Data sent to discord successfully.");
			}
		}));
		yield break;
	}

	public void SendEnhancedDiscordMessage(MonoBehaviour coroutineInstance)
	{
		string text = "";
		List<string> filePaths = new List<string>();
		List<string> fileUploadNames = new List<string>();
		isCustomMessage = false;
		coroutineInstance.StartCoroutine(SendEnhancedMessageCoroutine(segmentWebhookURL, text, filePaths, fileUploadNames));
	}

	public string MakeTextFile()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("PlayerData," + Analytics.playerID + "," + Analytics.sessionId + "," + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		return stringBuilder.ToString();
	}

	private IEnumerator SendEnhancedMessageCoroutine(string webhookUrl, string content, List<string> filePaths, List<string> fileUploadNames)
	{
		if (string.IsNullOrEmpty(webhookUrl) || (string.IsNullOrEmpty(content) && filePaths.Count == 0))
		{
			Debug.LogError("Invalid webhook or empty message/files.");
			yield break;
		}
		if (filePaths.Count > 10)
		{
			Debug.LogError("Discord only supports 10 files max.");
			yield break;
		}
		string text = "AaB03x";
		string s = JsonUtility.ToJson(new Wrapper(new Dictionary<string, object>
		{
			{ "content", content },
			{ "flags", 4096 }
		}));
		byte[] data;
		if (filePaths.Count > 0)
		{
			List<byte> list = new List<byte>();
			string s2 = "--" + text + "\r\n";
			string s3 = "\r\n--" + text + "\r\n";
			int num = 0;
			foreach (string filePath in filePaths)
			{
				if (File.Exists(filePath))
				{
					int index = filePaths.IndexOf(filePath);
					string fileName = Path.GetFileName(filePath);
					string text2 = fileUploadNames[index];
					string text3 = Path.GetExtension(fileName).ToLower().TrimStart('.');
					string mimeType = GetMimeType(text3);
					if (mimeType == null)
					{
						Debug.LogWarning("Unsupported file format: " + text3);
						continue;
					}
					byte[] collection = File.ReadAllBytes(filePath);
					string s4 = string.Format("Content-Disposition: form-data; name=\"file{0}\"; filename=\"{1}\"\r\n", num++, text2 + "." + text3) + "Content-Type: " + mimeType + "\r\n\r\n";
					list.AddRange(Encoding.UTF8.GetBytes(s2));
					list.AddRange(Encoding.UTF8.GetBytes(s4));
					list.AddRange(collection);
					list.AddRange(Encoding.UTF8.GetBytes(s3));
				}
			}
			string s5 = "Content-Disposition: form-data; name=\"payload_json\"\r\n\r\n";
			list.AddRange(Encoding.UTF8.GetBytes(s5));
			list.AddRange(Encoding.UTF8.GetBytes(s));
			list.AddRange(Encoding.UTF8.GetBytes("\r\n--" + text + "--"));
			data = list.ToArray();
		}
		else
		{
			data = Encoding.UTF8.GetBytes(s);
		}
		UnityWebRequest request = new UnityWebRequest(webhookUrl, "POST");
		request.uploadHandler = new UploadHandlerRaw(data);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", (filePaths.Count > 0) ? ("multipart/form-data; boundary=" + text) : "application/json");
		yield return request.SendWebRequest();
		if (request.result != UnityWebRequest.Result.Success)
		{
			Debug.LogError("Enhanced Discord POST failed: " + request.error);
		}
		else
		{
			Debug.Log("Enhanced Message sent to Discord");
		}
	}

	private string GetMimeType(string ext)
	{
		return ext switch
		{
			"png" => "image/png", 
			"jpg" => "image/jpeg", 
			"gif" => "image/gif", 
			"txt" => "text/plain", 
			"csv" => "text/csv", 
			"data" => "application/octet-stream", 
			_ => null, 
		};
	}

	public void SendDiscordMessage(MonoBehaviour coroutineInstance, string URL, string Content, bool isSilent)
	{
		isSilentMessage = isSilent;
		isCustomMessage = true;
		coroutineInstance.StartCoroutine(SendMessageDataCoroutine(coroutineInstance, URL, Content));
	}

	private IEnumerator SendMessageDataCoroutine(MonoBehaviour coroutineInstance, string URL, string Content)
	{
		coroutineInstance.StartCoroutine(SendWebhook(URL, Content, (bool success) =>
		{
			if (success)
			{
				Debug.Log("Message sent to discord successfully.");
			}
		}));
		yield break;
	}
}
