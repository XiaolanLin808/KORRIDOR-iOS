using UnityEngine;

public class OpponentDieAfterDuration : MonoBehaviour
{
	private OpponentBehavior behavior;

	[SerializeField]
	private float duration;

	[SerializeField]
	private string fxOnDeath;

	[SerializeField]
	private Animator anim;

	private float t;

	private void Awake()
	{
		behavior = GetComponent<OpponentBehavior>();
		t = duration;
	}

	private void Update()
	{
		if (behavior.dead || !OpponentsManager.I.activeOpponents.Contains(behavior))
		{
			return;
		}
		if (MainManager.I.gameState == GameState.pause)
		{
			if (anim != null)
			{
				anim.speed = 0f;
			}
			return;
		}
		if (anim != null)
		{
			anim.speed = 1f;
		}
		t -= Time.deltaTime;
		if (t <= 0f)
		{
			if (fxOnDeath != "")
			{
				FXManager.PlayFX(fxOnDeath, base.transform.position);
			}
			behavior.Die();
			t = duration;
		}
	}
}
