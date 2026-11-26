using System;

[Serializable]
public class TrajectoryOpponentGroup
{
	public BulletTrajectory trajectory;

	public int[] opponentIDs;

	public bool unlimited;

	public TrajectoryOpponentGroup(BulletTrajectory _trajectory, int[] _ids, bool _unlimited)
	{
		trajectory = _trajectory;
		opponentIDs = new int[_ids.Length];
		for (int i = 0; i < _ids.Length; i++)
		{
			opponentIDs[i] = _ids[i];
		}
		unlimited = _unlimited;
	}
}
