using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ClickableObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
	public UnityEvent event_click;

	public UnityEvent event_enter;

	public UnityEvent event_exit;

	public UnityEvent event_drag;

	[SerializeField]
	private bool detectRightClick;

	public UnityEvent event_rightDrag;

	public UnityEvent event_mouseUp;

	public UnityEvent event_rightMouseUp;

	private bool right;

	private Camera cam;

	private Collider col;

	private void Awake()
	{
		cam = Camera.main;
		col = GetComponent<Collider>();
	}

	private void Update()
	{
		CheckRightClickHold();
	}

	private void CheckRightClickHold()
	{
		if (!detectRightClick)
		{
			return;
		}
		Ray ray = cam.ScreenPointToRay(Input.mousePosition);
		if (In.RightClickHeld())
		{
			if (Physics.Raycast(ray, out var hitInfo) && hitInfo.collider == col)
			{
				event_rightDrag.Invoke();
				right = true;
			}
			else if (right)
			{
				right = false;
				event_rightMouseUp.Invoke();
			}
		}
		else if (right)
		{
			right = false;
			event_rightMouseUp.Invoke();
		}
	}

	private void OnMouseDown()
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy))
		{
			event_click.Invoke();
		}
	}

	private void OnMouseEnter()
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_enter.Invoke();
		}
	}

	private void OnMouseExit()
	{
		event_exit.Invoke();
	}

	private void OnMouseDrag()
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_drag.Invoke();
		}
	}

	private void OnMouseUp()
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_mouseUp.Invoke();
		}
	}

	// Touch/mobile support via EventSystem
	public void OnPointerEnter(PointerEventData eventData)
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_enter.Invoke();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		event_exit.Invoke();
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy))
		{
			event_click.Invoke();
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_mouseUp.Invoke();
		}
	}

	public void OnDrag(PointerEventData eventData)
	{
		if ((!PauseUI.I || !PauseUI.I.parent.activeInHierarchy) && (!BookManagerUI.I || !BookManagerUI.I.parent.activeInHierarchy) && (!SettingsUI.I || !SettingsUI.I.parent.activeInHierarchy))
		{
			event_drag.Invoke();
		}
	}
}
