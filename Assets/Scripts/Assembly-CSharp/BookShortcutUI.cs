using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BookShortcutUI : MonoBehaviour
{
	[SerializeField]
	private Image image_outline;

	public Image image_color;

	public TextMeshProUGUI tm_level;

	public RectTransform rt;

	public int pageCount;

	public int levelID;

	[SerializeField]
	private GameObject newHighlightParent;

	private Vector2 basePos;

	private void Awake()
	{
		image_outline.color = new Color(1f, 1f, 1f, 0f);
	}

	public void SetBasePos()
	{
		basePos = rt.anchoredPosition;
	}

	public void Click()
	{
		BookManagerUI.I.ClickShortcut(pageCount);
	}

	public void Select()
	{
		image_outline.DOFade(1f, 0f);
		rt.SetParent(null);
		rt.SetParent(BookManagerUI.I.shortcutParent);
		rt.anchoredPosition = basePos;
	}

	public void Unselect(float duration)
	{
		image_outline.DOFade(0f, 0f);
		rt.anchoredPosition = basePos;
	}

	public void SetNew()
	{
		newHighlightParent.SetActive(value: true);
	}

	public void RemoveNew()
	{
		newHighlightParent.SetActive(value: false);
	}
}
