using UnityEngine;

public class DataProjector : MonoBehaviour
{
	[SerializeField]
	private SaveFile currentSaveFile;

	private void Update()
	{
		currentSaveFile = Data.saveFile;
	}
}
