using System;
using UnityEngine;

[Serializable]
public struct BulletProjectedPositionData
{
	public float yEuler;

	public Vector2 projectedPosition;

	public BulletProjectedPositionData(float _x, float _y)
	{
		yEuler = _y;
		float num = _y + 90f;
		if (num > 360f)
		{
			num -= 360f;
		}
		float f = num * (MathF.PI / 180f);
		projectedPosition = new Vector2(0f - Mathf.Cos(f), Mathf.Sin(f));
	}
}
