using DG.Tweening;
using UnityEngine;

public class OpponentMovement : MonoBehaviour
{
	[HideInInspector]
	public OpponentBehavior behavior;

	public float chargeDistance;

	public float chargeMultiplierBonus;

	public bool dontResetCharge;

	public bool dontChangeChargeForBoss;

	public bool biled;

	public bool oiled;

	private float baseChargeBonus;

	private float baseChargeDistance;

	public float preachBonus;

	public bool chargeAnim;

	public bool chargeAnimation;

	public bool dashing;

	public bool charging;

	public bool ignoreBile;

	private bool oilDisplayed;

	public Vector3 lastMove;

	private void Awake()
	{
		baseChargeBonus = chargeMultiplierBonus;
		baseChargeDistance = chargeDistance;
	}

	public virtual void Setup(OpponentBehavior _behavior)
	{
		behavior = _behavior;
		chargeAnim = false;
		biled = false;
		oiled = false;
		oilDisplayed = false;
		preachBonus = 0f;
		if (!dontResetCharge)
		{
			chargeDistance = 0f;
			chargeMultiplierBonus = 0f;
		}
		else
		{
			chargeDistance = baseChargeDistance;
			chargeMultiplierBonus = baseChargeBonus;
		}
	}

	public virtual void MoveUpdate()
	{
		charging = base.transform.position.z < chargeDistance && (behavior.segmentID == MainManager.I.currentSegment || Player.epiphanyT > 0f || MainManager.I.bossT > 0f);
		if (chargeAnimation && !chargeAnim && charging)
		{
			chargeAnim = true;
			behavior.animation.ChargeAnimation();
		}
		else if (chargeAnimation && chargeAnim && !charging)
		{
			chargeAnim = false;
			behavior.animation.StopChargeAnimation();
		}
		float num = (charging ? (1f + chargeMultiplierBonus) : 1f);
		if (biled)
		{
			num *= Player.BloodbileSlowMultiplier();
		}
		if (oiled)
		{
			num *= 0.5f;
			if (!oilDisplayed)
			{
				behavior.persistentEffects.Add(FXManager.PlayParentedFX("PersistentEffect_Oil", base.transform.position, base.transform) as FX_PersistentEffect);
				oilDisplayed = true;
			}
		}
		if (preachBonus > 0f)
		{
			num *= 1f + preachBonus;
		}
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * num);
		base.transform.localPosition += lastMove;
	}

	public void SetBack()
	{
		lastMove = new Vector3(0f, 0f, MainManager.I.ScrollSpeed());
		base.transform.localPosition += lastMove;
	}

	public virtual void BoundUpdate()
	{
		if (base.transform.position.z < -5f)
		{
			behavior.TryRemoveFromActiveOpponentsList();
			behavior.Despawn();
			behavior.SendBoundAnalytics();
		}
	}

	public void LateralDash(float target, float speed = 0.5f)
	{
		if (target > 8f)
		{
			Debug.Log("Dashing out of proportion");
		}
		if (!dashing)
		{
			dashing = true;
			base.transform.DOLocalMoveX(target, speed).OnComplete(() =>
			{
				dashing = false;
			});
		}
	}

	public void ForwardDash(float target, float speed = 0.5f)
	{
		if (!dashing)
		{
			dashing = true;
			base.transform.DOLocalMoveZ(target, speed).OnComplete(() =>
			{
				dashing = false;
			});
		}
	}

	public void Bile()
	{
		if (!biled && !ignoreBile)
		{
			biled = true;
		}
	}

	public void Oil()
	{
		if (!oiled)
		{
			oiled = true;
		}
	}
}
