using System;
using UnityEngine;

[Serializable]
public class BulletTrajectory
{
	public Vector2 origin;

	public bool fromSide;

	public Vector2 projectedPos;

	public float size;

	public float timer;

	public bool active;

	public BulletTrajectory(Vector2 _origin, bool _side, Vector2 _proj, float _size)
	{
		origin = _origin;
		fromSide = _side;
		projectedPos = _proj;
		size = _size;
		timer = 0.3f;
	}

	public bool RoughlyEquals(BulletTrajectory trajectory)
	{
		if (trajectory.fromSide != fromSide)
		{
			return false;
		}
		if (trajectory.size != size)
		{
			return false;
		}
		if (trajectory.origin.x - 0.1f > origin.x || trajectory.origin.x + 0.1f < origin.x)
		{
			return false;
		}
		if (trajectory.origin.y - 0.1f > origin.y || trajectory.origin.y + 0.1f < origin.y)
		{
			return false;
		}
		if (fromSide)
		{
			if (trajectory.projectedPos.x - 0.1f > projectedPos.x || trajectory.projectedPos.x + 0.1f < projectedPos.x)
			{
				return false;
			}
			if (trajectory.projectedPos.y - 0.1f > projectedPos.y || trajectory.projectedPos.y + 0.1f < projectedPos.y)
			{
				return false;
			}
		}
		return true;
	}

	public bool RoughlyEquals(Vector2 _origin, bool _side, Vector2 _proj, float _size)
	{
		if (_side != fromSide)
		{
			return false;
		}
		if (_size != size)
		{
			return false;
		}
		if (_origin.x - 0.1f > origin.x || _origin.x + 0.1f < origin.x)
		{
			return false;
		}
		if (_origin.y - 0.1f > origin.y || _origin.y + 0.1f < origin.y)
		{
			return false;
		}
		if (fromSide)
		{
			if (_proj.x - 0.1f > projectedPos.x || _proj.x + 0.1f < projectedPos.x)
			{
				return false;
			}
			if (_proj.y - 0.1f > projectedPos.y || _proj.y + 0.1f < projectedPos.y)
			{
				return false;
			}
		}
		return true;
	}
}
