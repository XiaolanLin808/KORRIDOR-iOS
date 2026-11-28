using UnityEngine;

public class TutorialMessage : MonoBehaviour
{
	public string message;

	public bool displayHealth;

	public bool displayGold;

	public bool setsCameraToNormal;

	public bool movementTutorial;

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.tag == "Player"))
		{
			return;
		}
		if (movementTutorial)
		{
			if (Application.isMobilePlatform)
			{
				MessageUI.I.DisplayTutorialMessage("hold LEFT and RIGHT to move");
			}
			else 			if (Data.saveFile.controlMode == ControlMode.mouse)
			{
				MessageUI.I.DisplayTutorialMessage("press A and D to move");
			}
			else
			{
				MessageUI.I.DisplayTutorialMessage("use your Mouse to move");
			}
		}
		else
		{
			MessageUI.I.DisplayTutorialMessage(message);
		}
		if (displayHealth)
		{
			HealthUI.I.hidden = false;
			HealthUI.I.DisplayArrow();
		}
		if (displayGold)
		{
			ResourcesUI.I.tutorialGoldDisplayed = true;
		}
		if (setsCameraToNormal)
		{
			CameraMovement.I.SetToMode(R.graphic.cameraMode_normal);
		}
	}
}
