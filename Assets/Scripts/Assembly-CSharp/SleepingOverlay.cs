using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SleepingOverlay : MonoBehaviour
{
	[SerializeField]
	private GameObject parent;

	[SerializeField]
	private Image image_black;

	[SerializeField]
	private RectTransform rt_upperlid;

	[SerializeField]
	private RectTransform rt_lowerlid;

	[SerializeField]
	private float maxHeight;

	[SerializeField]
	private float minHeight;

	private bool opening;

	private void Update()
	{
		if (MainManager.I.gameState == GameState.defeat)
		{
			return;
		}
		if (!MainManager.I.IsFinalBossSecondPhase())
		{
			if (image_black.color.a > 0f && !opening)
			{
				opening = true;
				image_black.DOFade(0f, 0.5f);
				rt_upperlid.DOAnchorPosY(maxHeight, 0.5f);
				rt_lowerlid.DOAnchorPosY(0f - maxHeight, 0.5f);
			}
			else if (parent.activeInHierarchy)
			{
				opening = false;
				parent.SetActive(value: false);
			}
			return;
		}
		parent.SetActive(value: true);
		float num = PlayerMovement.I.pendulumSlow / 50f;
		if (num > 1f)
		{
			num = 1f;
		}
		image_black.color = new Color(1f, 1f, 1f, num);
		rt_upperlid.anchoredPosition = new Vector2(0f, maxHeight - (maxHeight - minHeight) * num);
		rt_lowerlid.anchoredPosition = new Vector2(0f, 0f - maxHeight + (maxHeight - minHeight) * num);
		if (num >= 1f)
		{
			if (MainManager.I.bossKillCount <= 0)
			{
				Analytics.SetLastNameThatDamagedPlayer(R.TranslationFromKey("Sloth"));
				Player.Die();
			}
			else
			{
				MainManager.I.currentBoss.Die();
			}
		}
	}
}
