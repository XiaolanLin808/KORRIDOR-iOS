using UnityEngine;

public class OpponentMovement_ChargeWhenDamaged : OpponentMovement
{
	[SerializeField]
	private float[] gainedHPPerStage;

	[SerializeField]
	private float forcedChargeDistance;

	private float baseMaxHP;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		baseMaxHP = behavior.health.maxHp;
	}

	public override void MoveUpdate()
	{
		if ((charging = behavior.segmentID == MainManager.I.currentSegment || (Player.epiphanyT > 0f && (behavior.segmentID == 11 || behavior.segmentID == 22)) || MainManager.I.bossT > 0f) && behavior.health.maxHp == behavior.health.hp)
		{
			charging = false;
		}
		if (base.transform.position.z < forcedChargeDistance)
		{
			charging = true;
		}
		float num = (charging ? (1f + chargeMultiplierBonus) : 1f);
		lastMove = new Vector3(0f, 0f, (0f - MainManager.I.ScrollSpeed()) * num);
		base.transform.localPosition += lastMove;
		float num2 = behavior.health.hp / baseMaxHP * 0.5f;
		behavior.animation.scaleParent.transform.localScale = Vector3.one * (0.5f + num2);
		behavior.animation.anim.SetBool("eating", charging);
		if (charging)
		{
			ExtraChargeEffects();
		}
	}

	public void ExtraChargeEffects()
	{
		for (int i = 0; i < OpponentsManager.I.validOpponentsForBullets.Count; i++)
		{
			OpponentBehavior opponentBehavior = OpponentsManager.I.validOpponentsForBullets[i];
			if (opponentBehavior.transform.position.z > base.transform.position.z - 2.25f && opponentBehavior.transform.position.z < base.transform.position.z && (opponentBehavior.slotID == behavior.slotID || opponentBehavior.slotID == behavior.slotID + 1))
			{
				behavior.health.maxHp += gainedHPPerStage[Data.saveFile.currentGameSave.currentStage];
				behavior.health.hp += gainedHPPerStage[Data.saveFile.currentGameSave.currentStage];
				behavior.health.displayedHP += gainedHPPerStage[Data.saveFile.currentGameSave.currentStage];
				SoundManager.PlaySoundAtPosition("GruntEat", base.transform.position);
				opponentBehavior.Die();
				baseMaxHP += 0.1f;
			}
		}
	}
}
