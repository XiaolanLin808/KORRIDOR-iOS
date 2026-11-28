using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.VFX;

public class MainManager : MonoBehaviour
{
	[SerializeField]
	private GameSettings gs;

	[SerializeField]
	private LevelSettings ls;

	public FXSettings fxSettings;

	public static MainManager I;

	public GameState gameState;

	public float bossT;

	public bool fastForward;

	public bool altarRaised;

	public bool showingGold;

	[HideInInspector]
	public float scrollSpeed;

	public float distanceTraveled;

	public float gameDistanceTraveled;

	public int currentSegment;

	public UnityEvent OnSegmentChanged;

	public OpponentBehavior currentBoss;

	public BossSpawner currentBossImpSpawner;

	public float closingWallBound;

	[Header("Endless Shop")]
	[SerializeField]
	private CatacombsInteractionManager_Shop endlessShop;

	[SerializeField]
	private GameObject birthSequenceParent;

	[SerializeField]
	private Animator anim_birthDummy;

	[SerializeField]
	private GameObject birthDummyBook;

	[SerializeField]
	private AudioSource audioSource_playerBirth;

	[SerializeField]
	private Animator anim_book;

	[SerializeField]
	private VisualEffect vfx_introBook;

	[SerializeField]
	private Animator anim_introCamera;

	[SerializeField]
	private GameObject pauseButton;

	[Header("Game Events")]
	public int bossKillCount;

	public bool triviaUnlocked;

	public bool itemUnlocked;

	public bool finalBossSecondPhase;

	public int goldScored;

	public float replayedLevelAcceleration;

	public float tutorialAcceleration = 1f;

	public bool playerAlignedInTutorial;

	[SerializeField]
	private VisualEffect playerDeathEffect;

	private bool movedLeftOrRight;

	public int birthStage = -1;

	public float bossApproachingMult = 1f;

	private GameState lastPlayState;

	private float forceMenuTimer;

	private bool finisherAnim;

	private float phaseCount;

	private int cowerStage;

	private bool bossKilled;

	public bool bossDying;

	public bool leavingScene;

	private AsyncOperation ao;

	private bool super;

	public int endlessLevel;

	private void Awake()
	{
		I = this;
		if (!R.init)
		{
			R.toLoad = "Main";
			SceneManager.LoadScene("Init");
		}
	}

	private void Start()
	{
		Time.timeScale = 1f;
		fastForward = false;
		super = false;
		tutorialAcceleration = 1f;
		Player.CalculateTotalAmounts();
		if (R.gs.customStart && Data.saveFile.currentGameSave.currentStage <= R.gs.customStart_stage && !R.InTutorial() && !R.customStartedInCatacombs)
		{
			Player.StartNewGame();
			if (R.gs.customStart_stage > 5)
			{
				Data.saveFile.currentGameSave.currentStage = 5;
				endlessLevel = R.gs.customStart_stage - 5;
			}
			else
			{
				Data.saveFile.currentGameSave.currentStage = R.gs.customStart_stage;
			}
			Data.saveFile.currentGameSave.currentLevel = R.gs.customStart_level;
			currentSegment = ((R.gs.customStart_segment == 33) ? 32 : R.gs.customStart_segment);
			distanceTraveled = (float)(R.gs.customStart_segment - 1) * R.CurrentLevelConfig().segmentLength + ((R.gs.customStart_segment > 0) ? R.ls.firstSegmentAddedDistance : 0f);
			LevelManager.I.segmentCount = currentSegment;
		}
		else if (Data.saveFile.currentGameSave == null)
		{
			Player.StartNewGame();
		}
		else if (Data.saveFile.currentGameSave.currentStage == 0 && !Data.saveFile.currentGameSave.started)
		{
			Player.StartNewGame();
		}
		else
		{
			Player.ResetGameplayValues();
		}
		replayedLevelAcceleration = 0f;
		if (Data.saveFile.currentGameSave.currentStage > 1)
		{
			int num = 0;
			for (int i = 0; i < Data.saveFile.currentGameSave.playedLevels.Count; i++)
			{
				if (Data.saveFile.currentGameSave.playedLevels[i] == Data.saveFile.currentGameSave.currentLevel)
				{
					num++;
				}
			}
			replayedLevelAcceleration += 0.1f * (float)num;
		}
		if (R.gs.enableMusic)
		{
			MusicManager.I.Setup();
		}
		FXManager.StopAllFXs();
		FXManager.ManageLevelExclusiveFXs();
		CorridorManager.I.Setup();
		OpponentsManager.I.Setup();
		BloodsplatManager.I.Setup();
		FXManager.StopAllFXs();
		BulletManager.I.Setup();
		PlayerWeapon.I.Setup();
		LevelManager.I.Setup();
		BossTimerUI.I.Hide(0f);
		ProgressionUI.I.Setup();
		PlayerMovement.I.Setup();
		PermanentRuneChoiceManager.I.Setup();
		pauseButton.SetActive(R.gs.enableUI);
		birthSequenceParent.SetActive(value: false);
		if (R.gs.customStart && Data.saveFile.currentGameSave.currentStage <= R.gs.customStart_stage && !R.customStartedInCatacombs)
		{
			Data.saveFile.playedTutorial = true;
			Pause();
			ItemPickerUI.I.StartPicking();
			Analytics.CurrentStage = R.gs.customStart_stage;
			int num2 = ((R.gs.customStart_segment == 33) ? 32 : R.gs.customStart_segment);
			if (R.gs.customStart_segment > 0 && R.gs.enableMusic)
			{
				MusicManager.I.SetMusicAtCorrectTime();
			}
			if (num2 == 11 || num2 == 22)
			{
				OpponentsManager.I.EpiphanyCharge();
				Player.StartEpiphany();
				StartEpiphany();
			}
			else if (R.gs.customStart_segment == 33)
			{
				OpponentsManager.I.KillAllOpponents();
			}
		}
		Data.saveFile.currentGameSave.playedLevels.Add(Data.saveFile.currentGameSave.currentLevel);
		Data.saveFile.RefreshBookOrder();
		if (!R.InTutorial())
		{
			Data.saveFile.playedOnce = true;
		}
		Data.Save();
		if (R.InTutorial())
		{
			StartCoroutine(StartTutorialCoroutine());
			BlackScreenUI.I.FadeInInstantly();
		}
		else
		{
			StartCoroutine(StartEventsCoroutine());
			PlayerDisplay.I.DisplayGun();
			BlackScreenUI.I.StartNormal();
			HealthUI.I.SetMain();
		}
		Analytics.LevelStart();
		distanceTraveled += PlayerMovement.I.transform.position.z;
		if (Player.RevengeMultiplier() > 0f)
		{
			PlayerAnimation.I.Revenge();
		}
		ItemsUI.I.RefreshBannedFavored();
	}

