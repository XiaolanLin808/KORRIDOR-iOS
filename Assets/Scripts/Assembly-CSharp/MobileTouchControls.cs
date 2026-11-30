using System.Collections.Generic;
using System.Runtime.InteropServices;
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

	// Touch equivalent of right-click hold (long-press on non-control area)
	public static bool RightClickHeld => rightDragActive;

	// One-frame press edges, sampled early each frame so every reader (MainManager, BookManagerUI)
	// sees the same press exactly once. Keyboard A/D presses open the intro book and turn pages;
	// without these the touch buttons could only "hold".
	private static bool prevLeft, prevRight, leftPressedNow, rightPressedNow;
	public static bool LeftPressedThisFrame => leftPressedNow;
	public static bool RightPressedThisFrame => rightPressedNow;

	// Long-press / two-finger detection for right-click equivalents
	private static float rightDragHoldTimer;
	private static Vector2 rightDragStartPos;
	private static bool rightDragActive;
	private static int rightDragFingerId = -1;
	private const float RightDragHoldTime = 0.35f;
	private const float RightDragMoveThreshold = 20f;

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void CreateAtStartup()
	{
		if (!Application.isMobilePlatform && !PreviewRequested())
		{
			return;
		}

		GameObject host = new GameObject("MobileTouchControls");
		DontDestroyOnLoad(host);
		host.AddComponent<MobileTouchControls>();
	}

	// Laptop preview: the Windows test build shows the touch controls with -touchui.
	private static bool PreviewRequested()
	{
#if KORRIDOR_DIAG
		return System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-touchui") >= 0;
#else
		return false;
#endif
	}

#if UNITY_IOS && !UNITY_EDITOR
	[DllImport("__Internal")]
	private static extern void KorridorHapticTap(int style);
