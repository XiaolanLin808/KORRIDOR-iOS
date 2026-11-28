using System.IO;
using UnityEngine;

public static class Data
{
	public static SaveFile saveFile;

	public static bool isLoaded;

	private static string _path;

	private const string _KEY = "data";

	public static bool noAnim;

	// Laptop test builds (KORRIDOR_DIAG) share company/product with the Steam game, so keep
	// their save apart from the real one.
	private static string SavePath()
	{
#if KORRIDOR_DIAG
		string dir = Path.Combine(Application.persistentDataPath, "diag");
		Directory.CreateDirectory(dir);
		return Path.Combine(dir, "SaveFile.data");
#else
		return Path.Combine(Application.persistentDataPath, "SaveFile.data");
#endif
	}

	public static void Load()
	{
		if (string.IsNullOrEmpty(_path))
		{
			_path = SavePath();
		}
		if (R.gs.resetOnPlay)
		{
			Reset();
			return;
		}
		if (R.resetting)
		{
			Reset();
			R.resetting = false;
			return;
		}
		if (!File.Exists(_path))
		{
			Reset();
			return;
		}
		saveFile = JsonUtility.FromJson<SaveFile>(File.ReadAllText(_path));
		if (saveFile.version != R.gs.version || saveFile.majorPatch != R.gs.majorPatch)
		{
			Reset();
			return;
		}
		if (saveFile.banPages == null)
		{
			saveFile.banPages = new bool[6] { false, false, false, false, false, true };
		}
		isLoaded = true;
		saveFile.sessionsCount++;
	}

	public static void Save()
	{
		string contents = JsonUtility.ToJson(saveFile, prettyPrint: true);
		if (string.IsNullOrEmpty(_path))
		{
			_path = SavePath();
		}
		File.WriteAllText(_path, contents);
		if (noAnim)
		{
			noAnim = false;
		}
		else if ((bool)VersionUI.I)
		{
			VersionUI.I.SaveAnimation();
		}
	}

	public static void ResetGameSave()
	{
		saveFile.winStreak = 0;
		saveFile.currentGameSave = new GameSave();
		saveFile.latestLevelSave = new GameSave();
	}

	public static void Reset()
	{
		saveFile = new SaveFile();
		isLoaded = true;
		saveFile.version = R.gs.version;
		saveFile.majorPatch = R.gs.majorPatch;
		saveFile.minorPatch = R.gs.minorPatch;
		ResetGameSave();
		if (R.gs.debugCommands)
		{
			for (int i = 0; i < R.ls.runeItemPool.items.Length; i++)
			{
				if (i <= R.gs.itemsUnlockedCount - 1)
				{
					saveFile.unlockedItems.Add(R.ls.runeItemPool.items[i].ItemId);
				}
			}
			for (int j = 0; j < saveFile.banPages.Length; j++)
			{
				if (j <= R.gs.banPagesUnlockedCount - 1)
				{
					saveFile.banPages[j] = true;
				}
			}
			for (int k = 0; k < 3; k++)
			{
				if (k <= R.gs.permanentRerollsCount - 1)
				{
					switch (k)
					{
					case 0:
						saveFile.usedUniqueObjects.Add(CatacombsUniqueObjectName.rerollBowl_rome);
						break;
					case 1:
						saveFile.usedUniqueObjects.Add(CatacombsUniqueObjectName.rerollBowl_clermont);
						break;
					case 2:
						saveFile.usedUniqueObjects.Add(CatacombsUniqueObjectName.rerollBowl_malta);
						break;
					}
				}
			}
		}
		else
		{
			saveFile.banPages = new bool[6] { false, false, false, false, false, true };
		}
		if (R.gs.unlockBook)
		{
			for (int l = 0; l < R.ls.levels.Length; l++)
			{
				for (int m = 0; m < R.ls.levels[l].bestiaryParameters.Length; m++)
				{
					saveFile.unlockedTrivia.Add(R.ls.levels[l].bestiaryParameters[m].triviaName);
				}
				for (int n = 0; n < R.ls.levels[l].statConfigs.Length; n++)
				{
					saveFile.unlockedTrivia.Add(R.ls.levels[l].statConfigs[n].triviaName);
				}
			}
		}
		if (R.gs.unlockBed)
		{
			saveFile.usedUniqueObjects.Add(CatacombsUniqueObjectName.bed);
		}
		Save();
	}

	public static void SaveLevel()
	{
		saveFile.latestLevelSave = new GameSave(saveFile.currentGameSave);
	}

	public static void RestoreLevel()
	{
		if (saveFile.currentGameSave.currentStage > 0)
		{
			saveFile.currentGameSave = new GameSave(saveFile.latestLevelSave);
			return;
		}
		saveFile.currentGameSave = new GameSave();
		saveFile.latestLevelSave = new GameSave();
	}
}
