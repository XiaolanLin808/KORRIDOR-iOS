using TMPro;
using UnityEngine;

public class Console : MonoBehaviour
{
	public static Console I;

	[Header("Tweakable values")]
	[SerializeField]
	private string colorCodeBase = "F0F0F0";

	[SerializeField]
	private string colorCodeWarning = "FFC107";

	[SerializeField]
	private string colorCodeError = "FF534A";

	[Header("Internal references")]
	[SerializeField]
	private GameObject graphicsParent;

	[SerializeField]
	private TextMeshProUGUI outputTM;

	[SerializeField]
	private bool active;

	private void Awake()
	{
		I = this;
		Hide();
	}

	private void Start()
	{
		Hide();
		outputTM.text = "";
	}

	public void Log(string input, Style style = Style.REGULAR)
	{
		Debug.Log(input);
		Sentence sentence = new Sentence(input, style, colorCodeBase);
		TextMeshProUGUI textMeshProUGUI = outputTM;
		textMeshProUGUI.text = textMeshProUGUI.text + "\n" + sentence.GetStylizedSentence();
	}

	public void LogWarning(string input, Style style = Style.REGULAR)
	{
		Debug.LogWarning(input);
		Sentence sentence = new Sentence(input, style, colorCodeWarning);
		TextMeshProUGUI textMeshProUGUI = outputTM;
		textMeshProUGUI.text = textMeshProUGUI.text + "\n" + sentence.GetStylizedSentence();
	}

	public void LogError(string input, Style style = Style.REGULAR)
	{
		Debug.LogError(input);
		Sentence sentence = new Sentence(input, style, colorCodeError);
		TextMeshProUGUI textMeshProUGUI = outputTM;
		textMeshProUGUI.text = textMeshProUGUI.text + "\n" + sentence.GetStylizedSentence();
	}

	private void Update()
	{
		if (R.init)
		{
			HandleShortcut();
		}
	}

	private void HandleShortcut()
	{
		if (R.gs.canOpenConsole && Input.GetKeyDown(KeyCode.C))
		{
			Toggle();
		}
	}

	public void Toggle()
	{
		if (active)
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void Hide()
	{
		graphicsParent.SetActive(value: false);
		active = false;
	}

	private void Show()
	{
		graphicsParent.SetActive(value: true);
		active = true;
	}
}
