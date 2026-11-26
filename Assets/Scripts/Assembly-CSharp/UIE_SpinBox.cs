using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIE_SpinBox : MonoBehaviour
{
	[Header("UI Elements")]
	[SerializeField]
	private Button leftButton;

	[SerializeField]
	private Button rightButton;

	[SerializeField]
	private TMP_InputField valueText;

	[Header("Data")]
	[SerializeField]
	private string[] options;

	[SerializeField]
	private int[] optionsValues;

	private int index;

	public UnityEvent<int> OnValueChanged;

	private void Awake()
	{
		leftButton.onClick.AddListener(Prev);
		rightButton.onClick.AddListener(Next);
		UpdateDisplay();
	}

	private void Prev()
	{
		index = (index - 1 + options.Length) % options.Length;
		UpdateDisplay();
		OnValueChanged?.Invoke(index);
	}

	private void Next()
	{
		index = (index + 1) % options.Length;
		UpdateDisplay();
		OnValueChanged?.Invoke(index);
	}

	private void UpdateDisplay()
	{
		valueText.text = options[index];
	}

	public void SetOptionByOptionIndex(int value)
	{
		if (value >= 0)
		{
			index = value;
			UpdateDisplay();
			OnValueChanged?.Invoke(index);
		}
	}

	public int GetValueByOptionIndex(int index)
	{
		return optionsValues[index];
	}
}
