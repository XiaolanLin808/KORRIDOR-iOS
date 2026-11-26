using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RevealedContent : MonoBehaviour
{
	[SerializeField]
	private Image image_zone;

	public TextMeshProUGUI tm_revealed;

	[SerializeField]
	private Image image_revealed;

	[SerializeField]
	private Image image_dirt;

	[SerializeField]
	private TextMeshProUGUI tm_clickToWrite;

	public TextMeshProUGUI tm_signature;

	public int stage;

	private Tween imageTween;

	public void Reveal()
	{
		stage = 2;
		image_zone.DOFade(0f, 0.5f);
		image_dirt.DOFade(0f, 0.5f);
		((Graphic)tm_clickToWrite).DOFade(0f, 0.15f);
		if ((bool)image_revealed)
		{
			imageTween = image_revealed.DOFillAmount(1f, 1.5f);
			SoundManager.PlaySound("Draw");
			CursorUI.I.Write();
		}
		else
		{
			TextTyper.I.TypeText(tm_revealed);
			SoundManager.PlaySound("Write");
			CursorUI.I.Write();
		}
	}

	public void SetSprite(Sprite sprite)
	{
		if ((bool)image_revealed)
		{
			image_revealed.sprite = sprite;
			image_revealed.rectTransform.sizeDelta = sprite.rect.size * 0.36f;
			image_dirt.rectTransform.sizeDelta = sprite.rect.size * 0.36f;
			image_zone.rectTransform.sizeDelta = sprite.rect.size * 0.36f;
		}
	}

	public void SetHidden()
	{
		imageTween.Kill();
		stage = 0;
		if ((bool)image_revealed)
		{
			image_revealed.fillAmount = 0f;
		}
		else
		{
			tm_revealed.maxVisibleCharacters = 0;
		}
		image_dirt.color = new Color(image_dirt.color.r, image_dirt.color.g, image_dirt.color.b, 1f);
		image_zone.color = new Color(image_zone.color.r, image_zone.color.g, image_zone.color.b, 0f);
		tm_clickToWrite.color = new Color(tm_clickToWrite.color.r, tm_clickToWrite.color.g, tm_clickToWrite.color.b, 0f);
		if ((bool)tm_signature)
		{
			tm_signature.gameObject.SetActive(value: false);
		}
	}

	public void SetAvailable()
	{
		stage = 1;
		imageTween.Kill();
		image_dirt.color = new Color(image_dirt.color.r, image_dirt.color.g, image_dirt.color.b, 1f);
		if ((bool)image_revealed)
		{
			image_revealed.fillAmount = 0f;
		}
		else
		{
			tm_revealed.maxVisibleCharacters = 0;
		}
		if ((bool)tm_signature)
		{
			tm_signature.gameObject.SetActive(value: false);
		}
	}

	public void SetRevealed()
	{
		imageTween.Kill();
		stage = 2;
		image_dirt.color = new Color(image_dirt.color.r, image_dirt.color.g, image_dirt.color.b, 0f);
		image_zone.color = new Color(image_zone.color.r, image_zone.color.g, image_zone.color.b, 0f);
		tm_clickToWrite.color = new Color(tm_clickToWrite.color.r, tm_clickToWrite.color.g, tm_clickToWrite.color.b, 0f);
		if ((bool)image_revealed)
		{
			image_revealed.fillAmount = 1f;
		}
		else
		{
			tm_revealed.maxVisibleCharacters = tm_revealed.text.Length;
		}
		if ((bool)tm_signature)
		{
			tm_signature.gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (stage == 1)
		{
			image_zone.color = new Color(image_zone.color.r, image_zone.color.g, image_zone.color.b, 0.1f + Mathf.PingPong(Time.time, 1f) * 0.6f);
			tm_clickToWrite.color = new Color(tm_clickToWrite.color.r, tm_clickToWrite.color.g, tm_clickToWrite.color.b, Mathf.PingPong(Time.time, 1f) * 0.4f);
		}
	}

	public void Click()
	{
		if (stage == 1)
		{
			Reveal();
		}
		else if (stage == 2)
		{
			if ((bool)image_revealed)
			{
				image_revealed.fillAmount = 1f;
			}
			else
			{
				tm_revealed.maxVisibleCharacters = tm_revealed.text.Length;
			}
		}
	}

	public void StartHovering()
	{
		if (stage != 1)
		{
			if (stage == 2 && (bool)tm_signature)
			{
				tm_signature.gameObject.SetActive(value: true);
				TextTyper.I.TypeText(tm_signature);
			}
		}
		else
		{
			CursorUI.I.StartHoveringWriteElement();
		}
	}

	public void StopHovering()
	{
		if ((bool)tm_signature)
		{
			tm_signature.gameObject.SetActive(value: false);
		}
		CursorUI.I.StopHovering();
	}
}
