using System;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorStateDebug : MonoBehaviour
{
	[Serializable]
	public class StateEntry
	{
		public string StateName;

		public float Time;

		public int Layer;

		public string TransitionTo;

		public float TransitionProgress;

		public bool IsTransitioning;

		public string ClipName;

		public StateEntry(string stateName, int layer, string clipName)
		{
			StateName = stateName;
			Layer = layer;
			Time = UnityEngine.Time.time;
			IsTransitioning = false;
			ClipName = clipName;
		}

		public void UpdateTransition(string toState, float progress)
		{
			TransitionTo = toState;
			TransitionProgress = progress;
			IsTransitioning = true;
		}

		public void ClearTransition()
		{
			IsTransitioning = false;
			TransitionProgress = 1f;
		}
	}

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private int maxEntries = 5;

	[SerializeField]
	private float fadeDuration = 5f;

	[SerializeField]
	private List<string> filteredStates = new List<string>();

	[SerializeField]
	private Vector3 offset = new Vector3(1f, 2f, 0f);

	[SerializeField]
	private Gradient textGradient;

	[SerializeField]
	private bool showLayerName = true;

	[SerializeField]
	private bool showTimeStamp = true;

	[SerializeField]
	private bool showClipName = true;

	private List<StateEntry> history = new List<StateEntry>();

	private int[] lastStateHashes;

	private Dictionary<int, string> hashToName = new Dictionary<int, string>();

	private GUIStyle style = new GUIStyle();

	private void Start()
	{
	}

	private void Update()
	{
		if (!animator)
		{
			return;
		}
		for (int i = 0; i < animator.layerCount; i++)
		{
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
			bool transitioning = animator.IsInTransition(i);
			if (currentAnimatorStateInfo.fullPathHash != lastStateHashes[i])
			{
				lastStateHashes[i] = currentAnimatorStateInfo.fullPathHash;
				string stateName = GetStateName(i, currentAnimatorStateInfo);
				if (!filteredStates.Contains(stateName))
				{
					string clipName = "";
					AnimatorClipInfo[] currentAnimatorClipInfo = animator.GetCurrentAnimatorClipInfo(i);
					if (currentAnimatorClipInfo.Length != 0 && (bool)currentAnimatorClipInfo[0].clip)
					{
						clipName = "(" + currentAnimatorClipInfo[0].clip.name + ")";
					}
					AddEntry(stateName, i, clipName);
				}
			}
			UpdateTransitionInfo(i, transitioning);
		}
	}

	private void UpdateTransitionInfo(int layer, bool transitioning)
	{
		StateEntry stateEntry = history.Find((StateEntry e) => e.Layer == layer);
		if (stateEntry != null)
		{
			if (transitioning)
			{
				AnimatorTransitionInfo animatorTransitionInfo = animator.GetAnimatorTransitionInfo(layer);
				AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(layer);
				string stateName = GetStateName(layer, nextAnimatorStateInfo);
				stateEntry.UpdateTransition(stateName, animatorTransitionInfo.normalizedTime);
			}
			else
			{
				stateEntry.ClearTransition();
			}
		}
	}

	private string GetStateName(int layerIndex, AnimatorStateInfo stateInfo)
	{
		if (stateInfo.fullPathHash == 0)
		{
			return "None";
		}
		if (hashToName.TryGetValue(stateInfo.fullPathHash, out var value))
		{
			return value;
		}
		AnimatorClipInfo[] currentAnimatorClipInfo = animator.GetCurrentAnimatorClipInfo(layerIndex);
		if (currentAnimatorClipInfo.Length != 0 && (bool)currentAnimatorClipInfo[0].clip)
		{
			string text = currentAnimatorClipInfo[0].clip.name;
			hashToName[stateInfo.fullPathHash] = text;
			return text;
		}
		return "State_" + stateInfo.fullPathHash.ToString("X");
	}

	private void AddEntry(string stateName, int layer, string clipName)
	{
		history.Insert(0, new StateEntry(stateName, layer, clipName));
		if (history.Count > maxEntries)
		{
			history.RemoveAt(history.Count - 1);
		}
	}
}
