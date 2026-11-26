using System;

[Serializable]
public class CatacombsTreasureSpotData
{
	public string uniqueID;

	public CatacombsTreasure treasure;

	public bool obtained;

	public CatacombsTreasureSpotData()
	{
	}

	public CatacombsTreasureSpotData(CatacombsTreasureSpotData copied)
	{
		uniqueID = copied.uniqueID;
		treasure = copied.treasure;
		obtained = copied.obtained;
	}
}
