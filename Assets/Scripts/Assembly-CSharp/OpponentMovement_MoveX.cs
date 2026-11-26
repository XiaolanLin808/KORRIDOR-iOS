using UnityEngine;

public class OpponentMovement_MoveX : OpponentMovement
{
	public float speed;

	public override void MoveUpdate()
	{
		if (MainManager.I.gameState != GameState.cinematic)
		{
			base.transform.position += new Vector3(speed * Time.deltaTime, 0f, 0f);
			if (base.transform.position.x > 0f)
			{
				MainManager.I.closingWallBound = base.transform.position.x - 4.5f;
			}
			if (MainManager.I.gameState == GameState.win)
			{
				MainManager.I.closingWallBound = 0f;
				behavior.Die();
			}
		}
	}
}
