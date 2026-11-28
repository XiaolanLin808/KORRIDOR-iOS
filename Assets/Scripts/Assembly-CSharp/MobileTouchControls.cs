using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public sealed class MobileTouchControls : MonoBehaviour
{
	public enum TouchAction
	{
		Left,
		Right,
		Holy
	}

	private static readonly List<RectTransform> controlRects = new List<RectTransform>();
	private static Vector2 lastPointerPosition;
	private static bool hasLastPointerPosition;
	private static bool leftHeld;
	private static bool rightHeld;
	private static int holyPressedUntilFrame = -1;

	private RectTransform safeArea;
	private GameObject controlsPanel;
	private bool appliedMobileControlMode;

	public static bool LeftHeld => leftHeld;
	public static bool RightHeld => rightHeld;

	// One-frame press edges, sampled early each frame so every reader (MainManager, BookManagerUI)
	// sees the same press exactly once. Keyboard A/D presses open the intro book and turn pages;
	// without these the touch buttons could only "hold".
	private static bool prevLeft, prevRight, leftPressedNow, rightPressedNow;
	public static bool LeftPressedThisFrame => leftPressedNow;
	public static bool RightPressedThisFrame => rightPressedNow;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void CreateAtStartup()
	{
		if (!Application.isMobilePlatform)
		{
			return;
		}

		GameObject host = new GameObject("MobileTouchControls");
		DontDestroyOnLoad(host);
		host.AddComponent<MobileTouchControls>();
	}

	private void Awake()
	{
		Screen.autorotateToPortrait = false;
		Screen.autorotateToPortraitUpsideDown = false;
		Screen.autorotateToLandscapeLeft = true;
		Screen.autorotateToLandscapeRight = true;
		Screen.orientation = ScreenOrientation.AutoRotation;
	}

	private void Start()
	{
		EnsureEventSystem();
		CreateControls();
	}

	private void Update()
	{
		leftPressedNow = leftHeld && !prevLeft;
		rightPressedNow = rightHeld && !prevRight;
		prevLeft = leftHeld;
		prevRight = rightHeld;
		if (!appliedMobileControlMode && Data.saveFile != null)
		{
			Data.saveFile.controlMode = ControlMode.mouse;
			appliedMobileControlMode = true;
		}

		if (controlsPanel != null)
		{
			bool inGame = MainManager.I != null &&
				(MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss);
			controlsPanel.SetActive(inGame);
		}

		ApplySafeArea();
	}

	private void EnsureEventSystem()
	{
		if (EventSystem.current != null)
		{
			return;
		}

		GameObject eventSystem = new GameObject("MobileTouchEventSystem");
		eventSystem.AddComponent<EventSystem>();
		eventSystem.AddComponent<StandaloneInputModule>();
		DontDestroyOnLoad(eventSystem);
	}

	private void CreateControls()
	{
		GameObject canvasObject = new GameObject("MobileTouchCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
		DontDestroyOnLoad(canvasObject);

		Canvas canvas = canvasObject.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 100;

		CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
		scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		scaler.referenceResolution = new Vector2(1920f, 1080f);
		scaler.matchWidthOrHeight = 0.5f;

		GameObject safeAreaObject = new GameObject("SafeArea", typeof(RectTransform));
		safeAreaObject.transform.SetParent(canvasObject.transform, false);
		safeArea = safeAreaObject.GetComponent<RectTransform>();
		controlsPanel = new GameObject("GameplayControls", typeof(RectTransform));
		controlsPanel.transform.SetParent(safeArea, false);

		CreateButton("MoveLeft", "LEFT", TouchAction.Left, new Vector2(155f, 135f), new Vector2(205f, 150f), new Color(0.11f, 0.09f, 0.14f, 0.68f));
		CreateButton("MoveRight", "RIGHT", TouchAction.Right, new Vector2(385f, 135f), new Vector2(205f, 150f), new Color(0.11f, 0.09f, 0.14f, 0.68f));
		CreateButton("Holy", "HOLY", TouchAction.Holy, new Vector2(-155f, 145f), new Vector2(220f, 170f), new Color(0.35f, 0.12f, 0.12f, 0.78f));
		ApplySafeArea();
	}

	private void CreateButton(string objectName, string label, TouchAction action, Vector2 position, Vector2 size, Color color)
	{
		GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(MobileTouchButton));
		buttonObject.transform.SetParent(controlsPanel.transform, false);
		RectTransform rect = buttonObject.GetComponent<RectTransform>();
		rect.anchorMin = action == TouchAction.Holy ? new Vector2(1f, 0f) : Vector2.zero;
		rect.anchorMax = action == TouchAction.Holy ? new Vector2(1f, 0f) : Vector2.zero;
		rect.pivot = new Vector2(action == TouchAction.Holy ? 1f : 0f, 0f);
		rect.anchoredPosition = position;
		rect.sizeDelta = size;

		Image image = buttonObject.GetComponent<Image>();
		image.color = color;
		image.raycastTarget = true;
		MobileTouchButton touchButton = buttonObject.GetComponent<MobileTouchButton>();
		touchButton.Configure(action, image);
		controlRects.Add(rect);

		GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
		textObject.transform.SetParent(buttonObject.transform, false);
		RectTransform textRect = textObject.GetComponent<RectTransform>();
		textRect.anchorMin = Vector2.zero;
		textRect.anchorMax = Vector2.one;
		textRect.offsetMin = new Vector2(8f, 4f);
		textRect.offsetMax = new Vector2(-8f, -4f);
		Text text = textObject.GetComponent<Text>();
		text.text = label;
		text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		text.fontSize = action == TouchAction.Holy ? 34 : 30;
		text.fontStyle = FontStyle.Bold;
		text.alignment = TextAnchor.MiddleCenter;
		text.color = Color.white;
		text.raycastTarget = false;
	}

	private void ApplySafeArea()
	{
		if (safeArea == null)
		{
			return;
		}

		Rect area = Screen.safeArea;
		safeArea.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
		safeArea.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
		safeArea.offsetMin = Vector2.zero;
		safeArea.offsetMax = Vector2.zero;
	}

	public static Vector2 PointerPosition(Vector2 fallback)
	{
		if (Application.isMobilePlatform && Touchscreen.current != null)
		{
			var touches = Touchscreen.current.touches;
			bool anyTouchDown = false;
			for (int i = 0; i < touches.Count; i++)
			{
				if (!touches[i].press.isPressed)
				{
					continue;
				}

				anyTouchDown = true;
				Vector2 position = touches[i].position.ReadValue();
				if (IsControlArea(position))
				{
					continue;
				}

				lastPointerPosition = position;
				hasLastPointerPosition = true;
				return position;
			}

			if (anyTouchDown && hasLastPointerPosition)
			{
				return lastPointerPosition;
			}

			if (!anyTouchDown && hasLastPointerPosition)
			{
				return lastPointerPosition;
			}
		}

		return fallback;
	}

	private static bool IsControlArea(Vector2 screenPosition)
	{
		for (int i = controlRects.Count - 1; i >= 0; i--)
		{
			if (controlRects[i] == null)
			{
				controlRects.RemoveAt(i);
				continue;
			}

			if (controlRects[i].gameObject.activeInHierarchy &&
				RectTransformUtility.RectangleContainsScreenPoint(controlRects[i], screenPosition, null))
			{
				return true;
			}
		}

		return false;
	}

	public static void SetButtonState(TouchAction action, bool pressed)
	{
		switch (action)
		{
		case TouchAction.Left:
			leftHeld = pressed;
			break;
		case TouchAction.Right:
			rightHeld = pressed;
			break;
		case TouchAction.Holy:
			if (pressed)
			{
				holyPressedUntilFrame = Time.frameCount + 1;
			}
			break;
		}
	}

	public static bool ConsumeHolyPressed()
	{
		if (Time.frameCount > holyPressedUntilFrame)
		{
			return false;
		}

		holyPressedUntilFrame = -1;
		return true;
	}
}

public sealed class MobileTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
	public MobileTouchControls.TouchAction action;
	public Image image;

	private int activePointerId = int.MinValue;
	private Color normalColor;

	private void Awake()
	{
		if (image != null)
		{
			normalColor = image.color;
		}
	}

	public void Configure(MobileTouchControls.TouchAction touchAction, Image buttonImage)
	{
		action = touchAction;
		image = buttonImage;
		normalColor = image.color;
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		activePointerId = eventData.pointerId;
		MobileTouchControls.SetButtonState(action, true);
		if (image != null)
		{
			image.color = Color.Lerp(normalColor, Color.white, 0.3f);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		Release(eventData.pointerId);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		Release(eventData.pointerId);
	}

	private void OnDisable()
	{
		Release(activePointerId);
	}

	private void Release(int pointerId)
	{
		if (activePointerId != pointerId)
		{
			return;
		}

		activePointerId = int.MinValue;
		MobileTouchControls.SetButtonState(action, false);
		if (image != null)
		{
			image.color = normalColor;
		}
	}
}
