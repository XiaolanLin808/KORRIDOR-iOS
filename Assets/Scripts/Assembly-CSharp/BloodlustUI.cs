using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BloodlustUI : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private Image clock;

	[SerializeField]
	private TextMeshProUGUI activeTM;

	private void Update()
	{
		if (!Player.HasBloodEffect())
		{
			parent.SetActive(value: false);
			return;
		}
		if (!Player.BloodlustOn())
		{
			parent.SetActive(value: false);
			return;
		}
		if (!R.gs.enableUI)
		{
			parent.SetActive(value: false);
			return;
		}
		if (MainManager.I.gameState == GameState.cinematic || MainManager.I.gameState == GameState.win || MainManager.I.gameState == GameState.pause)
		{
			parent.SetActive(value: false);
			return;
		}
		parent.SetActive(value: true);
		clock.gameObject.SetActive(Player.BloodlustOn());
		if (Player.activeBloodlusts.Count > 1)
		{
			activeTM.text = Player.activeBloodlusts.Count.ToString();
		}
		else
		{
			activeTM.text = "";
		}
		clock.fillAmount = Player.activeBloodlusts[0] / Player.BloodlustDuration();
	}
}