	private void FixedUpdate()
	{
		PlayerMovement.I.SlowUpdate();
	}

	private void Update()
	{
		AmbianceManager.I.VolumeUpdate();
		SoundManager.SoundUpdate();
		if (R.gs.debugCommands)
		{
			if (Input.GetKeyDown(KeyCode.F))
			{
				ToggleFastForward(_super: false);
			}
			if (Input.GetKeyDown(KeyCode.G))
			{
				ToggleFastForward(_super: true);
			}
			if (Input.GetKeyDown(KeyCode.U))
			{
				R.gs.enableUI = !R.gs.enableUI;
			}
		}
		PlayerWeapon.I.RefreshSideCannons();
		PlayerDisplay.I.DisplayUpdate();
		PlayerSounds.I.SoundUpdate();
		OpponentsManager.I.OpponentsAnimationUpdate();
		if (R.gs.gameMode != GameMode.art && R.gs.enableMusic)
		{
			MusicManager.I.MusicUpdate();
		}
		if (birthStage > 0)
		{
			audioSource_playerBirth.volume = Data.saveFile.masterVolume * Data.saveFile.sfxVolume;
			if (PauseUI.I.parent.activeInHierarchy)
			{
				anim_birthDummy.speed = 0f;
				anim_introCamera.speed = 0f;
				if (audioSource_playerBirth.isPlaying)
				{
					audioSource_playerBirth.Pause();
				}
			}
			else
			{
				anim_birthDummy.speed = 1f;
				anim_introCamera.speed = 1f;
				if (!audioSource_playerBirth.isPlaying)
				{
					audioSource_playerBirth.UnPause();
				}
			}
		}
		else if (birthStage == 0 && (In.LeftPressed() || In.RightPressed()))
		{
			ClickIntroBook();
		}
		switch (gameState)
		{
		case GameState.pause:
			PlayerAnimation.I.PauseUpdate();
			if (PauseUI.I.displayed && In.PausePressed())
			{
				if (SettingsUI.I.parent.activeInHierarchy)
				{
					SettingsUI.I.Hide(animate: false);
				}
				else
				{
					Resume();
				}
			}
			return;
		case GameState.defeat:
			BulletManager.I.BulletUpdate();
			forceMenuTimer -= Time.deltaTime;
			if (forceMenuTimer <= 0f)
			{
				BackToMenu();
			}
			return;
		case GameState.cinematic:
			BulletManager.I.BulletUpdate();
			return;
		case GameState.choosePermanentRune:
		case GameState.win:
		case GameState.forgive:
			FXManager.FXUpdate();
			PlayerMovement.I.ResetEffects();
			BulletManager.I.BulletUpdate();
			PlayerAnimation.I.AnimationUpdate();
			ShadowDisplay.I.HideUpdate();
			return;
		case GameState.play:
			FXManager.FXUpdate();
			CorridorManager.I.ScrollUpdate();
			LevelManager.I.SegmentRewardsUpdate();
			distanceTraveled += R.gs.baseScrollSpeed * Time.deltaTime;
			if (!R.InTutorial())
			{
				Data.saveFile.currentGameSave.totalDistance += R.gs.baseScrollSpeed * Time.deltaTime;
			}
			if (SteamManager.Initialized && R.gs.gameMode != GameMode.demo)
			{
				SteamTools.statAccumulatedDistance += (int)(ScrollSpeed() * 100f);
			}
			if (In.RerollPressed() && R.gs.gameMode != GameMode.demo)
			{
				LevelManager.I.TryRerollGate();
			}
			break;
		case GameState.boss:
			FXManager.FXUpdate();
			CorridorManager.I.ScrollUpdate();
			BossUpdate();
			break;
		}
		if (In.PausePressed())
		{
			Pause(pauseMenu: true);
		}
		else if (!(Data.saveFile.currentGameSave.hp <= 0f))
		{
			PlayerWeapon.I.FireUpdate();
			OpponentsManager.I.RefreshLists();
			Player.RegenUpdate();
			Player.BloodlustUpdate();
			PlayerEffects.I.EffectsUpdate();
			if (Player.ShadowDamageMultiplier() > 0f)
			{
				ShadowDisplay.I.DisplayUpdate();
			}
			else
			{
				ShadowDisplay.I.HideUpdate();
			}
			PlayerMovement.I.ControlUpdate();
			PlayerMovement.I.MoveUpdate();
			if (PlayerMovement.I.moveDelta > 0f || PlayerMovement.I.moveDelta < 0f)
			{
				movedLeftOrRight = true;
			}
			Analytics.isPlayerMoving();
			BulletManager.I.BulletUpdate();
			OpponentsManager.I.OpponentsUpdate();
			PlayerAnimation.I.AnimationUpdate();
			LevelManager.I.TrySpawnBoss();
			_ = R.gs.gameMode;
			_ = 5;
		}
	}

