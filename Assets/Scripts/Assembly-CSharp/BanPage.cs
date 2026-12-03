using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BanPage : MonoBehaviour
{
	private ItemConfig currentConfig;

	public CatacombsInteractionManager_BanWall manager;

	[SerializeField]
	private TextMeshPro tm_name;

	[SerializeField]
	private GameObject descriptionParent;

	[SerializeField]
	private TextMeshPro tm_description;

	[SerializeField]
	private TextMeshPro tm_uncover;

	[SerializeField]
	private Image background_covered;

	[SerializeField]
	private SpriteRenderer sr_icon;

	[SerializeField]
	private SpriteRenderer sr_icon_colored;

	[SerializeField]
	private SpriteRenderer sr_icon_banned;

	[SerializeField]
	private GameObject actionsParent;

	[SerializeField]
	private TextMeshPro tm_action;

	[SerializeField]
	private GameObject instructions_ban;

	[SerializeField]
	private GameObject instructions_favor;

	[SerializeField]
	private GameObject object_ban;

	[SerializeField]
	private GameObject object_favor;

	[SerializeField]
	private TextMeshPro tm_favor;

	[SerializeField]
	private TextMeshPro tm_ban;

	[SerializeField]
	private TextMeshPro tm_result;

	[SerializeField]
	private Transform mask;

	[SerializeField]
	private Animator anim;

	private float favorT;

	private float banT;

	public int stage;

	private bool sequencePlaying;

	// Phone gesture: swipe left on the page to ban the skill, swipe right to favor it.
	// The mouse version (hold the left/right button) is still available on desktop.
	// The thresholds are a fraction of the screen width, so they feel the same on every phone.
	private const float SwipePreviewFraction = 0.03f;

	private const float SwipeCommitFraction = 0.065f;

	private static readonly List<GestureTouch> gestureTouches = new List<GestureTouch>();

	private bool swipeTracking;

	private int swipeTouchId = -1;

	private Vector2 swipeStartPosition;

	private int swipeDirection;

	private Collider pageCollider;

	private struct GestureTouch
	{
		public int id;

		public Vector2 position;

		public bool began;

		public bool held;
	}

	private void Awake()
	{
		pageCollider = GetComponent<Collider>();
	}

	public void SetConfig(ItemConfig config)
	{
		currentConfig = config;
		sr_icon.sprite = currentConfig.sprite;
		sr_icon.color = new Color(0f, 0f, 0f, 0.05f);
		sr_icon_colored.gameObject.SetActive(value: false);
		sr_icon_banned.sprite = currentConfig.sprite;
		sr_icon_banned.gameObject.SetActive(value: false);
		tm_description.text = R.ItemDescription(config.ItemId);
		if (Application.isMobilePlatform)
		{
			tm_favor.text = R.TranslationFromKey("swipe right to favor");
			tm_ban.text = R.TranslationFromKey("swipe left to ban");
		}
		else
		{
			tm_favor.text = R.TranslationFromKey("hold right to favor");
			tm_ban.text = R.TranslationFromKey("hold left to ban");
		}
		tm_name.text = "";
		tm_result.gameObject.SetActive(value: false);
		stage = 0;
		tm_uncover.text = "";
		tm_action.text = "";
		StopHover();
	}

	public void Click()
	{
		switch (stage)
		{
		case 0:
			SoundManager.PlaySound("UncoverBanPage");
			Uncover();
			break;
		}
		StartHover();
	}

	private void Update()
	{
		if (stage == 1)
		{
			tm_uncover.text = "";
		}
		if (stage == 1 && favorT > 0f)
		{
			mask.transform.localPosition = new Vector3(0f, 4f * favorT, -1.6f);
		}
		else if (stage == 1 && banT > 0f)
		{
			mask.transform.localPosition = new Vector3(0f, 6f - 4f * banT, -1.6f);
		}
		else
		{
			mask.transform.localPosition = new Vector3(0f, -6f, -1.6f);
		}
		if (In.DetectingGamePad() && Data.saveFile.controlMode == ControlMode.gamepad)
		{
			if (In.LeftHeld())
			{
				Drag();
			}
			else if (In.RightHeld())
			{
				RightDrag();
			}
		}
		UpdateTouchSwipe();
	}

	// Swipe gesture for touch screens: drag left to ban, drag right to favor.
	// The swipe has to start on the page itself, so walking around (which also uses
	// horizontal drags) never bans or favors a skill by accident.
	private void UpdateTouchSwipe()
	{
		if (!Application.isMobilePlatform || stage != 1 || sequencePlaying)
		{
			swipeTracking = false;
			swipeTouchId = -1;
			swipeDirection = 0;
			return;
		}
		CollectTouches();
		if (!swipeTracking)
		{
			for (int i = 0; i < gestureTouches.Count; i++)
			{
				if (!gestureTouches[i].began || !TouchInsidePage(gestureTouches[i].position))
				{
					continue;
				}
				swipeTracking = true;
				swipeTouchId = gestureTouches[i].id;
				swipeStartPosition = gestureTouches[i].position;
				swipeDirection = 0;
			}
			return;
		}
		for (int i = 0; i < gestureTouches.Count; i++)
		{
			if (gestureTouches[i].id != swipeTouchId)
			{
				continue;
			}
			float previewPixels = Screen.width * SwipePreviewFraction;
			float commitPixels = Screen.width * SwipeCommitFraction;
			float deltaX = gestureTouches[i].position.x - swipeStartPosition.x;
			float deltaY = gestureTouches[i].position.y - swipeStartPosition.y;
			if (swipeDirection == 0 && Mathf.Abs(deltaX) >= previewPixels && Mathf.Abs(deltaX) > Mathf.Abs(deltaY))
			{
				swipeDirection = deltaX > 0f ? 1 : -1;
				ShowSwipePreview(swipeDirection);
			}
			if (swipeDirection != 0)
			{
				float progress = Mathf.Clamp01(Mathf.Abs(deltaX) / commitPixels) * 1.6f;
				if (swipeDirection > 0)
				{
					favorT = progress;
					banT = 0f;
				}
				else
				{
					banT = progress;
					favorT = 0f;
				}
			}
			if (gestureTouches[i].held)
			{
				if (swipeDirection != 0 && Mathf.Abs(deltaX) >= commitPixels)
				{
					CommitSwipe();
				}
				return;
			}
			CommitSwipe();
			return;
		}
		CancelSwipe();
	}

	private void CommitSwipe()
	{
		int direction = swipeDirection;
		swipeTracking = false;
		swipeTouchId = -1;
		swipeDirection = 0;
		if (direction > 0)
		{
			Favor();
		}
		else if (direction < 0)
		{
			Ban();
		}
		else
		{
			RestoreSwipePreview();
		}
	}

	private void CancelSwipe()
	{
		swipeTracking = false;
		swipeTouchId = -1;
		if (swipeDirection != 0)
		{
			swipeDirection = 0;
			RestoreSwipePreview();
		}
	}

	private void ShowSwipePreview(int direction)
	{
		if (direction > 0)
		{
			tm_action.text = R.TranslationFromKey("favoring...");
			sr_icon.color = Color.white;
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: false);
			object_favor.SetActive(value: true);
			anim.SetBool("erasing", value: false);
			anim.SetBool("drawing", value: true);
			SoundManager.PlaySound("Draw_Fast");
		}
		else
		{
			tm_action.text = R.TranslationFromKey("banning...");
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: true);
			object_favor.SetActive(value: false);
			anim.SetBool("erasing", value: true);
			anim.SetBool("drawing", value: false);
			sr_icon_banned.gameObject.SetActive(value: true);
			SoundManager.PlaySound("Erase");
		}
	}

	private void RestoreSwipePreview()
	{
		favorT = 0f;
		banT = 0f;
		tm_action.text = "";
		instructions_favor.SetActive(value: true);
		instructions_ban.SetActive(value: true);
		object_ban.SetActive(value: true);
		object_favor.SetActive(value: true);
		anim.SetBool("erasing", value: false);
		anim.SetBool("drawing", value: false);
		sr_icon.color = new Color(1f, 1f, 1f, 0.4f);
		sr_icon_banned.gameObject.SetActive(value: false);
	}

	// The page's collider projected onto the screen: touches inside it belong to the page.
	private bool TouchInsidePage(Vector2 screenPosition)
	{
		Camera cam = Camera.main;
		if (cam == null || pageCollider == null)
		{
			return false;
		}
		Bounds bounds = pageCollider.bounds;
		Vector3 corner1 = cam.WorldToScreenPoint(bounds.min);
		Vector3 corner2 = cam.WorldToScreenPoint(bounds.max);
		if (corner1.z < 0f || corner2.z < 0f)
		{
			return false;
		}
		float minX = Mathf.Min(corner1.x, corner2.x);
		float maxX = Mathf.Max(corner1.x, corner2.x);
		float minY = Mathf.Min(corner1.y, corner2.y);
		float maxY = Mathf.Max(corner1.y, corner2.y);
		return screenPosition.x >= minX && screenPosition.x <= maxX && screenPosition.y >= minY && screenPosition.y <= maxY;
	}

	// The new input system first, the legacy one as a fallback (the project runs with both).
	private static void CollectTouches()
	{
		gestureTouches.Clear();
		if (Touchscreen.current != null)
		{
			var touches = Touchscreen.current.touches;
			for (int i = 0; i < touches.Count; i++)
			{
				gestureTouches.Add(new GestureTouch
				{
					id = touches[i].touchId.ReadValue(),
					position = touches[i].position.ReadValue(),
					began = touches[i].press.wasPressedThisFrame,
					held = touches[i].press.isPressed
				});
			}
			return;
		}
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.touches[i];
			gestureTouches.Add(new GestureTouch
			{
				id = touch.fingerId,
				position = touch.position,
				began = touch.phase == UnityEngine.TouchPhase.Began,
				held = touch.phase != UnityEngine.TouchPhase.Ended && touch.phase != UnityEngine.TouchPhase.Canceled
			});
		}
	}

	public void Uncover()
	{
		stage = 1;
		sr_icon.DOColor(new Color(1f, 1f, 1f, 0.4f), 0.15f);
		tm_name.text = currentConfig.ItemNameTranslated();
		((Graphic)tm_name).DOFade(0f, 0f);
		instructions_ban.SetActive(value: false);
		instructions_favor.SetActive(value: false);
		tm_uncover.text = "";
		tm_action.text = "";
		mask.transform.localPosition = new Vector3(0f, -6f, 0f);
		((Graphic)tm_name).DOFade(1f, 0.15f);
		StartCoroutine(WaitThenEnableChoice());
	}

	private IEnumerator WaitThenEnableChoice()
	{
		sequencePlaying = true;
		yield return new WaitForSeconds(0.3f);
		sequencePlaying = false;
	}

	public void StartHover()
	{
		if (!sequencePlaying)
		{
			if (stage == 0)
			{
				tm_uncover.text = R.TranslationFromKey("click to uncover");
			}
			else if (stage == 1)
			{
				tm_uncover.text = "";
				descriptionParent.SetActive(value: true);
				actionsParent.SetActive(value: true);
				anim.SetBool("choosing", value: true);
			}
			else
			{
				descriptionParent.SetActive(value: true);
				actionsParent.SetActive(value: false);
				tm_action.text = "";
			}
		}
	}

	public void StopHover()
	{
		descriptionParent.SetActive(value: false);
		actionsParent.SetActive(value: false);
		tm_uncover.text = "";
		tm_action.text = "";
		anim.SetBool("choosing", value: false);
		anim.SetBool("erasing", value: false);
		anim.SetBool("drawing", value: false);
		favorT = 0f;
		banT = 0f;
	}

	public void EndDrag()
	{
		tm_action.text = "";
		if (stage == 1)
		{
			instructions_favor.SetActive(value: true);
			instructions_ban.SetActive(value: true);
			object_ban.SetActive(value: true);
			object_favor.SetActive(value: true);
			anim.SetBool("erasing", value: false);
			anim.SetBool("drawing", value: false);
			sr_icon.color = new Color(1f, 1f, 1f, 0.4f);
			sr_icon_banned.gameObject.SetActive(value: false);
		}
		favorT = 0f;
		banT = 0f;
	}

	public void Drag()
	{
		if (swipeTracking)
		{
			return;
		}
		if (stage == 1 && !sequencePlaying)
		{
			favorT = 0f;
			banT += Time.deltaTime;
			tm_action.text = R.TranslationFromKey("banning...");
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: true);
			object_favor.SetActive(value: false);
			anim.SetBool("erasing", value: true);
			sr_icon_banned.gameObject.SetActive(value: true);
			if (banT >= 1.6f)
			{
				banT = 0f;
				Ban();
			}
		}
	}

	public void RightDrag()
	{
		if (swipeTracking)
		{
			return;
		}
		if (stage == 1 && !sequencePlaying)
		{
			banT = 0f;
			favorT += Time.deltaTime;
			tm_action.text = R.TranslationFromKey("favoring...");
			sr_icon.color = Color.white;
			instructions_favor.SetActive(value: false);
			instructions_ban.SetActive(value: false);
			object_ban.SetActive(value: false);
			object_favor.SetActive(value: true);
			anim.SetBool("drawing", value: true);
			if (favorT >= 1.6f)
			{
				favorT = 0f;
				Favor();
			}
		}
	}

	private void Favor()
	{
		sr_icon.color = Color.white;
		sr_icon_colored.color = currentConfig.color;
		sr_icon_colored.gameObject.SetActive(value: true);
		CatacombsManager.I.FavorRune(currentConfig);
		tm_action.text = "";
		stage = 2;
		actionsParent.SetActive(value: false);
		tm_result.gameObject.SetActive(value: true);
		tm_result.text = R.TranslationFromKey("FAVORED");
		SoundManager.PlaySound("Favor");
	}

	private void Ban()
	{
		sr_icon_banned.gameObject.SetActive(value: true);
		CatacombsManager.I.TryBanRune(currentConfig);
		tm_action.text = "";
		stage = 2;
		actionsParent.SetActive(value: false);
		tm_result.gameObject.SetActive(value: true);
		tm_result.text = R.TranslationFromKey("BANNED");
		sr_icon.gameObject.SetActive(value: false);
		SoundManager.PlaySound("Ban");
	}

	public void EmitBanSound()
	{
		if (stage == 1)
		{
			SoundManager.PlaySound("Erase");
		}
	}

	public void EmitDrawSound()
	{
		if (stage == 1)
		{
			SoundManager.PlaySound("Draw_Fast");
		}
	}
}
