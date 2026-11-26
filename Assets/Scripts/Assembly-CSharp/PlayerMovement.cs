using DG.Tweening;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
	public static PlayerMovement I;

	public float moveDelta;

	[SerializeField]
	private float displacementSpeed_end;

	private float[] slotPoses;

	public float oil;

	public float stun;

	public float plagueSlow;

	public float blackHoleInfluence;

	public float pendulumSlow;

	private float oilGainedThisFrame;

	private float plagueGainedThisFrame;

	public float lastMove;

	private float lastPlague;

	private float lastOil;

	private void Awake()
	{
		I = this;
	}

	public void GainOil()
	{
		if (!(oilGainedThisFrame >= Time.fixedDeltaTime))
		{
			oil += Time.fixedDeltaTime;
			oilGainedThisFrame += Time.fixedDeltaTime;
		}
	}

	public void GainPlague()
	{
		if (!(plagueGainedThisFrame >= Time.fixedDeltaTime))
		{
			plagueSlow += Time.fixedDeltaTime;
			plagueGainedThisFrame += Time.fixedDeltaTime;
		}
	}

	public void Setup()
	{
		slotPoses = new float[6];
		for (int i = 0; i < 6; i++)
		{
			slotPoses[i] = (0f - R.SpawnSlotSize()) * 6f / 2f + (float)i * R.SpawnSlotSize();
		}
	}

	public void ControlUpdate()
	{
		moveDelta = 0f;
		if (In.LeftHeld())
		{
			moveDelta--;
		}
		if (In.RightHeld())
		{
			moveDelta++;
		}
		if (pendulumSlow > 0f)
		{
			pendulumSlow -= Time.deltaTime * 5f;
		}
		if (moveDelta == 0f && Data.saveFile.controlMode == ControlMode.mouse && Mathf.Abs(MouseControl.I.targetPos.x - base.transform.position.x) > 0.1f)
		{
			if (base.transform.position.x < MouseControl.I.targetPos.x)
			{
				moveDelta++;
			}
			else if (base.transform.position.x > MouseControl.I.targetPos.x)
			{
				moveDelta--;
			}
		}
	}

	public int CurrentWeaponSlot()
	{
		float num = base.transform.position.x - 0.05f;
		int result = 0;
		for (int i = 0; i < slotPoses.Length; i++)
		{
			if (num > slotPoses[i])
			{
				result = i;
				continue;
			}
			return result;
		}
		return result;
	}

	public int CurrentSlot()
	{
		float x = base.transform.position.x;
		int result = 0;
		for (int i = 0; i < slotPoses.Length; i++)
		{
			if (x > slotPoses[i])
			{
				result = i;
				continue;
			}
			return result;
		}
		return result;
	}

	public void ResetEffects()
	{
		oil = 0f;
		stun = 0f;
		plagueSlow = 0f;
	}

	public void MoveUpdate()
	{
		float num = (((oil > 0f || lastOil > 0f) && !Player.CantBeStunnedOrSlowed()) ? 0.3f : 1f);
		float num2 = ((stun > 0f && !Player.CantBeStunnedOrSlowed()) ? 0.1f : 1f);
		if (stun > 0f)
		{
			stun -= Time.deltaTime;
		}
		if (stun < 0f)
		{
			stun = 0f;
		}
		float num3 = (((plagueSlow > 0f || lastPlague > 0f) && !Player.CantBeStunnedOrSlowed()) ? 0.6f : 1f);
		if (pendulumSlow > 0f)
		{
			num3 = 1f - pendulumSlow * 0.01f;
			if (num3 < 0.05f)
			{
				num3 = 0.05f;
			}
		}
		Vector3 vector = new Vector3(moveDelta * Time.deltaTime * Player.Speed() * num * num2 * num3, 0f, 0f);
		if (blackHoleInfluence != 0f)
		{
			vector.x += blackHoleInfluence;
			blackHoleInfluence = 0f;
		}
		Vector3 position = base.transform.position;
		position += vector;
		if (position.x > R.gs.boundsWidth)
		{
			position.x = R.gs.boundsWidth;
		}
		else if (position.x < 0f - R.gs.boundsWidth)
		{
			position.x = 0f - R.gs.boundsWidth;
		}
		if (MainManager.I.closingWallBound > 0f)
		{
			if (position.x > MainManager.I.closingWallBound)
			{
				position.x = MainManager.I.closingWallBound;
			}
			else if (position.x < 0f - MainManager.I.closingWallBound)
			{
				position.x = 0f - MainManager.I.closingWallBound;
			}
		}
		lastMove = position.x - base.transform.position.x;
		base.transform.position = position;
	}

	public void DisplaceToEnd()
	{
		base.transform.DOMoveX(0f, displacementSpeed_end);
	}

	public void SlowUpdate()
	{
		if (oil > 0f)
		{
			oil -= Time.fixedDeltaTime;
		}
		if (oil < 0f)
		{
			oil = 0f;
		}
		if (plagueSlow > 0f)
		{
			plagueSlow -= Time.fixedDeltaTime;
		}
		if (plagueSlow < 0f)
		{
			plagueSlow = 0f;
		}
		lastPlague = plagueGainedThisFrame;
		lastOil = oilGainedThisFrame;
		plagueGainedThisFrame = 0f;
		oilGainedThisFrame = 0f;
	}
}
