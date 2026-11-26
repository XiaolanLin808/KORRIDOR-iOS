using DG.Tweening;
using UnityEngine;

public class Bloodbat : MonoBehaviour
{
	private OpponentBehavior opponent;

	[SerializeField]
	private AnimationCurve flyYCurve;

	public float heal;

	[SerializeField]
	private Transform batTransform;

	[SerializeField]
	private GameObject flyingParent;

	[SerializeField]
	private GameObject feedingParent;

	private float delay;

	private float biteT;

	private bool comingBack;

	public void SetOpponent(OpponentBehavior _opponent)
	{
		opponent = _opponent;
		opponent.hasBloodBat = true;
		biteT = 0f;
		heal = 0f;
		comingBack = false;
		batTransform.gameObject.SetActive(value: true);
		batTransform.parent = opponent.transform;
		batTransform.DOLocalMove(Vector3.zero, 0.3f);
		batTransform.localScale = Vector3.one * 0.3f;
		batTransform.DOScale(1f, 0.33f);
		delay = 0.33f;
		flyingParent.SetActive(value: true);
		feedingParent.SetActive(value: false);
	}

	public void BiteUpdate()
	{
		if (comingBack)
		{
			return;
		}
		if (opponent == null)
		{
			ComeBack();
			return;
		}
		if (opponent.dead)
		{
			ComeBack();
			return;
		}
		if (delay > 0f)
		{
			delay -= Time.deltaTime;
			flyingParent.transform.localPosition = new Vector3(0f, flyYCurve.Evaluate(1f - delay * 3f), 0f);
			return;
		}
		if (!feedingParent.activeInHierarchy)
		{
			flyingParent.SetActive(value: false);
			feedingParent.SetActive(value: true);
		}
		biteT += Time.deltaTime;
		if (biteT > 0.33f)
		{
			biteT -= 0.33f;
			float num = (float)(Player.BloodbatDamage() * (Data.saveFile.currentGameSave.currentStage + 1)) * Player.DamageMultiplier();
			opponent.HandleNonBulletDamage(DamageType.bloodbat, num);
			heal += num;
		}
	}

	public void ComeBack()
	{
		flyingParent.SetActive(value: true);
		feedingParent.SetActive(value: false);
		comingBack = true;
		batTransform.parent = PlayerMovement.I.transform;
		if (opponent != null)
		{
			opponent.hasBloodBat = false;
		}
		batTransform.DOLocalMove(Vector3.zero, 0.3f);
		batTransform.DOScale(0.3f, 0.33f).OnComplete(() =>
		{
			batTransform.gameObject.SetActive(value: false);
			PlayerEffects.I.PoolBat(this);
		});
	}
}
