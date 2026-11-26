using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ObjectSequencer : MonoBehaviour
{
	[Serializable]
	public class ObjectAnimationEvent : UnityEvent<GameObject>
	{
	}

	[Header("Sequence Settings")]
	[SerializeField]
	private List<GameObject> objectsToActivate = new List<GameObject>();

	[Header("Animation Settings")]
	[SerializeField]
	private Transform startingReferencePoint;

	[SerializeField]
	private AnimationCurve movementCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	[SerializeField]
	private float duration = 1f;

	[Header("Events")]
	[Tooltip("Fires immediately when an individual object finishes its animation.")]
	public ObjectAnimationEvent onObjectAnimationComplete;

	public UnityEvent onSequenceStarted;

	private int _currentIndex;

	private Dictionary<GameObject, Vector3> _originalPositions = new Dictionary<GameObject, Vector3>();

	private Dictionary<GameObject, Quaternion> _originalRotations = new Dictionary<GameObject, Quaternion>();

	private void Start()
	{
		if (startingReferencePoint == null)
		{
			Debug.LogError("ObjectSequencer: Starting Reference Point is not assigned!", this);
			return;
		}
		foreach (GameObject item in objectsToActivate)
		{
			if (item != null)
			{
				_originalPositions[item] = item.transform.position;
				_originalRotations[item] = item.transform.rotation;
				item.SetActive(value: false);
			}
		}
	}

	public void ActivateNextObject()
	{
		if (_currentIndex >= objectsToActivate.Count)
		{
			Debug.LogWarning("ObjectSequencer: All objects have been activated.", this);
			return;
		}
		GameObject gameObject = objectsToActivate[_currentIndex];
		if (gameObject != null)
		{
			gameObject.SetActive(value: true);
			onSequenceStarted.Invoke();
			StartCoroutine(AnimateObject(gameObject));
		}
		_currentIndex++;
	}

	private IEnumerator AnimateObject(GameObject obj)
	{
		Transform objTransform = obj.transform;
		Vector3 startPos = startingReferencePoint.position;
		Quaternion startRot = startingReferencePoint.rotation;
		Vector3 targetPos = _originalPositions[obj];
		Quaternion targetRot = _originalRotations[obj];
		objTransform.position = startPos;
		objTransform.rotation = startRot;
		float elapsedTime = 0f;
		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;
			float time = Mathf.Clamp01(elapsedTime / duration);
			float t = movementCurve.Evaluate(time);
			objTransform.position = Vector3.Lerp(startPos, targetPos, t);
			objTransform.rotation = Quaternion.Slerp(startRot, targetRot, t);
			yield return null;
		}
		objTransform.position = targetPos;
		objTransform.rotation = targetRot;
		onObjectAnimationComplete?.Invoke(obj);
	}
}
