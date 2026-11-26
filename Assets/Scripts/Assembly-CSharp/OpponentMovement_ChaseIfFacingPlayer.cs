using UnityEngine;

public class OpponentMovement_ChaseIfFacingPlayer : OpponentMovement
{
	[SerializeField]
	private float range;

	public override void MoveUpdate()
	{
		charging = (Player.epiphanyT > 0f && (behavior.segmentID == 11 || behavior.segmentID == 22)) || MainManager.I.bossT > 0f;
		if (base.transform.position.z < 25f && Mathf.Abs(base.transform.position.x - PlayerMovement.I.transform.position.x) < range && !MainManager.I.altarRaised)
		{
			charging = true;
		}
		float num = (charging ? (1f + chargeMultiplierBonus) : 1f);
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * num);
		base.transform.localPosition += lastMove;
	}
}
