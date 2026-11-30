using UnityEngine;
using UnityEngine.InputSystem;

public static class In
{
	public static bool DetectingGamePad()
	{
		return Gamepad.current != null;
	}

	private static bool KeyHeldInArray(KeyCode[] array)
	{
		for (int i = 0; i < array.Length; i++)
		{
			if (Input.GetKey(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool KeyPressedInArray(KeyCode[] array)
	{
		for (int i = 0; i < array.Length; i++)
		{
			if (Input.GetKeyDown(array[i]))
			{
				return true;
			}
		}
		return false;
	}

	public static bool LeftHeld()
	{
		if (MobileTouchControls.LeftHeld)
		{
			return true;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad())
		{
			if (Gamepad.current.dpad.left.ReadValue() > 0f)
			{
				return true;
			}
			if (Gamepad.current.rightStick.left.ReadValue() > 0f)
			{
				return true;
			}
		}
		return KeyHeldInArray(R.gs.leftKeys);
	}

	public static bool RightHeld()
	{
		if (MobileTouchControls.RightHeld)
		{
			return true;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad())
		{
			if (Gamepad.current.dpad.right.ReadValue() > 0f)
			{
				return true;
			}
			if (Gamepad.current.rightStick.right.ReadValue() > 0f)
			{
				return true;
			}
		}
		return KeyHeldInArray(R.gs.rightKeys);
	}

	public static bool LeftPressed()
	{
		if (MobileTouchControls.LeftPressedThisFrame)
		{
			return true;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad() && Gamepad.current.buttonWest.wasPressedThisFrame)
		{
			return true;
		}
		return KeyPressedInArray(R.gs.leftKeys);
	}

	public static bool RerollPressed()
	{
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad() && Gamepad.current.yButton.wasPressedThisFrame)
		{
			return true;
		}
		return KeyPressedInArray(R.gs.rerollKeys);
	}

	public static bool RightPressed()
	{
		if (MobileTouchControls.RightPressedThisFrame)
		{
			return true;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad() && Gamepad.current.buttonEast.wasPressedThisFrame)
		{
			return true;
		}
		return KeyPressedInArray(R.gs.rightKeys);
	}

	public static bool HolyPressed()
	{
		if (MobileTouchControls.ConsumeHolyPressed())
		{
			return true;
		}
		if (Data.saveFile.controlMode == ControlMode.gamepad && (Gamepad.current.leftTrigger.wasPressedThisFrame || Gamepad.current.rightTrigger.wasPressedThisFrame))
		{
			return true;
		}
		if (RightClickPressed())
		{
			return true;
		}
		return KeyPressedInArray(R.gs.holyKeys);
	}

	public static bool RightClickPressed()
	{
		if (Input.GetMouseButtonDown(1))
		{
			return true;
		}
		return KeyPressedInArray(R.gs.rightClickKeys);
	}

	public static bool RightClickHeld()
	{
		if (Input.GetMouseButton(1))
		{
			return true;
		}
		if (Application.isMobilePlatform && MobileTouchControls.RightClickHeld)
		{
			return true;
		}
		return KeyHeldInArray(R.gs.rightClickKeys);
	}

	public static bool ToggleAutoFervorPressed()
	{
		return KeyPressedInArray(R.gs.toggleAutoHolyKeys);
	}

	public static bool EnterPressed()
	{
		return KeyPressedInArray(R.gs.enterKeys);
	}

	public static bool ShiftHeld()
	{
		return Input.GetKey(KeyCode.LeftShift);
	}

	public static Vector2 MousePosition()
	{
		return MobileTouchControls.PointerPosition(Input.mousePosition) * (1920f / (float)Screen.width);
	}

	public static Vector2 MousePositionRatio()
	{
		return MousePosition() / 1920f;
	}

	public static bool PausePressed()
	{
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad())
		{
			return Gamepad.current.startButton.wasPressedThisFrame;
		}
		return KeyPressedInArray(R.gs.pauseKeys);
	}

	public static bool TabHeld()
	{
		if (Data.saveFile.controlMode == ControlMode.gamepad && DetectingGamePad())
		{
			return Gamepad.current.leftShoulder.wasPressedThisFrame;
		}
		return Input.GetKey(KeyCode.Tab);
	}
}
