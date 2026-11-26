using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NaplesShelf : MonoBehaviour
{
	public static NaplesShelf I;

	[SerializeField]
	private string[] sentences;

	private int last = -1;

	[SerializeField]
	private GameObject unburntShelf;

	[SerializeField]
	private GameObject burningShelf;

	[SerializeField]
	private GameObject wall;

	[SerializeField]
	private MeshRenderer[] mr_scrolls;

	public List<int> placedScrolls = new List<int>();

	[SerializeField]
	private TextMeshPro tm_scrollAmount;

	private bool cannotGoBack;

	private bool preserved;

	private void Awake()
	{
		I = this;
	}

	private void Update()
	{
		if (R.HistoricalSequenceComplete())
		{
			unburntShelf.SetActive(value: true);
			burningShelf.SetActive(value: false);
			if (Data.saveFile.LevelStatsByLevelID(5).stats[2].count > 0f)
			{
				cannotGoBack = true;
				wall.SetActive(value: true);
			}
		}
		else if (!cannotGoBack)
		{
			unburntShelf.SetActive(value: false);
			wall.SetActive(value: false);
			burningShelf.SetActive(value: true);
		}
		for (int i = 0; i < mr_scrolls.Length; i++)
		{
			if (i < placedScrolls.Count)
			{
				mr_scrolls[i].gameObject.SetActive(value: true);
			}
			else
			{
				mr_scrolls[i].gameObject.SetActive(value: false);
			}
		}
		tm_scrollAmount.text = "";
		if (placedScrolls.Count > 0 && placedScrolls.Count < 5)
		{
			tm_scrollAmount.text = placedScrolls.Count + "/5";
		}
	}

	public void Click()
	{
		if (R.HistoricalSequenceComplete())
		{
			if (placedScrolls.Count < 5)
			{
				if (Data.saveFile.currentGameSave.bossScrolls.Count > 0)
				{
					placedScrolls.Add(Data.saveFile.currentGameSave.bossScrolls[0]);
					Data.saveFile.currentGameSave.bossScrolls.RemoveAt(0);
					SoundManager.PlaySound("PutDown_Paper");
				}
			}
			else if (!preserved)
			{
				MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey("Knowledge preserved!"));
				Data.saveFile.LevelStatsByLevelID(5).TryGainStat(1f, LevelStatType.knowledgePreserved);
				SoundManager.PlaySound("Discovery");
				preserved = true;
			}
		}
		else if (CatacombsManager.I.currentInteractionManager.deployed)
		{
			int num;
			for (num = Random.Range(0, sentences.Length); num == last; num = Random.Range(0, sentences.Length))
			{
			}
			MessageUI.I.DisplayCatacombsMessage(R.TranslationFromKey(sentences[num]));
			last = num;
			SoundManager.PlaySoundAtPosition("BoccaceSpeak", base.transform.position);
		}
	}
}
