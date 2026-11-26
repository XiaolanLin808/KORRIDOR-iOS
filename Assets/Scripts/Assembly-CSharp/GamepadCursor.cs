using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Users;

public class GamepadCursor : MonoBehaviour
{
	public static GamepadCursor I;

	public Mouse virtualMouse;

	public PlayerInput input;

	public Vector2 cursorPos;

	[SerializeField]
	private float cursorSpeed;

	private bool previousMouseState;

	private bool previousRayClick;

	private bool clicked;

	private ClickableObject hovered;

	private void Awake()
	{
		I = this;
	}

	private void Update()
	{
		if (In.DetectingGamePad())
		{
			if (virtualMouse == null)
			{
				CreateVirtualMouse();
			}
			if (Physics.Raycast(Camera.main.ScreenPointToRay(cursorPos), out var hitInfo))
			{
				ClickableObject component = hitInfo.collider.GetComponent<ClickableObject>();
				if (!component)
				{
					return;
				}
				if (hovered != component)
				{
					hovered = component;
					component.event_enter.Invoke();
				}
				bool flag = Gamepad.current.aButton.IsPressed();
				if (previousRayClick != flag)
				{
					if (flag && !clicked)
					{
						clicked = true;
						component.event_click.Invoke();
					}
					previousRayClick = flag;
				}
				if (clicked && !flag)
				{
					clicked = false;
				}
			}
			else if ((bool)hovered)
			{
				hovered.event_exit.Invoke();
				hovered = null;
			}
		}
		else if (virtualMouse != null)
		{
			RemoveVirtualMouse();
		}
	}

	public void CreateVirtualMouse()
	{
		virtualMouse = (Mouse)InputSystem.AddDevice("VirtualMouse");
		InputUser.PerformPairingWithDevice(virtualMouse, input.user);
		InputSystem.onAfterUpdate += UpdateMotion;
	}

	public void RemoveVirtualMouse()
	{
		InputSystem.RemoveDevice(virtualMouse);
		InputSystem.onAfterUpdate -= UpdateMotion;
		virtualMouse = null;
	}

	private void UpdateMotion()
	{
		if (In.DetectingGamePad())
		{
			Vector2 vector = Gamepad.current.leftStick.ReadValue();
			vector *= cursorSpeed * Time.unscaledDeltaTime;
			Vector2 vector2 = virtualMouse.position.ReadValue() + vector;
			vector2.x = Mathf.Clamp(vector2.x, 0f, Screen.width);
			vector2.y = Mathf.Clamp(vector2.y, 0f, Screen.height);
			InputState.Change(virtualMouse.position, vector2);
			InputState.Change(virtualMouse.delta, vector);
			bool flag = Gamepad.current.aButton.IsPressed();
			if (previousMouseState != flag)
			{
				virtualMouse.CopyState<MouseState>(out var state);
				state.WithButton(MouseButton.Left, flag);
				state.position = vector2;
				InputState.Change(virtualMouse, state);
				previousMouseState = flag;
			}
			cursorPos = vector2;
		}
	}
}
