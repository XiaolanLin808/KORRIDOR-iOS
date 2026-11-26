using UnityEngine;

public class OpponentJumping : MonoBehaviour
{
	public float jumpingDelay;

	public float jumpingDuration;

	public AnimationCurve jumpingCurve;

	public float untargetableHeight;

	public float minDistance;

	public float maxDistance;

	private float t;

	private float jumpT;

	private OpponentBehavior behavior;

	private void Awake()
	{
		behavior = GetComponent<OpponentBehavior>();
	}

	private void Update()
	{
		if (MainManager.I.gameState == GameState.pause)
		{
			return;
		}
		if (jumpT > 0f)
		{
			JumpUpdate();
		}
		else if (!(base.transform.position.z > maxDistance) && !(base.transform.position.z < minDistance) && MainManager.I.gameState == GameState.play)
		{
			t += Time.deltaTime;
			if (t >= jumpingDelay)
			{
				t = 0f;
				jumpT = jumpingDuration;
			}
			behavior.untargetable = false;
		}
	}

	private void JumpUpdate()
	{
		float num = jumpingCurve.Evaluate(jumpT / jumpingDuration);
		behavior.untargetable = num >= untargetableHeight;
		base.transform.position = new Vector3(base.transform.position.x, num, base.transform.position.z);
		jumpT -= Time.deltaTime;
	}
}
