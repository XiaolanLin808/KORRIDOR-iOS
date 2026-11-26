using DG.Tweening;
using UnityEngine;

public class OpponentBehavior_Gargoyle : OpponentBehavior
{
	private int stage;

	[SerializeField]
	private float landingPos;

	[SerializeField]
	private float attackPos;

	[SerializeField]
	private Animator animator_bat;

	[SerializeField]
	private BoxCollider collider;

	public override void Setup()
	{
		base.Setup();
		stage = 0;
	}

	public override void BehaviorUpdate()
	{
		base.BehaviorUpdate();
		GargoyleUpdate();
	}

	public override void Die()
	{
		if (stage < 2)
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.gargoyleBeforeWing);
		}
		base.Die();
	}

	private void GargoyleUpdate()
	{
		switch (stage)
		{
		case 0:
			animator_bat.transform.localPosition = new Vector3(0f, 2.5f, 0f);
			untargetable = true;
			animator_bat.SetBool("ground", value: false);
			if (base.transform.position.z < landingPos)
			{
				animator_bat.transform.DOLocalMoveY(0f, 0.5f);
				stage = 1;
			}
			break;
		case 1:
			animator_bat.SetBool("ground", value: true);
			untargetable = false;
			collider.size = new Vector3(1.2f, 1.8f, 1f);
			bulletRange_width = 0.5f * (float)CurrentSize() * R.SpawnSlotSize() + 0.1f;
			if (base.transform.position.z < attackPos)
			{
				SoundManager.PlaySoundAtPosition("GargoyleHug", base.transform.position);
				animator_bat.SetTrigger("attack");
				collider.size = new Vector3(2.1f, 1.8f, 1f);
				stage = 2;
				bulletRange_width = 0.5f * (float)CurrentSize() * R.SpawnSlotSize() + 0.1f;
			}
			break;
		}
	}

	public override int CurrentSize()
	{
		if (stage == 2)
		{
			return 3;
		}
		return base.CurrentSize();
	}
}
