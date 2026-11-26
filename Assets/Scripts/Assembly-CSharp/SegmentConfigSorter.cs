using System.Collections.Generic;
using UnityEngine;

public class SegmentConfigSorter : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.J))
		{
			SortSegmentConfigs();
		}
	}

	public void SortSegmentConfigs()
	{
		for (int i = 0; i < R.ls.levels.Length; i++)
		{
			for (int j = 0; j < R.ls.levels[i].segmentSpawnParameters.Length; j++)
			{
				for (int k = 0; k < R.ls.levels[i].segmentSpawnParameters[j].segments.Length; k++)
				{
					SegmentConfig segmentConfig = R.ls.levels[i].segmentSpawnParameters[j].segments[k];
					List<OpponentSpawnParameters> list = new List<OpponentSpawnParameters>();
					if (segmentConfig.opponentSpawnParameters != null)
					{
						for (int l = 0; l < segmentConfig.opponentSpawnParameters.Length; l++)
						{
							if (!(segmentConfig.opponentSpawnParameters[l].opponent == null))
							{
								if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName.Contains("Priest"))
								{
									segmentConfig.priestParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "MarkImp")
								{
									segmentConfig.markImpParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "GoldenImp")
								{
									segmentConfig.goldenImpParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "Imp" || segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "Imp_Scarce" || segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "Imp_Swarm" || segmentConfig.opponentSpawnParameters[l].opponent.opponentName == "Imp_Charging")
								{
									segmentConfig.impParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName.Contains("Grunt"))
								{
									segmentConfig.gruntParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else if (segmentConfig.opponentSpawnParameters[l].opponent.opponentName.Contains("Troll"))
								{
									segmentConfig.trollParameters = segmentConfig.opponentSpawnParameters[l];
								}
								else
								{
									list.Add(segmentConfig.opponentSpawnParameters[l]);
								}
							}
						}
					}
					segmentConfig.opponentSpawnParameters = new OpponentSpawnParameters[list.Count];
					for (int m = 0; m < list.Count; m++)
					{
						segmentConfig.opponentSpawnParameters[m] = new OpponentSpawnParameters(list[m]);
					}
					segmentConfig.SetDirty();
				}
			}
		}
	}
}
