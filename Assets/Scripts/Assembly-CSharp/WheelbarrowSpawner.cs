using UnityEngine;

public class WheelbarrowSpawner : MonoBehaviour
{
	[SerializeField]
	private float delay;

	[SerializeField]
	private OpponentConfig spawnedConfig;

	[SerializeField]
	private Vector3 spawnOffset;

	private int slot1;

	private int slot2;

	[SerializeField]
	private Animator anim;

	private bool triggerAnim;

	private float t;

	private void OnEnable()
	{
		anim.SetTrigger("fall");
	}

	private void Update()
	{
		if (MainManager.I.gameState == GameState.pause)
		{
			return;
		}
		if (base.transform.position.x < -2f)
		{
			slot1 = 0;
			slot2 = 1;
		}
		else if (base.transform.position.x > 2f)
		{
			slot1 = 4;
			slot2 = 5;
		}
		else if (base.transform.position.x < -1f)
		{
			slot1 = 1;
			slot2 = 2;
		}
		else if (base.transform.position.x > 1f)
		{
			slot1 = 3;
			slot2 = 4;
		}
		else
		{
			slot1 = 2;
			slot2 = 3;
		}
		t -= Time.deltaTime;
		if (t <= 0f)
		{
			t += delay;
			int slot = ((Random.Range(0, 2) == 0) ? slot1 : slot2);
			Vector3 vector = base.transform.position + spawnOffset;
			Vector2 vector2 = new Vector2((0f - R.SpawnSlotSize()) / 4f, (0f - R.SpawnSlotSize()) / 4f);
			if (Random.Range(0, 3) == 0)
			{
				OpponentsManager.I.SpawnOpponent(spawnedConfig, R.SpawnSlotXPos(slot) + vector2.x, vector.z + vector2.y, MainManager.I.currentSegment, 0f, 0, slot, insert: true);
			}
			vector2.x = R.SpawnSlotSize() / 4f;
			if (Random.Range(0, 3) == 0)
			{
				OpponentsManager.I.SpawnOpponent(spawnedConfig, R.SpawnSlotXPos(slot) + vector2.x, vector.z + vector2.y, MainManager.I.currentSegment, 0f, 0, slot, insert: true);
			}
			vector2.y = R.SpawnSlotSize() / 4f;
			if (Random.Range(0, 3) == 0)
			{
				OpponentsManager.I.SpawnOpponent(spawnedConfig, R.SpawnSlotXPos(slot) + vector2.x, vector.z + vector2.y, MainManager.I.currentSegment, 0f, 0, slot, insert: true);
			}
			vector2.x = (0f - R.SpawnSlotSize()) / 4f;
			if (Random.Range(0, 3) == 0)
			{
				OpponentsManager.I.SpawnOpponent(spawnedConfig, R.SpawnSlotXPos(slot) + vector2.x, vector.z + vector2.y, MainManager.I.currentSegment, 0f, 0, slot, insert: true);
			}
		}
	}
}
