using System;
using UnityEngine;

[Serializable]
public class FXConfig
{
	public string fxName;

	public GameObject fx;

	public int poolingAmount;

	public float duration;

	public int exclusiveLevel = -1;
}
