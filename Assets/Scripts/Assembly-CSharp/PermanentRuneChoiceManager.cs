using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PermanentRuneChoiceManager : MonoBehaviour
{
	public static PermanentRuneChoiceManager I;

	private float basePos;

	private List<string> itemIDs;

	[SerializeField]
	private DiegeticItemDisplay[] pickerDisplays;

	[SerializeField]
	private Transform[] descriptionParents;

	[SerializeField]
	private TextMeshPro[] tm_descriptions;

	[SerializeField]
	private TextMeshPro[] tm_names;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private AudioSource audio_runeLoop;

	private bool canChoose;

	private bool picked;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		itemIDs = new List<string>();
		for (int i = 0; i < pickerDisplays.Length; i++)
		{
			pickerDisplays[i].gameObject.SetActive(value: false);
		}
		basePos = pickerDisplays[0].transform.localPosition.y;
		parent.SetActive(value: false);
	}

	public void TryAddConfig(string itemID)
	{
		if (!itemIDs.Contains(itemID) && itemIDs.Count < 6)
		{
			itemIDs.Add(itemID);
		}
	}

	public void DisplayRuneChoice()
	{
		for (int i = 0; i < pickerDisplays.Length; i++)
		{
			pickerDisplays[i].gameObject.SetActive(value: false);
		}
		parent.SetActive(value: true);
		picked = false;
		UnhoverAll();
		SoundManager.PlaySound("RuneArrival");
		audio_runeLoop.DOFade(1f * Data.saveFile.sfxVolume * Data.saveFile.masterVolume, 3f);
		StartCoroutine(RuneChoiceCoroutine());
	}

	private IEnumerator RuneChoiceCoroutine()
	{
		yield return new WaitForSeconds(1f);
		float waited = 0.9f;
		for (int i = 0; i < itemIDs.Count; i++)
		{
			pickerDisplays[i].gameObject.SetActive(value: true);
			pickerDisplays[i].Display(R.ItemConfigByID(itemIDs[i]));
			pickerDisplays[i].transform.localPosition = new Vector3(pickerDisplays[i].transform.localPosition.x, pickerDisplays[i].transform.localPosition.y, 60f);
			pickerDisplays[i].transform.DOLocalMoveZ(0f, 0.9f);
			pickerDisplays[i].transform.localScale = Vector3.one * 0.3f;
			pickerDisplays[i].transform.DOScale(Vector3.one * 0.8f, 0.4f);
			waited -= 0.1f;
			yield return new WaitForSeconds(0.1f);
		}
		yield return new WaitForSeconds(waited);
		canChoose = true;
	}

	public void HoverPicker(int id)
	{
		if (MainManager.I.gameState == GameState.choosePermanentRune && !MainManager.I.leavingScene && pickerDisplays[id].gameObject.activeInHierarchy && canChoose && !picked)
		{
			UnhoverAll(id);
			pickerDisplays[id].transform.DOLocalMoveY(basePos + 0.2f, 0.2f);
			pickerDisplays[id].spinning = false;
			descriptionParents[id].gameObject.SetActive(value: true);
			tm_descriptions[id].text = R.ItemDescription(itemIDs[id]);
			tm_names[id].text = R.ItemConfigByID(itemIDs[id]).ItemNameTranslated();
		}
	}

	public void UnhoverAll(int exception = -1)
	{
		for (int i = 0; i < pickerDisplays.Length; i++)
		{
			if (i != exception)
			{
				if (pickerDisplays[i].transform.localPosition.y != 0f)
				{
					pickerDisplays[i].transform.DOLocalMoveY(basePos, 0.2f);
				}
				pickerDisplays[i].spinning = true;
				descriptionParents[i].gameObject.SetActive(value: false);
			}
		}
	}

	public void ClickPicker(int id)
	{
		if (MainManager.I.gameState != GameState.choosePermanentRune || MainManager.I.leavingScene || !pickerDisplays[id].gameObject.activeInHierarchy || picked || !canChoose)
		{
			return;
		}
		picked = true;
		canChoose = false;
		Player.GetItem(itemIDs[id] + "-permanent");
		audio_runeLoop.DOFade(0f, 1.5f);
		for (int i = 0; i < pickerDisplays.Length; i++)
		{
			descriptionParents[i].gameObject.SetActive(value: false);
			if (i == id)
			{
				pickerDisplays[i].transform.DOScale(Vector3.zero, 0.6f).SetEase(Ease.InBack);
				continue;
			}
			if (pickerDisplays[i].transform.localPosition.y != 0f)
			{
				pickerDisplays[i].transform.DOScale(Vector3.zero, 0.22f);
			}
			pickerDisplays[i].spinning = false;
		}
		bool flag = false;
		switch (Data.saveFile.currentGameSave.currentStage)
		{
		case 0:
			if (Data.saveFile.currentGameSave.currentLevel == 1)
			{
				flag = true;
			}
			break;
		case 1:
			if (Data.saveFile.currentGameSave.currentLevel == 4)
			{
				flag = true;
			}
			break;
		case 2:
			if (Data.saveFile.currentGameSave.currentLevel == 2)
			{
				flag = true;
			}
			break;
		case 3:
			if (Data.saveFile.currentGameSave.currentLevel == 0)
			{
				flag = true;
			}
			break;
		case 4:
			if (Data.saveFile.currentGameSave.currentLevel == 3)
			{
				flag = true;
			}
			break;
		}
		if (flag)
		{
			MainManager.I.StartForgiveness();
		}
		else
		{
			MainManager.I.GoToCatacombs();
		}
	}
}
