using UnityEngine;
using UnityEngine.UI;

public class ProgressionUI : MonoBehaviour
{
	public static ProgressionUI I;

	[SerializeField]
	private Image image_playerIcon;

	[SerializeField]
	private Image image_background;

	[SerializeField]
	private Image image_fill;

	[SerializeField]
	private RectTransform playerIconRt;

	[SerializeField]
	private float fadeSpeed;

	public GameObject parent;

	private void Awake()
	{
		I = this;
	}

	public void Setup()
	{
		image_fill.color = R.CurrentLevelConfig().shortcutColor_progression;
	}

	private void Update()
	{
		DisplayUpdate();
	}

	private void DisplayUpdate()
	{
		if (!R.gs.enableUI)
		{
			parent.SetActive(value: false);
		}
		else if ((bool)MainManager.I)
		{
			if (MainManager.I.leavingScene)
			{
				parent.gameObject.SetActive(value: false);
				return;
			}
			float num = MainManager.I.distanceTraveled / (((float)R.CurrentLevelConfig().segmentSpawnParameters.Length + 1f) * R.CurrentLevelConfig().segmentLength);
			image_fill.fillAmount = num;
			playerIconRt.anchoredPosition = new Vector2(0f, 900f * num);
		}
	}
}
