using UnityEngine;

public class OpponentHealth_Sick : OpponentHealth
{
	private float lossT;

	[SerializeField]
	private float[] lossPerStage;

	[SerializeField]
	private float lossRate;

	[SerializeField]
	private Transform scaledParent;

	private int c;

	public override void Setup(OpponentBehavior _behavior)
	{
		base.Setup(_behavior);
		c = Mathf.RoundToInt(maxHp / lossPerStage[Data.saveFile.currentGameSave.currentStage]);
		c += 8;
		scaledParent.transform.localScale = Vector3.one * ((float)c * 0.06f);
		behavior.movement.chargeMultiplierBonus = 0f;
	}

	public override void EffectUpdate()
	{
		base.EffectUpdate();
		behavior.movement.chargeDistance = 200f;
		if (!(base.transform.position.z > 30f))
		{
			lossT -= Time.deltaTime * ((Player.epiphanyT > 0f) ? 2f : 1f) * ((MainManager.I.bossT > 0f) ? 3f : 1f);
			if (lossT <= 0f)
			{
				lossT += lossRate;
				c--;
				behavior.movement.chargeMultiplierBonus += 0.075f;
				scaledParent.transform.localScale = Vector3.one * ((float)c * 0.06f);
				behavior.HandleNonBulletDamage(DamageType.plague, lossPerStage[Data.saveFile.currentGameSave.currentStage]);
			}
		}
	}
}
