using UnityEngine;

public class SlothPendulum : MonoBehaviour
{
	[SerializeField]
	private float factor;

	[SerializeField]
	private float minDist;

	private AudioSource source;

	private void Awake()
	{
		source = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (!MainManager.I.IsFinalBossSecondPhase())
		{
			PlayerMovement.I.pendulumSlow = 0f;
			source.volume = 0f;
			return;
		}
		float num = Mathf.Abs(base.transform.position.x - PlayerMovement.I.transform.position.x);
		if (!(num > minDist))
		{
			float num2 = minDist - num;
			num2 *= factor;
			PlayerMovement.I.pendulumSlow += num2 * Time.deltaTime;
			source.volume = PlayerMovement.I.pendulumSlow * 0.02f;
		}
	}
}
