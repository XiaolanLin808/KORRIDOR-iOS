using DG.Tweening;
using UnityEngine;

public class BossSpawnerDoor : MonoBehaviour
{
	public bool open;

	[SerializeField]
	private float raisingSpeed;

	[SerializeField]
	private float openingSpeed;

	[SerializeField]
	private float closingSpeed;

	[SerializeField]
	private float loweringSpeed;

	[SerializeField]
	private float lowHeight;

	[SerializeField]
	private Transform doorParent;

	[SerializeField]
	private Transform hinge;

	[SerializeField]
	private float openRot;

	[SerializeField]
	private Transform portalParent;

	private float autoClosingT;

	private Tween tween;

	public void Open()
	{
		autoClosingT = 2f;
		if (!open)
		{
			tween.Kill();
			open = true;
			tween = doorParent.transform.DOLocalMoveY(0f, raisingSpeed);
			portalParent.DOScale(Vector3.one, raisingSpeed);
		}
	}

	public void Close()
	{
		if (open)
		{
			tween.Kill();
			open = false;
			tween = doorParent.transform.DOLocalMoveY(lowHeight, loweringSpeed);
			portalParent.DOScale(Vector3.zero, raisingSpeed);
		}
	}

	private void Update()
	{
		if (!(autoClosingT <= 0f))
		{
			autoClosingT -= Time.deltaTime;
			if (autoClosingT <= 0f)
			{
				Close();
			}
		}
	}
}
