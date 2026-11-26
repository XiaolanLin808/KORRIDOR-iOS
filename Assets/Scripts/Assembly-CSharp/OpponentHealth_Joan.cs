public class OpponentHealth_Joan : OpponentHealth
{
	public override void SetMaxHP()
	{
		hp = behavior.pool.config.baseHpPerStage[Data.saveFile.currentGameSave.currentStage + MainManager.I.endlessLevel] + (behavior.pool.config.hpPerSegment + behavior.pool.config.hpPerSegmentPerStage * (Data.saveFile.currentGameSave.currentStage + MainManager.I.endlessLevel)) * LevelManager.I.segmentCount;
		if (Data.saveFile.drawnTrivia.Contains("E6"))
		{
			hp *= 2f;
		}
		maxHp = hp;
		displayedHP = hp;
		RefreshHealthAmountDisplay();
	}
}
