using UnityEngine;

public class MouseControl : MonoBehaviour
{
	public static MouseControl I;

	[SerializeField]
	private GameObject target;

	public Vector3 targetPos;

	private void Awake()
	{
		I = this;
	}

	private void Update()
	{
		targetPos = Vector3.zero;
		if (Data.saveFile.controlMode == ControlMode.keyboard)
		{
			target.SetActive(value: false);
			return;
		}
		if (MainManager.I.gameState != GameState.boss && MainManager.I.gameState != GameState.play)
		{
			target.SetActive(value: false);
			return;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad)
		{
			target.SetActive(value: false);
			return;
		}
		target.SetActive(value: true);
		targetPos.z = PlayerMovement.I.transform.position.z;
		float num = 0f;
		if (In.MousePositionRatio().x > 0.25f)
		{
			num = (In.MousePositionRatio().x - 0.25f) * 2f;
			if (In.MousePositionRatio().x > 0.75f)
			{
				num = 1f;
			}
		}
		targetPos.x = 0f - (R.ls.opponentSpawnWidth - 0.5f) / 2f + (R.ls.opponentSpawnWidth - 0.75f) * num;
		target.transform.position = targetPos;
		if (R.InTutorial() && PlayerDisplay.I.GunHidden())
		{
			target.transform.position += new Vector3(-0.3f, 0f, 0f);
		}
	}
}
