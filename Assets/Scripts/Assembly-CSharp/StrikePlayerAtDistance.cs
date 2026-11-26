using UnityEngine;

public class StrikePlayerAtDistance : MonoBehaviour
{
	private bool struck;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private float strikeDistance;

	[SerializeField]
	private GameObject telegraph;

	[SerializeField]
	private float[] damagePerStage;

	private void OnEnable()
	{
		struck = false;
		telegraph.SetActive(value: true);
	}

	private void Update()
	{
		if (!(base.transform.position.z < 1f) && !struck && Vector3.Distance(base.transform.position, PlayerMovement.I.transform.position) < strikeDistance)
		{
			Strike();
		}
	}

	private void Strike()
	{
		animator.SetTrigger("fire");
		struck = true;
		Player.TakeDamage(damagePerStage[Data.saveFile.currentGameSave.currentStage], ignoreArmor: true);
		telegraph.SetActive(value: false);
	}
}
