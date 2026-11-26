using UnityEngine;

public class RewardDisplay : MonoBehaviour
{
	[SerializeField]
	private GameObject rewardParent;

	[SerializeField]
	private SpriteRenderer sr_itemIcon;

	[SerializeField]
	private SpriteRenderer sr_page;

	[SerializeField]
	private SpriteRenderer sr_page_high;

	[SerializeField]
	private SpriteRenderer sr_page_low;

	[SerializeField]
	private SpriteRenderer sr_header;

	[SerializeField]
	private SpriteRenderer sr_itemColor;

	[SerializeField]
	private SpriteRenderer sr_banPage;

	[SerializeField]
	private Animator animator;

	public void Display(Sprite sprite, int type, Color color)
	{
		sr_banPage.gameObject.SetActive(value: false);
		switch (type)
		{
		case 0:
			sr_itemColor.color = new Color(1f, 1f, 1f, 0f);
			sr_itemColor.gameObject.SetActive(value: false);
			sr_itemIcon.color = Color.white;
			sr_itemIcon.gameObject.SetActive(value: true);
			rewardParent.transform.localScale = Vector3.one * 1.4f;
			sr_itemIcon.sprite = sprite;
			sr_page.color = Color.white;
			sr_page.gameObject.SetActive(value: false);
			sr_page_high.gameObject.SetActive(value: false);
			sr_page_low.gameObject.SetActive(value: false);
			sr_header.gameObject.SetActive(value: false);
			sr_header.sprite = null;
			sr_header.color = new Color(0f, 0f, 0f, 0f);
			break;
		case 1:
			sr_itemColor.color = new Color(1f, 1f, 1f, 0f);
			sr_itemColor.gameObject.SetActive(value: false);
			sr_itemIcon.gameObject.SetActive(value: false);
			rewardParent.transform.localScale = Vector3.one;
			sr_itemIcon.color = new Color(1f, 1f, 1f, 0f);
			sr_itemIcon.sprite = null;
			sr_page.color = Color.white;
			sr_page.gameObject.SetActive(value: true);
			sr_page_high.gameObject.SetActive(value: true);
			sr_page_low.gameObject.SetActive(value: true);
			sr_header.gameObject.SetActive(value: true);
			sr_header.color = new Color(1f, 1f, 1f, 1f);
			break;
		case 2:
			sr_itemColor.color = color;
			sr_itemIcon.color = Color.white;
			sr_itemIcon.gameObject.SetActive(value: true);
			rewardParent.transform.localScale = Vector3.one;
			sr_itemIcon.sprite = sprite;
			sr_page.color = Color.white;
			sr_page.gameObject.SetActive(value: true);
			sr_page_high.gameObject.SetActive(value: true);
			sr_page_low.gameObject.SetActive(value: true);
			sr_header.gameObject.SetActive(value: false);
			sr_header.sprite = null;
			sr_header.color = new Color(0f, 0f, 0f, 0f);
			break;
		case 3:
			sr_itemColor.color = new Color(1f, 1f, 1f, 0f);
			sr_itemColor.gameObject.SetActive(value: false);
			sr_itemIcon.gameObject.SetActive(value: false);
			rewardParent.transform.localScale = Vector3.one;
			sr_page.color = Color.white;
			sr_page.gameObject.SetActive(value: false);
			sr_page_high.gameObject.SetActive(value: false);
			sr_page_low.gameObject.SetActive(value: false);
			sr_banPage.gameObject.SetActive(value: true);
			sr_header.gameObject.SetActive(value: false);
			break;
		}
	}

	public void DisplayAnimation()
	{
		animator.SetTrigger("display");
	}

	public void TakeAnimation()
	{
		animator.SetTrigger("take");
	}
}
