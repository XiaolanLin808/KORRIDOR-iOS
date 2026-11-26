using UnityEngine;

public class OpponentAnimation : MonoBehaviour
{
	[HideInInspector]
	public OpponentBehavior behavior;

	public Transform scaleParent;

	public Animator anim;

	public float animationDelay;

	public float mixamoBlend;

	[SerializeField]
	private bool cannotFlip;

	private bool flipped;

	public bool flipChargeDance;

	private bool rand;

	public virtual void Setup(OpponentBehavior _behavior)
	{
		behavior = _behavior;
		flipped = Random.Range(0, 2) == 0;
		float x = (flipped ? 1f : (-1f));
		if (_behavior.incrementID >= 0 && (_behavior.segmentID == 11 || _behavior.segmentID == 22))
		{
			x = 1f;
		}
		if (behavior.pool.config.type == OpponentType.boss)
		{
			x = 1f;
		}
		if (Player.epiphanyT > 0f)
		{
			x = 1f;
		}
		if (cannotFlip)
		{
			x = 1f;
		}
		scaleParent.transform.localScale = new Vector3(x, 1f, 1f);
		rand = true;
		if (anim != null)
		{
			SetAnimSpeed(1f);
		}
		if (!(anim == null) && mixamoBlend > 0f)
		{
			anim.SetFloat("MixamoBlend", mixamoBlend);
		}
	}

	public void AnimationUpdate()
	{
		if (!anim)
		{
			return;
		}
		if (MainManager.I.gameState == GameState.pause)
		{
			SetAnimSpeed(0f);
			return;
		}
		if (rand && anim.recorderMode == AnimatorRecorderMode.Playback)
		{
			rand = false;
			anim.playbackTime = Random.Range(0f, 0.45f);
		}
		SetAnimSpeed(Player.Acceleration());
	}

	public void SetAnimSpeed(float speed)
	{
		if (anim != null)
		{
			anim.speed = speed;
		}
	}

	public void ChargeAnimation()
	{
		if ((bool)anim)
		{
			anim.SetBool("charging", value: true);
		}
	}

	public void StopChargeAnimation()
	{
		if ((bool)anim)
		{
			anim.SetBool("charging", value: false);
		}
	}

	public void HitReact(int direction)
	{
		anim.SetFloat("HitBlend", (float)Random.Range(0, 6) * 0.2f);
		if (flipped)
		{
			switch (direction)
			{
			case 0:
				anim.SetTrigger("hitLeft");
				break;
			case 1:
				anim.SetTrigger("hitFront");
				break;
			case 2:
				anim.SetTrigger("hitRight");
				break;
			}
		}
		else
		{
			switch (direction)
			{
			case 2:
				anim.SetTrigger("hitLeft");
				break;
			case 1:
				anim.SetTrigger("hitFront");
				break;
			case 0:
				anim.SetTrigger("hitRight");
				break;
			}
		}
	}

	public void ChargeDance()
	{
		if (behavior.segmentID == 11 || behavior.segmentID == 22)
		{
			scaleParent.transform.localScale = new Vector3(1f, 1f, 1f);
			anim.SetFloat("DanceBlend", flipChargeDance ? 0f : 1f);
			anim.SetTrigger("chargeDance");
		}
	}

	public virtual void Dance()
	{
		if (!(anim == null))
		{
			float value = 0f;
			switch (Data.saveFile.currentGameSave.currentLevel)
			{
			case 1:
				value = 0.5f;
				break;
			case 2:
			case 4:
				value = 1f;
				break;
			case 5:
				value = ((MainManager.I.currentSegment > 21) ? 0f : 1f);
				break;
			}
			anim.SetFloat("LevelDanceBlend", value);
			anim.SetTrigger("dance");
		}
	}

	public void DanceUp()
	{
		if (!(anim == null))
		{
			anim.SetTrigger("danceUp");
		}
	}

	public void Summon()
	{
		if (!(anim == null))
		{
			anim.SetTrigger("summon");
		}
	}
}