#endif

	// Light haptic tick on iPhone (Assets/Plugins/iOS/KorridorHaptics.mm); no-op elsewhere.
	public static void Haptic(int style)
	{
#if UNITY_IOS && !UNITY_EDITOR
		KorridorHapticTap(style);
#endif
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
		if (Application.isMobilePlatform || PreviewRequested())
		{
			CreateControls();
		}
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
			// birthStage: 0 = intro book waiting for a LEFT/RIGHT press (buttons needed),
			// 1..2 = intro cutscene (no input: hide), -1 = normal play.
			bool inGame = MainManager.I != null &&
				(MainManager.I.gameState == GameState.play || MainManager.I.gameState == GameState.boss) &&
				MainManager.I.birthStage <= 0;
			controlsPanel.SetActive(inGame);
		}

		// Handle long-press / two-finger gestures for right-click equivalents
		if (Application.isMobilePlatform && Touchscreen.current != null)
		{
			var touches = Touchscreen.current.touches;
			int touchCount = 0;
			for (int i = 0; i < touches.Count; i++)
			{
				if (touches[i].press.isPressed)
				{
					touchCount++;
				}
			}

			// Two-finger tap = Holy (right-click)
			if (touchCount >= 2)
			{
				for (int i = 0; i < touches.Count; i++)
				{
					if (touches[i].press.wasPressedThisFrame)
					{
						// Check if both touches started at roughly same time
						bool simultaneous = true;
						for (int j = 0; j < touches.Count; j++)
						{
							if (i != j && touches[j].press.isPressed && !touches[j].press.wasPressedThisFrame)
							{
								simultaneous = false;
								break;
							}
						}
						if (simultaneous)
						{
							MobileTouchControls.SetButtonState(TouchAction.Holy, true);
							Haptic(1);
						}
					}
				}
			}

			// Long-press (hold) on non-control area = RightDrag for ClickableObjects
			for (int i = 0; i < touches.Count; i++)
			{
				if (!touches[i].press.isPressed)
					continue;

				Vector2 pos = touches[i].position.ReadValue();
				if (IsControlArea(pos))
					continue;

				if (touches[i].press.wasPressedThisFrame)
				{
					rightDragStartPos = pos;
					rightDragHoldTimer = 0f;
					rightDragFingerId = touches[i].touchId.ReadValue();
					rightDragActive = false;
				}
				else if (touches[i].touchId.ReadValue() == rightDragFingerId)
				{
					rightDragHoldTimer += Time.deltaTime;
					float moveDist = Vector2.Distance(pos, rightDragStartPos);

					if (!rightDragActive && rightDragHoldTimer >= RightDragHoldTime && moveDist < RightDragMoveThreshold)
					{
						rightDragActive = true;
						Haptic(0); // Light haptic when long-press triggers
					}
				}
			}

			// Check for touch release
			if (touchCount == 0)
			{
				rightDragFingerId = -1;
				rightDragActive = false;
			}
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

		Color stone = new Color(0.10f, 0.08f, 0.12f, 0.72f);
		CreateButton("MoveLeft", null, TouchAction.Left, new Vector2(110f, 100f), new Vector2(250f, 200f), stone);
		CreateButton("MoveRight", null, TouchAction.Right, new Vector2(400f, 100f), new Vector2(250f, 200f), stone);
		CreateButton("Holy", "HOLY", TouchAction.Holy, new Vector2(-110f, 110f), new Vector2(260f, 210f), new Color(0.42f, 0.13f, 0.10f, 0.80f));
		ApplySafeArea();
	}

	// Invisible hit area around each visible button: a thumb that lands slightly off still counts.
	private const float HitPadding = 40f;

	private void CreateButton(string objectName, string label, TouchAction action, Vector2 position, Vector2 size, Color color)
	{
		bool right = action == TouchAction.Holy;
		GameObject hitObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(MobileTouchButton));
		hitObject.transform.SetParent(controlsPanel.transform, false);
		RectTransform rect = hitObject.GetComponent<RectTransform>();
		rect.anchorMin = rect.anchorMax = right ? new Vector2(1f, 0f) : Vector2.zero;
		rect.pivot = new Vector2(right ? 1f : 0f, 0f);
		rect.anchoredPosition = position + new Vector2(right ? HitPadding : -HitPadding, -HitPadding);
		rect.sizeDelta = size + Vector2.one * (2f * HitPadding);
		Image hit = hitObject.GetComponent<Image>();
		hit.color = new Color(0f, 0f, 0f, 0f);   // invisible, still receives touches
		hit.raycastTarget = true;
		controlRects.Add(rect);

		GameObject faceObject = new GameObject("Face", typeof(RectTransform), typeof(Image));
		faceObject.transform.SetParent(hitObject.transform, false);
		RectTransform faceRect = faceObject.GetComponent<RectTransform>();
		faceRect.anchorMin = Vector2.zero;
		faceRect.anchorMax = Vector2.one;
		faceRect.offsetMin = Vector2.one * HitPadding;
		faceRect.offsetMax = -Vector2.one * HitPadding;
		Image face = faceObject.GetComponent<Image>();
		face.sprite = RoundedSprite();
		face.type = Image.Type.Sliced;
		face.color = color;
		face.raycastTarget = false;

		if (label == null)
		{
			GameObject iconObject = new GameObject("Arrow", typeof(RectTransform), typeof(Image));
			iconObject.transform.SetParent(faceObject.transform, false);
			RectTransform iconRect = iconObject.GetComponent<RectTransform>();
			iconRect.sizeDelta = new Vector2(96f, 96f);
			iconRect.localScale = new Vector3(action == TouchAction.Left ? -1f : 1f, 1f, 1f);
			Image icon = iconObject.GetComponent<Image>();
			icon.sprite = ArrowSprite();
			icon.color = new Color(0.93f, 0.86f, 0.72f, 0.95f);
			icon.raycastTarget = false;
		}
		else
		{
			GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
			textObject.transform.SetParent(faceObject.transform, false);
			RectTransform textRect = textObject.GetComponent<RectTransform>();
			textRect.anchorMin = Vector2.zero;
			textRect.anchorMax = Vector2.one;
			textRect.offsetMin = new Vector2(8f, 4f);
			textRect.offsetMax = new Vector2(-8f, -4f);
			Text text = textObject.GetComponent<Text>();
			text.text = label;
			text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
			text.fontSize = 40;
			text.fontStyle = FontStyle.Bold;
			text.alignment = TextAnchor.MiddleCenter;
			text.color = new Color(1f, 0.93f, 0.78f, 1f);
			text.raycastTarget = false;
		}

		hitObject.GetComponent<MobileTouchButton>().Configure(action, face);
	}

	private static Sprite roundedSprite, arrowSprite;

	// 9-sliced rounded panel with a lighter rim, generated once (no art assets needed).
	private static Sprite RoundedSprite()
	{
		if (roundedSprite != null) return roundedSprite;
		const int n = 96, r = 28;
		var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "TouchButtonRounded" };
		var px = new Color32[n * n];
		for (int y = 0; y < n; y++)
		for (int x = 0; x < n; x++)
		{
			float cx = Mathf.Clamp(x + 0.5f, r, n - r), cy = Mathf.Clamp(y + 0.5f, r, n - r);
			float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
			float inside = Mathf.Clamp01(r - d);                                // anti-aliased edge
			float rim = Mathf.Clamp01(1f - Mathf.Abs(d - (r - 3f)) / 2f);       // lighter border ring
			byte v = (byte)(255 * Mathf.Lerp(0.78f, 1f, rim));
			px[y * n + x] = new Color32(v, v, v, (byte)(255 * inside));
		}
		tex.SetPixels32(px);
		tex.Apply();
		roundedSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(r + 4, r + 4, r + 4, r + 4));
		return roundedSprite;
	}

	// Right-pointing triangle; mirrored for LEFT.
	private static Sprite ArrowSprite()
	{
		if (arrowSprite != null) return arrowSprite;
		const int n = 96;
		var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "TouchButtonArrow" };
		var px = new Color32[n * n];
		for (int y = 0; y < n; y++)
		for (int x = 0; x < n; x++)
		{
			float u = (x + 0.5f) / n, v = (y + 0.5f) / n;
			// tip at (0.82, 0.5); base edge at u = 0.22 spanning v 0.12..0.88
			float halfHeight = 0.38f * (0.82f - u) / 0.60f;
			float a = (u >= 0.22f && u <= 0.82f) ? Mathf.Clamp01((halfHeight - Mathf.Abs(v - 0.5f)) * n) : 0f;
			a *= Mathf.Clamp01((u - 0.22f) * n);
			px[y * n + x] = new Color32(255, 255, 255, (byte)(255 * a));
		}
		tex.SetPixels32(px);
		tex.Apply();
		arrowSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
		return arrowSprite;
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
		MobileTouchControls.Haptic(action == MobileTouchControls.TouchAction.Holy ? 1 : 0);
		if (image != null)
		{
			image.color = Color.Lerp(normalColor, Color.white, 0.3f);
			image.rectTransform.localScale = Vector3.one * 0.94f;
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
			image.rectTransform.localScale = Vector3.one;
		}
	}
}
