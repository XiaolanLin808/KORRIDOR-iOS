using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResourcesUI : MonoBehaviour
{
	public static ResourcesUI I;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private RectTransform feedbackParent;

	[SerializeField]
	private TextMeshProUGUI tm;

	[SerializeField]
	private List<TextMeshProUGUI> goldFeedbackTMs;

	[SerializeField]
	private List<Animator> goldFeedbacks;

	[SerializeField]
	private List<float> goldFeedbackDurations;

	[SerializeField]
	private float goldFeedbackDuration;

	[SerializeField]
	private GameObject arrow;

	[SerializeField]
	private GameObject goldenImpParent;

	[SerializeField]
	private TextMeshProUGUI tm_goldenImps;

	[SerializeField]
	private GameObject xboxRerollButtonInstruction;

	public bool tutorialGoldDisplayed;

	private bool blinkingGold;

	private void Awake()
	{
		I = this;
		arrow.SetActive(value: false);
		goldFeedbackDurations.Clear();
		goldFeedbackDurations.Add(0f);
	}

	private void Update()
	{
		if (!R.gs.enableUI)
		{
			parent.SetActive(value: false);
			return;
		}
		xboxRerollButtonInstruction.SetActive(Data.saveFile.currentGameSave.rerolls > 0 && Data.saveFile.controlMode == ControlMode.gamepad);
		if ((bool)MainManager.I && MainManager.I.leavingScene)
		{
			parent.gameObject.SetActive(value: false);
			return;
		}
		if (R.InTutorial() && !tutorialGoldDisplayed)
		{
			parent.gameObject.SetActive(value: false);
			return;
		}
		if (!blinkingGold)
		{
			parent.gameObject.SetActive(value: true);
		}
		tm.text = Data.saveFile.currentGameSave.gold.ToString();
		for (int i = 0; i < goldFeedbackDurations.Count; i++)
		{
			goldFeedbackDurations[i] -= Time.deltaTime;
			if (goldFeedbackDurations[i] <= 0f)
			{
				goldFeedbackDurations[i] = 0f;
			}
		}
		if (Data.saveFile.currentGameSave.goldenImpsBonus + Data.saveFile.currentGameSave.permanentGoldenImpBonus > 0)
		{
			tm_goldenImps.text = "+" + (Data.saveFile.currentGameSave.goldenImpsBonus + Data.saveFile.currentGameSave.permanentGoldenImpBonus + Player.GoldenImpInitialValue());
			goldenImpParent.SetActive(value: true);
		}
		else
		{
			goldenImpParent.SetActive(value: false);
		}
	}

	public void Hide()
	{
		parent.SetActive(value: false);
	}

	public void Display()
	{
		parent.SetActive(value: true);
	}

	public void GoldFeedback(float gain)
	{
		int num = -1;
		for (int i = 0; i < goldFeedbackDurations.Count; i++)
		{
			if (goldFeedbackDurations[i] <= 0f)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			GameObject gameObject = Object.Instantiate(goldFeedbacks[0].gameObject, feedbackParent);
			goldFeedbacks.Add(gameObject.GetComponent<Animator>());
			goldFeedbackTMs.Add(gameObject.GetComponentInChildren<TextMeshProUGUI>());
			goldFeedbackDurations.Add(0f);
			num = goldFeedbacks.Count - 1;
		}
		goldFeedbackDurations[num] = goldFeedbackDuration;
		goldFeedbacks[num].SetTrigger((gain > 0f) ? "gain" : "loss");
		goldFeedbackTMs[num].text = ((gain > 0f) ? "+" : "") + gain;
	}

	public void DisplayArrow()
	{
		StartCoroutine(DisplayArrowCoroutine());
	}

	private IEnumerator DisplayArrowCoroutine()
	{
		arrow.SetActive(value: true);
		yield return new WaitForSeconds(4f);
		arrow.SetActive(value: false);
	}

	public void BlinkGold()
	{
		StartCoroutine(BlinkGoldCoroutine());
	}

	private IEnumerator BlinkGoldCoroutine()
	{
		blinkingGold = true;
		parent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: true);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: false);
		yield return new WaitForSeconds(0.4375f);
		parent.SetActive(value: true);
		blinkingGold = false;
	}
}
