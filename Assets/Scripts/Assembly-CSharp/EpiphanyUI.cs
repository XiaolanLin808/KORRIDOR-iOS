using UnityEngine;
using UnityEngine.UI;

public class EpiphanyUI : MonoBehaviour
{
	[SerializeField]
	private Image clock;

	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private PanelMovementUI panelMovement;

	private bool displayed;

	private void Awake()
	{
		panelMovement.RaiseInstantly();
		displayed = false;
	}

	private void Update()
	{
		if (!R.gs.enableUI)
		{
			return;
		}
		if (Player.epiphanyT <= 0f || R.gs.gameMode == GameMode.video)
		{
			clock.fillAmount = 0f;
			if (displayed)
			{
				displayed = false;
				panelMovement.Raise();
			}
		}
		else
		{
			if (!displayed)
			{
				displayed = true;
				panelMovement.Lower(animate: true, sound: false);
			}
			clock.fillAmount = Player.epiphanyT / R.player.epiphanyDuration;
		}
	}
}