	public void ClickIntroBook()
	{
		if (birthStage == 0)
		{
			birthStage = 1;
		}
	}

	private IEnumerator StartTutorialCoroutine()
	{
		float elapser = 0f;
		birthStage = -1;
		if (R.failedAtTutorial)
		{
			R.failedAtTutorial = false;
			distanceTraveled += R.ls.firstSegmentAddedDistance_tutorial;
			LevelManager.I.tutorialRestart.transform.position -= new Vector3(0f, 0f, R.ls.firstSegmentAddedDistance_tutorial);
			BlackScreenUI.I.FadeOut();
			HealthUI.I.SetMain();
			HealthUI.I.tm_hpTutorial.text = R.TranslationFromKey("health");
			while (elapser < 3f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
			MessageUI.I.DisplayTutorialPanel(1);
			yield break;
		}
		HealthUI.I.SetHidden();
		HealthUI.I.hidden = true;
		PlayerWeapon.I.preventShooting = true;
		BlackScreenUI.I.superSlowFadeOut = true;
		if (R.gs.doLoadingScreen)
		{
			birthSequenceParent.SetActive(value: true);
			tutorialAcceleration = 0f;
			while (elapser < 2f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			BlackScreenUI.I.FadeOut();
			birthStage = 0;
			anim_birthDummy.SetTrigger("setIntro");
			PlayerMovement.I.gameObject.SetActive(value: false);
			while (birthStage == 0)
			{
				LevelManager.I.BlockLevel();
				yield return new WaitForEndOfFrame();
			}
			audioSource_playerBirth.Play();
			while (elapser < 0.25f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			anim_birthDummy.SetTrigger("playIntro");
			anim_introCamera.SetTrigger("intro");
			elapser = 0f;
			while (elapser < 1f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			anim_book.SetTrigger("open");
			elapser = 0f;
			while (elapser < 3.75f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			VfxCompat.Play(vfx_introBook);
			elapser = 0f;
			while (elapser < 18.25f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			birthStage = 2;
			elapser = 0f;
			while (elapser < 4f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			BlackScreenUI.I.FadeIn();
			elapser = 0f;
			while (elapser < 1.5f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				LevelManager.I.BlockLevel();
				elapser += Time.deltaTime;
				yield return new WaitForEndOfFrame();
			}
			birthStage = -1;
			tutorialAcceleration = 1f;
			birthSequenceParent.SetActive(value: false);
		}
		PlayerMovement.I.gameObject.SetActive(value: true);
		elapser = 0f;
		while (elapser < 1f)
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			LevelManager.I.BlockLevel();
			elapser += Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		BlackScreenUI.I.FadeOut();
		elapser = 0f;
		while (elapser < 3f)
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
		if (!movedLeftOrRight)
		{
			if (Data.saveFile.controlMode != ControlMode.mouse)
			{
				MessageUI.I.DisplayTutorialPanel(0);
			}
			while (!movedLeftOrRight)
			{
				LevelManager.I.BlockLevel();
				yield return new WaitForEndOfFrame();
			}
			LevelManager.I.levelBlocked = false;
			elapser = 0f;
			while (elapser < 0.5f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
			MessageUI.I.HideAll();
		}
		else
		{
			LevelManager.I.levelBlocked = false;
			elapser = 0f;
			while (elapser < 0.5f)
			{
				while (gameState == GameState.pause)
				{
					yield return new WaitForEndOfFrame();
				}
				elapser += Time.deltaTime * Player.Acceleration();
				yield return new WaitForEndOfFrame();
			}
		}
		LevelManager.I.levelBlocked = false;
		elapser = 0f;
		while (elapser < 6f)
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
		LevelManager.I.levelBlocked = false;
		HealthUI.I.hidden = false;
		HealthUI.I.SetMain();
		HealthUI.I.tm_hpTutorial.text = R.TranslationFromKey("health");
		elapser = 0f;
		while (elapser < 6f)
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
		MessageUI.I.DisplayTutorialPanel(1);
	}

	private IEnumerator StartEventsCoroutine()
	{
		if ((R.gs.customStart && R.gs.customStart_segment != 0 && R.gs.customStart_stage == Data.saveFile.currentGameSave.currentStage && !R.customStartedInCatacombs) || (R.gs.customStart && R.gs.customStart_stage > 5) || R.InTutorial())
		{
			yield break;
		}
		PlayerWeapon.I.preventShooting = true;
		float elapser = 0f;
		while (elapser < 1f * Player.AccelerationInverseMult())
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
		MessageUI.I.DisplayLevelTitle();
		elapser = 0f;
		while (elapser < 6f * Player.AccelerationInverseMult())
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
		PlayerWeapon.I.StartAltarCoroutine();
		elapser = 0f;
		while (elapser < 1f * Player.AccelerationInverseMult())
		{
			while (gameState == GameState.pause)
			{
				yield return new WaitForEndOfFrame();
			}
			elapser += Time.deltaTime * Player.Acceleration();
			yield return new WaitForEndOfFrame();
		}
	}

	public float ScrollSpeed()
	{
		return R.gs.baseScrollSpeed * Time.deltaTime * Player.Acceleration() * bossApproachingMult;
	}

	public void Pause(bool pauseMenu = false)
	{
		if (gameState == GameState.play || gameState == GameState.boss)
		{
			lastPlayState = gameState;
			gameState = GameState.pause;
			if (pauseMenu)
			{
				PauseUI.I.Display();
			}
			Analytics.BreakTimeStarted();
		}
	}

	public void Resume()
	{
		if (!leavingScene)
		{
			PauseUI.I.Hide();
			gameState = lastPlayState;
			Analytics.BreakTimeEnded();
			PlayerAnimation.I.animator.speed = 1f;
		}
	}

	public void Play()
	{
		gameState = GameState.play;
	}

	public void Defeat()
	{
		if (gameState == GameState.defeat)
		{
			Console.I.LogError("Called Defeat several times");
			return;
		}
		gameState = GameState.defeat;
		SoundManager.PlaySound("PlayerDeath");
		if (R.InTutorial())
		{
			Restart();
			return;
		}
		forceMenuTimer = 20f;
		playerDeathEffect.transform.position = PlayerMovement.I.transform.position;
		VfxCompat.Play(playerDeathEffect);
		RegisterScore();
		GameDefeat();
		if (R.gs.gameMode == GameMode.video || Data.saveFile.sleeping)
		{
			gameState = GameState.pause;
			StartCoroutine(GoToSceneCoroutine("Menu"));
		}
		else
		{
			EndGameUI.I.DisplayGameOver();
		}
	}

	private void GameDefeat()
	{
		if (Data.saveFile.currentGameSave.bossScrolls.Count > 0)
		{
			EndGameUI.I.scrollsLost = true;
		}
		Data.saveFile.defeat++;
		Data.saveFile.winStreak = 0;
		Data.ResetGameSave();
		Data.Save();
	}

	public void StartEpiphany()
	{
		ItemsUI.I.Hide();
		CorridorManager.I.SetToEpiphany();
		HealthUI.I.SetNoProgression();
		CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_pray, R.CurrentLevelConfig().epiphanyDuration * Player.AccelerationInverseMult());
		Analytics.StartTrackEpiphany();
	}

	public void StopEpiphany()
	{
		ItemsUI.I.Display();
		HealthUI.I.SetMain();
		PlayerDisplay.I.hasAureola = false;
		CorridorManager.I.SetToRegular(CorridorManager.I.lightSwitchSpeed);
		Analytics.EndTrackEpiphany();
	}

	public void StartBoss(OpponentBehavior boss)
	{
		gameState = GameState.cinematic;
		currentBoss = boss;
		currentBossImpSpawner = currentBoss.GetComponent<BossSpawner>();
		bossKillCount = 0;
		cowerStage = 0;
		StartCoroutine(StartBossCoroutine());
	}

	private IEnumerator StartBossCoroutine()
	{
		OpponentBehavior_Boss bossBehavior = currentBoss as OpponentBehavior_Boss;
		bossBehavior.bossAnimation.StartFightAnimation();
		bossBehavior.transform.position = new Vector3(0f, 0f, R.ls.bossFightDistance + PlayerMovement.I.transform.position.z);
		bossBehavior.preventMovement = true;
		finisherAnim = false;
		if (R.InTutorial())
		{
			bossBehavior.animation.anim.SetTrigger("enter");
		}
		OpponentsManager.I.BossCharge();
		HealthUI.I.SetNoProgression();
		ItemsUI.I.Hide();
		PlayerWeapon.I.preventShooting = true;
		bossT = R.CurrentLevelConfig().bossFightDuration + bossBehavior.bossAnimation.loweringSpeed;
		yield return new WaitForSeconds(bossBehavior.bossAnimation.loweringSpeed * Player.AccelerationInverseMult());
		CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_bossArrival, R.graphic.shakeDuration_bossArrival);
		CorridorManager.I.SetToBoss();
		if (bossBehavior.animation.anim != null)
		{
			bossBehavior.animation.anim.SetFloat("IdleBlend", 0f);
		}
		yield return new WaitForSeconds(CorridorManager.I.lightSwitchSpeed * Player.AccelerationInverseMult());
		if (Player.BossDamageOnStartMultiplier() > 0f)
		{
			bossBehavior.health.maxHp -= bossBehavior.health.maxHp * Player.BossDamageOnStartMultiplier();
			bossBehavior.health.displayedHP = bossBehavior.health.maxHp;
			bossBehavior.health.hp = bossBehavior.health.maxHp;
			if (bossBehavior is OpponentBehavior_Boss_Split)
			{
				OpponentBehavior_Boss_Split opponentBehavior_Boss_Split = bossBehavior as OpponentBehavior_Boss_Split;
				opponentBehavior_Boss_Split.health.maxHp -= opponentBehavior_Boss_Split.health.maxHp * Player.BossDamageOnStartMultiplier();
				opponentBehavior_Boss_Split.health.hp = opponentBehavior_Boss_Split.health.maxHp;
			}
		}
		gameState = GameState.boss;
		BossTimerUI.I.Display(currentBoss.pool.config.opponentName);
		CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_boss, R.CurrentLevelConfig().bossFightDuration * Player.AccelerationInverseMult());
		if (Player.HasHoly() && Player.holyCharges < 1)
		{
			Player.holyCooldownT = 0f;
			Player.holyCharges = 1;
		}
		bossBehavior.StartFight();
		yield return new WaitForSeconds(0.5f * Player.AccelerationInverseMult());
		PlayerWeapon.I.preventShooting = false;
	}

	public bool IsFinalBossFirstPhase()
	{
		if (Data.saveFile.currentGameSave.currentLevel == 5)
		{
			return !finalBossSecondPhase;
		}
		return false;
	}

	public bool IsFinalBossSecondPhase()
	{
		if (Data.saveFile.currentGameSave.currentLevel == 5)
		{
			return finalBossSecondPhase;
		}
		return false;
	}

	private void BossUpdate()
	{
		bossT -= Time.deltaTime * Player.Acceleration();
		phaseCount += Time.deltaTime * Player.Acceleration();
		if (R.gs.gameMode == GameMode.art)
		{
			currentBoss.health.displayedHP = 100000000f;
			currentBoss.health.hp = 100000000f;
			currentBoss.health.maxHp = 100000000f;
		}
		if (phaseCount >= 14f && currentBossImpSpawner.phaseCount < 2)
		{
			phaseCount -= 14f;
			currentBossImpSpawner.NextPhase();
		}
		if (bossT <= 2.6f && !finisherAnim && Data.saveFile.currentGameSave.currentLevel != 5)
		{
			finisherAnim = true;
			(currentBoss.animation as OpponentAnimation_Boss).Finisher();
			if (Data.saveFile.currentGameSave.currentLevel == 1)
			{
				PlayerEffects.I.StrikeDamoclesImmediatly();
			}
		}
		if (bossT <= 0f)
		{
			if (R.gs.gameMode == GameMode.art)
			{
				bossT = R.CurrentLevelConfig().bossFightDuration;
				return;
			}
			if (IsFinalBossFirstPhase())
			{
				finalBossSecondPhase = true;
				bossT = R.CurrentLevelConfig().bossFightDuration / 2f;
				BossTimerUI.I.TimerUpdate();
				CameraMovement.I.ShakeCamera(R.graphic.shakeStrength_boss, R.CurrentLevelConfig().bossFightDuration);
				currentBossImpSpawner.phaseCount = 0;
				return;
			}
			OpponentBehavior_Boss opponentBehavior_Boss = currentBoss as OpponentBehavior_Boss;
			if (bossKillCount > 0)
			{
				opponentBehavior_Boss.health.hp = 1f;
				opponentBehavior_Boss.health.displayedHP = 1f;
			}
			else if (Data.saveFile.currentGameSave.currentLevel == 1)
			{
				Analytics.SetLastNameThatDamagedPlayer("Closing walls");
				Player.Die();
				return;
			}
			bossT = 0f;
			currentBoss.preventMovement = false;
			if (currentBossImpSpawner != null)
			{
				currentBossImpSpawner.StopSpawning();
				if (R.InTutorial())
				{
					currentBossImpSpawner.KillAllOpponents();
				}
			}
			CorridorManager.I.DisablePulsatingLights();
			bossApproachingMult = 0.7f;
			BossTimerUI.I.Hide(0.3f);
			((OpponentBehavior_Boss)currentBoss).coweringStage = 0;
			Play();
			return;
		}
		if (currentBossImpSpawner != null && !IsFinalBossSecondPhase())
		{
			currentBossImpSpawner.SpawnUpdate();
		}
		BossTimerUI.I.TimerUpdate();
		if (Data.saveFile.currentGameSave.currentLevel != 4)
		{
			return;
		}
		switch (cowerStage)
		{
		case 0:
			if (bossT <= 21f)
			{
				cowerStage = 1;
				((OpponentAnimation_Boss)currentBoss.animation).CowerLeft();
				SoundManager.PlaySound("BernardCower");
				((OpponentBehavior_Boss)currentBoss).coweringStage = cowerStage;
				currentBoss.health.CowerLeft();
			}
			break;
		case 1:
			if (bossT <= 14f)
			{
				cowerStage = 2;
				((OpponentAnimation_Boss)currentBoss.animation).CowerRight();
				SoundManager.PlaySound("BernardCower");
				((OpponentBehavior_Boss)currentBoss).coweringStage = cowerStage;
				currentBoss.health.CowerRight();
			}
			break;
		case 2:
			if (bossT <= 7f)
			{
				cowerStage = 3;
				((OpponentAnimation_Boss)currentBoss.animation).CowerCenter();
				SoundManager.PlaySound("BernardCower");
				((OpponentBehavior_Boss)currentBoss).coweringStage = cowerStage;
				currentBoss.health.CowerCenter();
			}
			break;
		}
	}

	public void IncreaseBossKillCount()
	{
		CameraMovement.I.ShakeCamera(0.25f, 0.25f);
		bossKillCount++;
		if (!R.InTutorial())
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.bossGoldObtained);
		}
		int num = R.ls.bossKilledGoldBonus;
		switch (Data.saveFile.currentGameSave.currentStage)
		{
		case 0:
			if (Data.saveFile.drawnTrivia.Contains("A2"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("A8"))
			{
				num += 100;
			}
			break;
		case 1:
			if (Data.saveFile.drawnTrivia.Contains("B8"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("B7"))
			{
				num += 100;
			}
			break;
		case 2:
			if (Data.saveFile.drawnTrivia.Contains("C4"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("C6"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("C5"))
			{
				num += 100;
			}
			break;
		case 3:
			if (Data.saveFile.drawnTrivia.Contains("E3"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("E8"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("E9"))
			{
				num += 100;
			}
			break;
		case 4:
			if (Data.saveFile.drawnTrivia.Contains("D11"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("D6"))
			{
				num += 100;
			}
			break;
		case 5:
			if (Data.saveFile.drawnTrivia.Contains("O1"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("O3"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("O2"))
			{
				num += 100;
			}
			if (Data.saveFile.drawnTrivia.Contains("O6"))
			{
				num += 100;
			}
			break;
		}
		Player.GainGold(num);
		FXManager.PlayTextMessage("textMessage_gold", currentBoss.transform.position + new Vector3(0f, 3.2f, -5f), null, "+" + num + " gold!", R.graphic.moneyColor, 7f, 2f);
		if (currentBoss != null)
		{
			currentBoss.Health().ResetEffects();
		}
	}

	public void OnBossKilled()
	{
		if ((gameState == GameState.boss || gameState == GameState.play) && !bossKilled)
		{
			bossKilled = true;
			CorridorManager.I.DisablePulsatingLights();
			if (!R.InTutorial())
			{
				MusicManager.I.StopMusic();
			}
			Analytics.BossFightEnded();
			gameState = GameState.win;
			IncreaseBossKillCount();
			(currentBoss as OpponentBehavior_Boss).bossAnimation.ExpulseThrone();
			if (currentBossImpSpawner != null)
			{
				currentBossImpSpawner.StopSpawning();
				currentBossImpSpawner = null;
			}
			OpponentsManager.I.KillAllOpponents();
			CorridorManager.I.animator_pulsatingLights.gameObject.SetActive(value: false);
			BossTimerUI.I.Hide(BossTimerUI.I.bossNameHideSpeed);
			if (R.gs.gameMode == GameMode.demo)
			{
				goldScored = Mathf.RoundToInt(Data.saveFile.currentGameSave.gold);
				RegisterScore();
				Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.bossKills);
			}
			else if (!R.InTutorial())
			{
				Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.bossKills);
				RegisterScore();
			}
			Player.ResetGameplayValues();
			if (Data.saveFile.currentGameSave.currentLevel == 5)
			{
				StartCoroutine(SlothEndSequenceCoroutine());
				StartEndlessMode();
			}
			else
			{
				StartEndGameSequence();
			}
		}
	}

	private void RegisterScore()
	{
		goldScored = Mathf.RoundToInt(Data.saveFile.currentGameSave.totalGold);
		gameDistanceTraveled = Data.saveFile.currentGameSave.totalDistance;
		if (gameDistanceTraveled > Data.saveFile.bestDistanceTraveled)
		{
			Data.saveFile.bestDistanceTraveled = gameDistanceTraveled;
		}
		if (SteamManager.Initialized)
		{
			SteamTools.GetUserRanks();
			if (R.gs.gameMode != GameMode.demo)
			{
				SteamTools.UpdateDistanceScore(this, gameDistanceTraveled);
				SteamTools.UpdateWinStreakScore(this, Analytics.winStreak);
				SteamTools.UpdateBestScoreScore(this, goldScored);
			}
			else
			{
				if (goldScored > 20000)
				{
					Debug.Log("Cheater!");
					GameDefeat();
					Application.Quit();
					return;
				}
				SteamTools.UpdateWinStreakScore(this, Analytics.winStreak);
				SteamTools.UpdateBestScoreScore(this, goldScored);
			}
		}
		Analytics.LevelComplete();
		Analytics.SendDataToGoogleSheet(this, 1);
		Analytics.SendEnhancedDiscordData(this);
		if (SteamManager.Initialized)
		{
			if (R.gs.gameMode != GameMode.demo)
			{
				SteamTools.ClearLevelAccumulatedStats();
			}
			SteamStatsAndAchievementsManager.Instance.StoreStats();
		}
		if (Data.saveFile.bestGold < (float)goldScored)
		{
			Data.saveFile.bestGold = goldScored;
			EndGameUI.I.newBest = true;
		}
		else
		{
			EndGameUI.I.newBest = false;
		}
	}

	private void StartEndGameSequence()
	{
		StartCoroutine(GameEndSequenceCoroutine());
	}

	private IEnumerator SlothEndSequenceCoroutine()
	{
		(currentBoss.animation as OpponentAnimation_Boss).ExpulseThrone();
		currentBoss.preventMovement = true;
		OpponentsManager.I.activeOpponents.Remove(currentBoss);
		OpponentBehavior boss = currentBoss;
		yield return new WaitForSeconds(2f);
		boss.Despawn();
	}

	private IEnumerator GameEndSequenceCoroutine()
	{
		bossDying = true;
		CameraMovement.I.StopAllShakes();
		CameraMovement.I.ShakeCamera(0.03f, 2f);
		OpponentAnimation_Boss bossAnimation = currentBoss.animation as OpponentAnimation_Boss;
		bossAnimation.ExpulseThrone();
		currentBoss.preventMovement = true;
		bossT = 0f;
		BulletManager.I.RepoolAllBullets();
		yield return new WaitForSeconds(0.5f);
		BloodsplatManager.I.FadeOutAllSplats();
		yield return new WaitForSeconds(1.5f);
		Data.Save();
		bossDying = false;
		if (R.InTutorial())
		{
			PlayerWeapon.I.preventShooting = true;
			bossApproachingMult = 1f;
			Play();
			CorridorManager.I.SetToRegular(CorridorManager.I.lightSwitchSpeed);
		}
		else if (R.gs.gameMode == GameMode.demo)
		{
			gameState = GameState.win;
			EndGameUI.I.DisplayDemoVictory();
			SteamTools.GetUserRanks();
			if (SteamManager.Initialized)
			{
				SteamTools.UpdateWinStreakScore(this, Analytics.winStreak);
				SteamTools.UpdateBestScoreScore(this, (int)Data.saveFile.currentGameSave.gold);
			}
			Analytics.LevelComplete();
			Analytics.SendDataToGoogleSheet(this, 1);
			Analytics.SendEnhancedDiscordData(this);
			if (SteamManager.Initialized)
			{
				SteamStatsAndAchievementsManager.Instance.StoreStats();
			}
			Data.saveFile.currentGameSave.currentStage = 0;
		}
		else
		{
			Player.LoseAllRunes();
			gameState = GameState.choosePermanentRune;
			CameraMovement.I.SetToMode(R.graphic.cameraMode_pact);
			yield return new WaitForSeconds(1.5f);
			PermanentRuneChoiceManager.I.DisplayRuneChoice();
			ItemsUI.I.Display();
		}
		yield return new WaitForSeconds(bossAnimation.deathSpeed - 2f);
		currentBoss.Despawn();
		currentBoss = null;
	}

	public void BackToMenu()
	{
		if (leavingScene)
		{
			return;
		}
		CameraMovement.I.block = true;
		Data.saveFile.playedTutorial = true;
		GameDefeat();
		gameState = GameState.pause;
		Analytics.BackToMenu();
		StartCoroutine(GoToSceneCoroutine("Menu"));
		if (audioSource_playerBirth.isPlaying)
		{
			audioSource_playerBirth.Stop();
		}
		if (SteamManager.Initialized)
		{
			SteamStatsAndAchievementsManager.Instance.StoreStats();
			SteamTools.GetUserRanks();
			if (R.gs.gameMode != GameMode.demo)
			{
				Analytics.SaveAnalytics();
				return;
			}
			SteamTools.UpdateWinStreakScore(this, Analytics.winStreak);
			Analytics.SaveAnalytics();
		}
	}

	public void GoToCatacombs()
	{
		if (leavingScene)
		{
			return;
		}
		Analytics.EndOfStageProcess();
		Analytics.UpdateStageData();
		Analytics.ChangeStage();
		gameState = GameState.choosePermanentRune;
		leavingScene = true;
		for (int i = 0; i < Data.saveFile.usedUniqueObjects.Count; i++)
		{
			if (Data.saveFile.usedUniqueObjects[i] == CatacombsUniqueObjectName.rerollBowl_rome)
			{
				Data.saveFile.currentGameSave.rerolls++;
			}
		}
		if (R.gs.openCatacombs)
		{
			Data.saveFile.currentGameSave.rerolls += 3;
		}
		Data.saveFile.currentGameSave.currentStage++;
		Data.SaveLevel();
		Data.Save();
		StartCoroutine(GoToCatacombsCoroutine());
	}

	private IEnumerator GoToCatacombsCoroutine()
	{
		yield return new WaitForSeconds(1f);
		StartCoroutine(GoToSceneCoroutine("Catacombs"));
	}

	public void Restart()
	{
		if (!leavingScene)
		{
			if (R.InTutorial())
			{
				R.failedAtTutorial = true;
			}
			FXManager.StopAllFXs();
			Analytics.GameRestarted();
			Data.ResetGameSave();
			Data.Save();
			if (Data.saveFile.sleeping)
			{
				StartCoroutine(GoToSceneCoroutine("Catacombs"));
			}
			else
			{
				StartCoroutine(GoToSceneCoroutine("Main"));
			}
		}
	}

	public void RestartFromEnd()
	{
		Restart();
	}

	public void RestartFromPause()
	{
		Restart();
	}

	private IEnumerator GoToSceneCoroutine(string scene)
	{
		if (leavingScene)
		{
			yield return null;
		}
		FXManager.StopAllFXs();
		leavingScene = true;
		ao = SceneManager.LoadSceneAsync(scene);
		ao.allowSceneActivation = false;
		BlackScreenUI.I.FadeIn();
		yield return new WaitForSeconds(R.graphic.blackScreenFadeSpeed + 0.1f);
		ao.allowSceneActivation = true;
	}

	public bool WillUnlockBanPage()
	{
		if (currentSegment < 15)
		{
			return false;
		}
		if (Data.saveFile.currentGameSave.currentLevel == 5)
		{
			return false;
		}
		if (R.gs.gameMode == GameMode.demo)
		{
			return false;
		}
		if (Data.saveFile.banPages[Data.saveFile.currentGameSave.currentLevel])
		{
			return false;
		}
		if (R.InTutorial())
		{
			return false;
		}
		for (int i = 0; i < R.CurrentLevelConfig().UnlockableItems().Length; i++)
		{
			if (!Data.saveFile.unlockedItems.Contains(R.CurrentLevelConfig().UnlockableItems()[i]) && !Data.saveFile.itemsToUnlock.Contains(R.CurrentLevelConfig().UnlockableItems()[i]))
			{
				return false;
			}
		}
		return true;
	}

	public bool WillUnlockItem()
	{
		if (itemUnlocked)
		{
			return false;
		}
		if (!R.InTutorial())
		{
			if (currentSegment < 15)
			{
				return false;
			}
			if (R.gs.gameMode == GameMode.demo && Data.saveFile.unlockedItems.Count >= 6)
			{
				return false;
			}
		}
		for (int i = 0; i < R.CurrentLevelConfig().UnlockableItems().Length; i++)
		{
			if (!Data.saveFile.unlockedItems.Contains(R.CurrentLevelConfig().UnlockableItems()[i]) && !Data.saveFile.itemsToUnlock.Contains(R.CurrentLevelConfig().UnlockableItems()[i]))
			{
				return true;
			}
		}
		return false;
	}

	public Sprite NextItemSprite()
	{
		if (!WillUnlockItem())
		{
			return null;
		}
		for (int i = 0; i < R.CurrentLevelConfig().UnlockableItems().Length; i++)
		{
			if (!Data.saveFile.unlockedItems.Contains(R.CurrentLevelConfig().UnlockableItems()[i]) && !Data.saveFile.itemsToUnlock.Contains(R.CurrentLevelConfig().UnlockableItems()[i]))
			{
				return R.ItemConfigByID(R.CurrentLevelConfig().UnlockableItems()[i]).sprite;
			}
		}
		return null;
	}

	public Color NextItemColor()
	{
		if (!WillUnlockItem())
		{
			return new Color(0f, 0f, 0f, 0f);
		}
		for (int i = 0; i < R.CurrentLevelConfig().UnlockableItems().Length; i++)
		{
			if (!Data.saveFile.unlockedItems.Contains(R.CurrentLevelConfig().UnlockableItems()[i]) && !Data.saveFile.itemsToUnlock.Contains(R.CurrentLevelConfig().UnlockableItems()[i]))
			{
				return R.ItemConfigByID(R.CurrentLevelConfig().UnlockableItems()[i]).color;
			}
		}
		return new Color(0f, 0f, 0f, 0f);
	}

	public bool TryUnlockItem()
	{
		if (!R.InTutorial())
		{
			if (itemUnlocked)
			{
				return false;
			}
			if (R.gs.gameMode == GameMode.demo && currentSegment < 15)
			{
				return false;
			}
		}
		for (int i = 0; i < R.CurrentLevelConfig().UnlockableItems().Length; i++)
		{
			if (!Data.saveFile.unlockedItems.Contains(R.CurrentLevelConfig().UnlockableItems()[i]) && !Data.saveFile.itemsToUnlock.Contains(R.CurrentLevelConfig().UnlockableItems()[i]))
			{
				UnlockItem(R.CurrentLevelConfig().UnlockableItems()[i]);
				return true;
			}
		}
		return false;
	}

	public void TryUnlockBanPage()
	{
		Data.saveFile.banPages[Data.saveFile.currentGameSave.currentLevel] = true;
		MessageUI.I.DisplayUnlockedMessage(R.TranslationFromKey("ban page found!"), item: true, R.graphic.sprite_banPage, Color.white);
	}

	private void UnlockItem(string itemID)
	{
		if (Data.saveFile.unlockedItems.Contains(itemID) || Data.saveFile.itemsToUnlock.Contains(itemID))
		{
			Debug.LogError("Shouldn't try to unlock an already unlocked item...!");
			return;
		}
		itemUnlocked = true;
		Data.saveFile.itemsToUnlock.Add(itemID);
		if (R.gs.gameMode == GameMode.demo)
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.itemsUnlocked);
		}
		else if (!R.InTutorial())
		{
			Data.saveFile.LevelStatsByLevelID(Data.saveFile.currentGameSave.currentLevel).TryGainStat(1f, LevelStatType.itemsUnlocked);
		}
		if (R.TranslationFromKey("rune unlocked!") != null && R.TranslationFromKey("rune unlocked!") != "")
		{
			MessageUI.I.DisplayUnlockedMessage(R.TranslationFromKey("rune unlocked!"), item: true, R.ItemConfigByID(itemID).sprite, R.ItemConfigByID(itemID).color);
		}
		Data.Save();
	}

	public bool TryUnlockTrivia(bool boss)
	{
		if (R.gs.gameMode == GameMode.demo)
		{
			return false;
		}
		if (triviaUnlocked)
		{
			return false;
		}
		return false;
	}

	public void GetGun()
	{
		StartCoroutine(GetGunCoroutine());
	}

	private IEnumerator GetGunCoroutine()
	{
		PlayerAnimation.I.PickupGun();
		SoundManager.PlaySound("PickupGun");
		yield return new WaitForSeconds(1f);
		SoundManager.PlaySound("LoadGun");
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(0.48f);
		PlayerDisplay.I.DisplayGun(animate: true);
		PlayerWeapon.I.preventShooting = false;
	}

	public void GetBook()
	{
		SoundManager.PlaySound("DropBook");
		gameState = GameState.pause;
		EndTutorial();
	}

	public void EndTutorial()
	{
		Data.saveFile.playedTutorial = true;
		BackToMenu();
	}

	public void TryRerollTutorial()
	{
		if (!Data.saveFile.rerollTutorial && Data.saveFile.currentGameSave.rerolls > 0)
		{
			MessageUI.I.DisplayTutorialPanel(16);
			Data.saveFile.rerollTutorial = true;
		}
	}

	public void TryItemTutorial()
	{
		if (!R.gs.customStart)
		{
			if (!Data.saveFile.holyTutorial && Player.HasHoly())
			{
				MessageUI.I.DisplayTutorialPanel(13);
				Data.saveFile.holyTutorial = true;
			}
			if (!Data.saveFile.bloodlustTutorial && Player.HasBloodEffect())
			{
				MessageUI.I.DisplayTutorialPanel(12);
				Data.saveFile.bloodlustTutorial = true;
			}
			if (!Data.saveFile.revengeTutorial && Player.RevengeMultiplier() > 0f)
			{
				MessageUI.I.DisplayTutorialPanel(14);
				Data.saveFile.revengeTutorial = true;
			}
			if (!Data.saveFile.damoclesTutorial && (float)Player.DamoclesSwords() > 0f)
			{
				MessageUI.I.DisplayTutorialPanel(15);
				Data.saveFile.damoclesTutorial = true;
			}
		}
	}

	private void ToggleFastForward(bool _super)
	{
		if (super == _super || !fastForward)
		{
			fastForward = !fastForward;
		}
		super = _super;
		Time.timeScale = ((!fastForward) ? 1f : (super ? 20f : 10f));
	}

	public int CurrentSubstage()
	{
		int num = 0;
		if (gameState == GameState.boss)
		{
			return 4;
		}
		if (Player.epiphanyT > 0f)
		{
			return 3;
		}
		if (currentSegment > 10)
		{
			num++;
			if (currentSegment > 21)
			{
				num++;
			}
		}
		return num;
	}

	public void StartEndlessMode()
	{
		Player.LoseAllRunes();
		endlessLevel++;
		Data.saveFile.currentGameSave.goldenImpsBonus = 0;
		Player.CalculateTotalAmounts();
		FXManager.RemoveAllDamageZones();
		SoundManager.PlaySound("FinalBossLaugh");
		MessageUI.I.DisplayLevelTitle();
		CorridorManager.I.SetToRegular(0.5f);
		LevelManager.I.segmentCount = 0;
		LevelManager.I.GenerateInitialSegments();
		LevelManager.I.spawnedBoss = false;
		CameraMovement.I.StopAllShakes();
		ItemsUI.I.Display();
		OpponentsManager.I.ResetBossImps();
		CameraMovement.I.ShakeCamera(0.005f, 1f);
		CameraMovement.I.ShakeCamera(0.005f, 2f);
		currentSegment = 0;
		distanceTraveled = 0f;
		bossApproachingMult = 1f;
		bossDying = false;
		triviaUnlocked = false;
		itemUnlocked = false;
		bossDying = false;
		bossKillCount = 0;
		finalBossSecondPhase = false;
		bossKilled = false;
		bossT = 0f;
		currentBoss.Despawn();
		currentBoss = null;
		HealthUI.I.SetMain();
		MusicManager.I.Setup();
		Play();
	}

	public void StartForgiveness()
	{
		StartCoroutine(WaitThenStarForgiveness());
	}

	private IEnumerator WaitThenStarForgiveness()
	{
		yield return new WaitForSeconds(1.3f);
		gameState = GameState.forgive;
		ForgivenessManager.I.StartChoice();
	}
}
