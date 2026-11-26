using UnityEngine;

public class CursorUI : MonoBehaviour
{
	public static CursorUI I;

	[SerializeField]
	private RectTransform rt_cursor;

	private Vector2 lastPos = Vector3.zero;

	[SerializeField]
	private float invisibleDelay;

	private float t;

	[SerializeField]
	private bool gamePad;

	[SerializeField]
	private Animator anim_cursor;

	[SerializeField]
	private GameObject parent;

	private void Awake()
	{
		if (!gamePad)
		{
			I = this;
		}
	}

	private void Start()
	{
		anim_cursor.SetBool("hand", value: true);
	}

	private void Update()
	{
		if (Cursor.visible)
		{
			Cursor.visible = false;
			Cursor.lockState = CursorLockMode.None;
		}
		float num = 1080f / (float)Screen.height;
		if (gamePad)
		{
			if (In.DetectingGamePad() && (bool)GamepadCursor.I && Data.saveFile.controlMode == ControlMode.gamepad)
			{
				parent.SetActive(value: true);
				rt_cursor.anchoredPosition = GamepadCursor.I.cursorPos * num;
				if (R.InTutorial() && MainManager.I.birthStage >= 0)
				{
					Data.saveFile.controlMode = ControlMode.gamepad;
				}
			}
			else
			{
				parent.SetActive(value: false);
			}
		}
		else
		{
			rt_cursor.anchoredPosition = Input.mousePosition * num;
		}
		if (MainManager.I == null && Data.saveFile.controlMode != ControlMode.gamepad && !gamePad)
		{
			parent.SetActive(value: true);
			return;
		}
		if (MainManager.I == null && Data.saveFile.controlMode == ControlMode.gamepad && gamePad)
		{
			parent.SetActive(value: true);
			return;
		}
		if (Data.saveFile.controlMode == ControlMode.mouse)
		{
			parent.SetActive(value: true);
			return;
		}
		if ((bool)MainManager.I)
		{
			anim_cursor.SetBool("hand", value: true);
			if (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss && Data.saveFile.controlMode != ControlMode.gamepad && !gamePad)
			{
				parent.SetActive(value: true);
				return;
			}
			if (MainManager.I.gameState != GameState.play && MainManager.I.gameState != GameState.boss && Data.saveFile.controlMode == ControlMode.gamepad && gamePad)
			{
				parent.SetActive(value: true);
				return;
			}
		}
		if (lastPos != rt_cursor.anchoredPosition)
		{
			lastPos = rt_cursor.anchoredPosition;
			t = invisibleDelay;
		}
		t -= Time.deltaTime;
		if (t <= 0f)
		{
			parent.SetActive(value: false);
		}
		else
		{
			parent.SetActive(value: true);
		}
	}

	public void StartHoveringWriteElement()
	{
		if ((bool)BookManagerUI.I && BookManagerUI.I.parent.activeInHierarchy)
		{
			anim_cursor.SetBool("hand", value: false);
		}
	}

	public void StopHovering()
	{
		anim_cursor.SetBool("hand", value: true);
	}

	public void Write()
	{
		if ((bool)BookManagerUI.I && BookManagerUI.I.parent.activeInHierarchy)
		{
			anim_cursor.SetTrigger("write");
		}
	}
}
