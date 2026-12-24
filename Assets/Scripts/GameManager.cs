using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using MoreMountains.NiceVibrations;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static event Action OnCopsTillArriveEvent;
    public static event Action OnObjectiveAccomplishedEvent;
    public static event Action OnTakeOffEvent;
    public static event Action OnReviveEvent;
    public static event Action OnCameraAndMotionAlerted;
    public static event Action OnEngageWithCarryOrDrag;

    [Header("Game settings")]
    public float TimeTillCopsCall = 90f; //seconds
    public float TimeTillCopsArrive = 10f; //seconds
    [SerializeField] private int vanBaseCapacity = 3;

    [Header("Game components")]
    public PlayerController PlayerScript;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private DOTweenAnimation vanLeavingAnim;

    [Header("GAME UI")]
    [SerializeField] private GameObject tapToPlayText;
    [SerializeField] private Button tapToPlayButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button homeButton;
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private DOTweenAnimation currencyIconAnim;
    [SerializeField] private TextMeshProUGUI currencyLostText;
    [SerializeField] private GameObject joystickObject;
    [SerializeField] private Transform moneyIconIndicator;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI objStealedCountText;
    [SerializeField] private DOTweenAnimation objStealedCountAnim;
    [SerializeField] private DOTweenAnimation noiseBarAnim;
    [SerializeField] private TextMeshProUGUI statusBarText;
    [SerializeField] private Image getawayLoading;
    [SerializeField] private HelpTipScript helpTipScript;
    [Header("Popups")]
    [SerializeField] private GameObject consentCanvasObj;
    [SerializeField] private GenericPopupScript optionsPopupScript;
    [SerializeField] private GameObject gameCanvasObj;
    [SerializeField] private ItemsLootedPopupScript itemsListPopupScript;
    [SerializeField] private GameWonPopupManager gameWonPopupManagerScript;
    [SerializeField] private GameOverPopupManager gameOverPopupManagerScript;
    [SerializeField] private InteractionPopup interactionPopupScript;
    [SerializeField] private MoneyPopupManage moneyPopupScript;
    [Header("Game bar")]
    [SerializeField] GameObject[] allGameBarIcons;
    [SerializeField] private Image timerFillImage;
    [SerializeField] private Image gameplayTimerIconImage;
    [SerializeField] private Color timerStartColor;
    [SerializeField] private Color timerEndColor;


    // Coffee quietens the house a lot, but only holds the cops up for this many seconds once they
    // are on their way.
    private const float maxCopsBreak = 10f;

    private bool gameOver = false;
    private float getawayTimer = 0f;

    private int vanMaxObjCapacity;

    private float gameplayTimer;
    private float timerFillImageValue;

    // The time the cops still need. It only ever goes down, and the bar shows nothing else.
    private float copsTimeLeft, copsTimeFull, copsBreak;
    private Coroutine copsAlarmCo;

    private bool copsArrivingCo = false;
    [HideInInspector] public bool CopsArrivingTimer = false;
    private bool isInGameplay = false;
    [HideInInspector] public bool IsOnGetawayTrigger = false;
    private bool objectiveCompleted = false;
    private bool vanRanOutOfSpace = false;
    private bool handTipClosed;

    private int currentObjCount = 0;
    private float slowDownTimeUpgrade = 0f;
    private float coffeeShare = 1f;

    // Beginners get more time to run.
    private const float firstEscapeTime = 18f;
    private Coroutine bonusTimeCo;

    // Every character upgrade lets the player make this much more noise.
    public const float SilencePerUpgrade = 0.025f;

    //currency anim
    private float gatheredCurrencyCounter = 0;
    private float currentAnimatedCurrency = 0;
    private float finalAnimatedCurrency = 0;
    private Coroutine animateCurrencyCountCo;
    private float animatedCurrencyTransParam;

    private Transform[] sleepyManPathPoints;

    //count on how much money player has made in this level (pickable)
    private int gatheredFromPickable = 0;
    private int levelIndex = 0;
    private int moneyAtStart = 0;
    private bool jobWon = false;
    private bool prisonerInVan = false;
    private bool driverUsed = false;

    // The three stars at the top of the screen, see Stars.
    private const int mostExtraNeeded = 2;
    private Image[] starRow;
    private int shownStars;
    private int itemsForExtra;
    private bool alarmWentOff = false;

    private bool applyingBonusTime = false;

    private void Awake()
    {
        Instance = this;

        tapToPlayButton.onClick.AddListener(() => {

            if (!isInGameplay && !gameOver)
                StartGame();

        });

        settingsButton.onClick.AddListener(() => {

            optionsPopupScript.OpenWindow();
            Time.timeScale = 0f;
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        homeButton.onClick.AddListener(() => {
         
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            GoToMainMenu();

        });
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 1)
            vanMaxObjCapacity = vanBaseCapacity + (2 * DataManager.Instance.RequestVanLevelIndex());
        else
            vanMaxObjCapacity = 2;

        slowDownTimeUpgrade = 1f + DataManager.Instance.RequestCharacterLevelUpgradeIndex() * SilencePerUpgrade + Crew.ExtraSilence + Gear.ExtraSilence;

        UpdateCurrency(0);

        levelIndex = DataManager.Instance.ReturnCurrentLevelIndex();
        moneyAtStart = DataManager.Instance.ReturnCurrencyData();
        levelText.text = LocationCatalog.All[LocationCatalog.IndexOfJob(levelIndex)].Name;

        if (LevelCatalog.IsBuilding(levelIndex))
            LoadBuilding();
        else if (LevelCatalog.IsComposed(levelIndex))
            LevelComposer.Build(LevelCatalog.Get(levelIndex));
        else
            Instantiate(Resources.Load(ConstantStrings.LevelPathString + (levelIndex + 1).ToString()));

        if (levelIndex == 0)
            TimeTillCopsArrive = firstEscapeTime;

        TimeTillCopsArrive += Crew.ExtraEscapeTime;

        HideClothes();

        if (PreviewTools.IsCalm)
            gameObject.AddComponent<PreviewTools>();

        if (Crew.Has(Crew.Skill.Lookout))
            GuardRoutes.Create();

        Speech.Create(gameCanvasObj.transform, mainCamera);
        gameObject.AddComponent<Banter>();

        ObjectivesManager.Instance.InitObjectiveManager(levelIndex);
        SetNoiseBudget();
        PrepareStars();
        UpdateObjectiveAndObjCount(0, -2);

        // The pictures of a comic that comes right after this job can load meanwhile.
        if (DataManager.Instance.CurrentGlobalData.JobWins[levelIndex] == 0)
            Comic.Prepare(StoryCatalog.ComicAfter(levelIndex));

        if(DataManager.Instance.CurrentGlobalData.MusicValue == 1)
            SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusic);

        //if(DataManager.Instance.CurrentGlobalData.LegalTermsAccepted == 0)
        //    consentCanvasObj.SetActive(true);
    }

    /// <summary>True from the first step until the van leaves or the cops win.</summary>
    public bool IsInGameplay { get { return isInGameplay; } }

    /// <summary>How close the cops are to being called, 0 to 1.</summary>
    public float NoiseLevel { get { return copsArrivingCo ? 1f : gameplayTimer / TimeTillCopsCall; } }

    private void LoadBuilding()
    {
        Building building = Building.Create(LevelCatalog.BuildingName(levelIndex));

        if (building.EscapeTime > 0f)
            TimeTillCopsArrive = building.EscapeTime;
    }

    // The coffee was made for the time set in the scene, so it takes the same part of the bar as before.
    private void SetNoiseBudget()
    {
        float budget = NoiseBudget.Measure(vanBaseCapacity, LocationCatalog.ProgressOf(levelIndex));

        if (budget <= 0f)
            return;

        coffeeShare = budget / TimeTillCopsCall;
        TimeTillCopsCall = budget;
    }

    private void HideClothes()
    {
        // The first level is the tutorial, keep it simple.
        if (levelIndex == 0)
            return;

        int floors = Building.Current != null ? Building.Current.Landings.Count + 1 : 1;

        for (int floor = 0; floor < floors; ++floor)
        {
            WardrobeCatalog.Piece piece = WardrobeCatalog.PieceFor(levelIndex, floor);
            Vector3 spot;

            if (piece == null || !HidingSpots.TryFind(levelIndex, floor, out spot))
                continue;

            // ?level=12&clothes=door puts them just inside the front door, to try picking them up.
            if (DataManager.Instance.IsPreview && Application.absoluteURL.Contains("clothes=door"))
            {
                spot = HidingSpots.Reachable()[floor * 12];
                ClothesFind.Create(piece, spot, 0);
            }
            else
            {
                ClothesFind.Create(piece, spot, floor);
            }

            if (DataManager.Instance.IsPreview)
                Debug.Log("Hidden here: " + piece.Name + " at " + spot + " on floor " + floor);
        }

        if (DataManager.Instance.IsPreview)
            HidingSpots.LogLoot();
    }

    private void PrepareStars()
    {
        int wanted = ObjectivesManager.Instance.ItemsForVan;
        itemsForExtra = wanted + Mathf.Clamp(vanMaxObjCapacity - wanted, 1, mostExtraNeeded);

        starRow = Stars.Row(gameCanvasObj.transform, new Vector2(0.5f, 1f), new Vector2(0f, -56f), 40f, 6f);
        shownStars = CurrentStars;
        Stars.Show(starRow, shownStars);
    }

    /// <summary>The stars the job would earn if the van left now.</summary>
    private int CurrentStars
    {
        get
        {
            return (objectiveCompleted ? Stars.Done : 0)
                | (currentObjCount >= itemsForExtra ? Stars.Extra : 0)
                | (alarmWentOff ? 0 : Stars.Quiet);
        }
    }

    private void UpdateStars()
    {
        if (starRow == null || shownStars == CurrentStars)
            return;

        int changed = shownStars ^ CurrentStars;
        shownStars = CurrentStars;
        Stars.Show(starRow, shownStars);

        for (int i = 0; i < starRow.Length; ++i)
        {
            if ((changed & Stars.Order[i]) != 0)
                starRow[i].transform.DOPunchScale(Vector3.one * 0.7f, 0.5f, 4);
        }
    }

    /// <summary>Shows a short message in the middle of the screen for a few seconds.</summary>
    public void ShowToast(string message, float height = 110f)
    {
        TextMeshProUGUI toast = Instantiate(levelText, gameCanvasObj.transform);
        RectTransform rect = toast.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, height);
        rect.sizeDelta = new Vector2(340f, 90f);

        toast.text = message;
        toast.enableAutoSizing = true;
        toast.fontSizeMin = 14f;
        toast.fontSizeMax = 32f;

        rect.localScale = Vector3.zero;
        rect.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        Destroy(toast.gameObject, 3f);
    }

    private void Update()
    {
        if (isInGameplay)
        {
            if (!CopsArrivingTimer)
            {
                if (!copsArrivingCo)
                    OnGameplayTimer();
            }
            else
            {
                if(!IsOnGetawayTrigger)
                    OnCopsArrivingTimer();
            }

            if (IsOnGetawayTrigger && objectiveCompleted)
                OnGetawayCountDown();
        }

        if (!handTipClosed)
        {
            if (Input.GetKey(KeyCode.Mouse0) || PlayerController.IsKeyboardMoveHeld())
            {
                if (!isInGameplay)
                    StartGame();

                handTipClosed = true;
            }
        }
    }

    public void StartGame()
    {
        if(helpTipScript != null)
            helpTipScript.CloseCoroutineAndDestroy();

        tapToPlayText.SetActive(false);

        gameOver = false;
        isInGameplay = true;
        CopsArrivingTimer = false;
        copsArrivingCo = false;

        TogglePlayerInput(true);

        if (GameAnalyticsManager.Instance != null)
            GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Start, DataManager.Instance.ReturnCurrentLevelVisualIndex());

        Debug.LogError("Game Started");
    }

    /// <summary>The prisoner reached the van: that was the goal.</summary>
    public void OnPrisonerInVan()
    {
        prisonerInVan = true;
        UpdateObjectiveAndObjCount(0, LootCatalog.Prisoner);
    }

    public void GameWon()
    {
        jobWon = true;

        isInGameplay = false;
        IsOnGetawayTrigger = false;

        TogglePlayerInput(false);
        PlayerScript.gameObject.SetActive(false);

        OnTakeOffEvent.Invoke();
        objStealedCountText.gameObject.SetActive(false);

        gameCanvasObj.SetActive(false);

        StartCoroutine(OnGameWonCo());

        if(DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 1)
            DataManager.Instance.UpdateLevel();

        if (GameAnalyticsManager.Instance != null)
            GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Complete, DataManager.Instance.ReturnCurrentLevelVisualIndex());

        SoundManager.Instance.PlaySound(SoundManager.SoundType.WinSound);

        if (DataManager.Instance.CurrentGlobalData.MusicValue == 1)
        {
            SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusic);
            SoundManager.Instance.SetMusicVolume(0.65f);
        }

        Debug.LogError("Game Won");
    }

    private IEnumerator OnGameWonCo()
    {
        vanLeavingAnim.DOPlay();

        yield return new WaitForSeconds(1.65f);

        // A lucky hat or a prisoner is not for sale, so there may be nothing to sell.
        if (gameWonPopupManagerScript.AllLootedItemsIndex.Count == 0)
        {
            GoToMainMenu();
            yield break;
        }

        gameWonPopupManagerScript.OnInitLootedItems(true);
        itemsListPopupScript.ToggleWindow(true);

        if (DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 0)
            GameplayTutorialManager.Instance.OpenThirdPhase();

        yield return null;
    }

    public void GameOver()
    {
        if (gameOver)
            return;

        MMVibrationManager.ContinuousHaptic(0.5f, 0.5f, 0.5f, HapticTypes.MediumImpact);

        TogglePlayerInput(false);

        gameplayTimer = 0;
        isInGameplay = false;
        IsOnGetawayTrigger = false;

        gameOverPopupManagerScript.ToggleWindow(true, currentObjCount <= 0, vanRanOutOfSpace);

        //show items lost
        if(currentObjCount > 0)
        {
            itemsListPopupScript.ToggleWindow(true);
            gameWonPopupManagerScript.OnInitLootedItems(false);
        }

        gameCanvasObj.SetActive(false);

        Debug.LogError("Game Over");

        if(GameAnalyticsManager.Instance != null)
            GameAnalyticsManager.Instance.LogLevelEvent(GameAnalyticsSDK.GAProgressionStatus.Fail, DataManager.Instance.ReturnCurrentLevelVisualIndex());

        SoundManager.Instance.PlaySound(SoundManager.SoundType.FailSound);

        gameOver = true;
    }

    private void OnGameplayTimer()
    {
        //gameplayTimer += PlayerScript.IsWalking() && isMakingNoise ? (Time.deltaTime / (noiseParameter / 1.5f)) / slowDownTimeUpgrade : 0f;

        if (gameplayTimer >= TimeTillCopsCall)
        {
            // Lower than usual: everybody starts shouting in the middle of the screen now.
            ShowToast("Too loud! Upgrade your character to be quieter.", -250f);
            OnCopsArriving();
            return;
        }

        timerFillImageValue = gameplayTimer / TimeTillCopsCall;
        timerFillImage.color = Color.Lerp(timerStartColor, timerEndColor, timerFillImageValue);
        gameplayTimerIconImage.color = Color.Lerp(timerStartColor, timerEndColor, timerFillImageValue);
        timerFillImage.fillAmount = timerFillImageValue;
    }

    public void TogglePlayerInput(bool active)
    {
        PlayerScript.ToggleInput(active);
        joystickObject.SetActive(active);
    }

    public void UpdateNoiseMeeter(float value)
    {
        if (copsArrivingCo)
            return;

        gameplayTimer += (Time.deltaTime / value) / slowDownTimeUpgrade;
    }

    public void OnCopsArriving()
    {
        // The alarm goes off once. A motion sensor that was already counting used to set it off
        // again, which put the time back and made the bar climb instead of running out.
        if (!isInGameplay || copsArrivingCo || CopsArrivingTimer)
            return;

        if (bonusTimeCo != null)
        {
            StopCoroutine(bonusTimeCo);
            bonusTimeCo = null;
            applyingBonusTime = false;
        }

        alarmWentOff = true;
        UpdateStars();

        MMVibrationManager.ContinuousHaptic(0.5f, 0.5f, 0.5f, HapticTypes.MediumImpact);

        gameplayTimer = 0;
        timerFillImage.color = timerEndColor;

        if (DataManager.Instance.CurrentGlobalData.MusicValue == 1)
        {
            SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusicAlert);
            SoundManager.Instance.SetMusicVolume(0.65f);
        }

        SoundManager.Instance.PlaySound(SoundManager.SoundType.FailSound);

        ToggleNoiseBar(true);

        copsTimeFull = copsTimeLeft = TimeTillCopsArrive;
        copsBreak = 0f;

        if (copsAlarmCo != null)
            StopCoroutine(copsAlarmCo);

        copsAlarmCo = StartCoroutine(OnCopsArrivingTimerCo());

        if(OnCameraAndMotionAlerted != null)
            OnCameraAndMotionAlerted.Invoke();
    }

    private IEnumerator OnCopsArrivingTimerCo()
    {
        copsArrivingCo = true;

        statusBarText.text = ConstantStrings.CopsIncomingString;
        timerFillImageValue = 1f;
        timerFillImage.fillAmount = 1f;

        allGameBarIcons[0].SetActive(false);
        allGameBarIcons[1].SetActive(true);
        allGameBarIcons[1].transform.DOPunchScale(Vector3.one * 0.4f, 0.4f, 4);

        yield return new WaitForSeconds(0.4f);

        CopsArrivingTimer = true;

        if(OnCopsTillArriveEvent != null)
            OnCopsTillArriveEvent.Invoke();

        yield return null;
    }

    private void OnCopsArrivingTimer()
    {
        // The cops stopped for a coffee, the bar waits with them.
        if (copsBreak > 0f)
        {
            copsBreak -= Time.deltaTime;
            return;
        }

        copsTimeLeft -= Time.deltaTime;

        if (copsTimeLeft <= 0f)
        {
            if (!driverUsed && Crew.Has(Crew.Skill.Driver))
            {
                driverUsed = true;
                OnPlayerRevive();
                ShowToast(Crew.Name + " pulled you out!\nOne more chance.");
                return;
            }

            GameOver();
            return;
        }

        timerFillImageValue = copsTimeLeft / copsTimeFull;
        timerFillImage.fillAmount = timerFillImageValue;
    }

    public void OnInteractionPopup(bool startAnim, float maxTime = 0f, Vector3 pos = default)
    {
        if(startAnim)
        {
            interactionPopupScript.gameObject.SetActive(true);
            interactionPopupScript.PlayTimerAnimation(maxTime);

            var canvasPos = mainCamera.WorldToScreenPoint(pos);
            interactionPopupScript.transform.position = canvasPos;
        }
        else
        {
            interactionPopupScript.gameObject.SetActive(false);
        }
    }

    private void OnGetawayCountDown()
    {
        getawayTimer += Time.deltaTime;
        getawayLoading.fillAmount = getawayTimer / 2f;

        if(getawayTimer >= 2f)
        {
            getawayLoading.fillAmount = 1f;
            GameWon();
        }
    }

    public void OnStopGetaway()
    {
        IsOnGetawayTrigger = false;
        getawayTimer = 0f;
        getawayLoading.fillAmount = 0f;
    }

    public void UpdatePlayerSpeed(float moveMulti)
    {
        PlayerScript.MoveSpeedMulti = moveMulti;
    }

    public Camera RequestMainCamera()
    {
        return mainCamera;
    }

    public void UpdateObjectiveAndObjCount(int objCountAddValue, int itemLootedIndex)
    {
        currentObjCount += objCountAddValue;
        objStealedCountText.text = currentObjCount.ToString() + "/" + vanMaxObjCapacity.ToString();

        if(objCountAddValue > 0)
        {
            objStealedCountText.gameObject.SetActive(false);
            objStealedCountText.gameObject.SetActive(true);
        }

        objectiveCompleted = ObjectivesManager.Instance.UpdateObjective(itemLootedIndex);

        UpdateStars();

        if (objectiveCompleted)
        {
            OnObjectiveAccomplishedEvent.Invoke();
            StartCoroutine(OnObjectiveCompleteVibCo());
        }

        vanRanOutOfSpace = ObjectivesManager.Instance.NoMoreSpaceForReqieredItems(vanMaxObjCapacity - currentObjCount);

        if (vanRanOutOfSpace)
        {
            GameOver();        
        }
        else
        {
            if (currentObjCount >= vanMaxObjCapacity)
            {
                getawayTimer = 2f;
                GameWon();
            }
        }
    }

    public void UpdateCurrency(int value, bool animPopup = true)
    {
        if (value == 0)
        {
            gatheredCurrencyCounter = DataManager.Instance.ReturnCurrencyData();
            UpdateCurrencyText(DataManager.Instance.ReturnCurrencyData());
        }
        else
        {
            gatheredFromPickable += value;

            DataManager.Instance.UpdateCurrency(value);

            finalAnimatedCurrency = DataManager.Instance.ReturnCurrencyData();

            if (animPopup)
                moneyPopupScript.StartCounting(value);

            if (animateCurrencyCountCo != null)
                StopCoroutine(animateCurrencyCountCo);

            animateCurrencyCountCo = StartCoroutine(AnimateCurrencyCountCo(animPopup));
        }
    }

    private IEnumerator AnimateCurrencyCountCo(bool waitWorAnim)
    {
        if(waitWorAnim)
            yield return new WaitForSecondsRealtime(1f);

        while(animatedCurrencyTransParam < 1f)
        {
            animatedCurrencyTransParam += Time.unscaledDeltaTime * 1.5f;

            currentAnimatedCurrency = Mathf.Lerp(gatheredCurrencyCounter, finalAnimatedCurrency, animatedCurrencyTransParam);

            UpdateCurrencyText((int)currentAnimatedCurrency);
            yield return null;
        }

        gatheredCurrencyCounter = finalAnimatedCurrency;
        currentAnimatedCurrency = finalAnimatedCurrency;
        UpdateCurrencyText(DataManager.Instance.ReturnCurrencyData());
        animatedCurrencyTransParam = 0f;

        yield return null;
    }

    private void UpdateCurrencyText(int value)
    {
        currencyText.text = value.ToString();
    }

    public void UpdateLootedItems(int index)
    {
        MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);
        gameWonPopupManagerScript.AllLootedItemsIndex.Add(index);
    }

    public void PlayMoneyIconAnim()
    {
        currencyIconAnim.DORewind();
        currencyIconAnim.DOPlay();
    }

    public Vector3 ReturnMoneyIndicatorPos()
    {
        return moneyIconIndicator.position;
    }

    public void EngageWithCarryOrDrag()
    {
        OnEngageWithCarryOrDrag.Invoke();
    }

    public void OnPlayerRevive()
    {
        OnReviveEvent.Invoke();

        gameCanvasObj.SetActive(true);

        gameOverPopupManagerScript.ToggleWindow(false, false, false);
        itemsListPopupScript.ToggleWindow(false);

        // The cops know about the job already, so they are on their way again at once.
        TimeTillCopsArrive = Mathf.Max(20f, TimeTillCopsArrive);
        StartGame();
        OnCopsArriving();
    }

    public void OnBonusTime(float value)
    {
        value *= Gear.Coffee;
        SoundManager.Instance.PlaySound(SoundManager.SoundType.CoffeeSound);

        if (copsArrivingCo || CopsArrivingTimer)
        {
            copsBreak += Mathf.Min(value, maxCopsBreak);
            ShowToast("The cops stopped for coffee!");
            return;
        }

        if (bonusTimeCo != null)
            StopCoroutine(bonusTimeCo);

        bonusTimeCo = StartCoroutine(ApplyBonusTimeCo(gameplayTimer - value * coffeeShare));
    }

    private IEnumerator ApplyBonusTimeCo(float totalValue)
    {
        ToggleNoiseBar(true);
        applyingBonusTime = true;

        float initialGameplayTimer = gameplayTimer;
        float transParameter = 0f;

        // Noise made meanwhile adds to the timer, so go by the animation and not by the timer.
        while (transParameter < 1f)
        {
            transParameter += Time.deltaTime * 2f;
            gameplayTimer = Mathf.Lerp(initialGameplayTimer, totalValue, transParameter);

            if (gameplayTimer < 0f)
            {
                yield return new WaitForSeconds(0.5f);
                applyingBonusTime = false;
                ToggleNoiseBar(false);
                gameplayTimer = 0f;
                yield break;
            }

            yield return null;
        }

        yield return new WaitForSeconds(0.5f);
        applyingBonusTime = false;
        ToggleNoiseBar(false);

        yield return null;
    }

    public void GoToMainMenu()
    {
        if (jobWon)
        {
            jobWon = false;

            if (prisonerInVan)
                DataManager.Instance.CurrentGlobalData.CrewFreed = 1;

            int money = DataManager.Instance.ReturnCurrencyData() - moneyAtStart;
            LocationProgress.AddTake(levelIndex, money);
            Stars.Add(levelIndex, CurrentStars | Stars.Done, money);

            if (DataManager.Instance.CurrentGlobalData.JobWins[levelIndex] == 1)
                DataManager.Instance.CurrentGlobalData.PendingTalk = levelIndex + 1;

            DataManager.Instance.SaveGlobalData();
        }

        SceneManager.LoadScene("MainMenu");
    }

    public void SubscribeToPathPoints(Transform[] allPathPoints)
    {
        sleepyManPathPoints = allPathPoints;
    }

    public Vector3[] RequestAllPathPoints()
    {
        Vector3[] pointsToVector = new Vector3[sleepyManPathPoints.Length];

        for(int i = 0; i < sleepyManPathPoints.Length; ++i)
        {
            pointsToVector[i] = sleepyManPathPoints[i].position;
        }

        return pointsToVector;
    }

    public void OnWithdrawConsent()
    {
        consentCanvasObj.SetActive(true);
    }

    private IEnumerator OnObjectiveCompleteVibCo()
    {
        MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);

        yield return new WaitForSecondsRealtime(0.15f);

        MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);

        yield return null;
    }

    public void OnLoseMoneyProgress()
    {
        if (gatheredFromPickable == 0)
        {
            GoToMainMenu();
        }
        else
        {
            StartCoroutine(OnLoseMoneyProgressCo());
        }
    }

    private IEnumerator OnLoseMoneyProgressCo()
    {
        currencyLostText.text = "- " + gatheredFromPickable.ToString();
        currencyLostText.gameObject.SetActive(true);

        UpdateCurrency(-gatheredFromPickable, false);

        yield return new WaitForSecondsRealtime(2f);

        GoToMainMenu();

        yield return null;
    }

    public bool CanLeaveWithCar()
    {
        return objectiveCompleted == true && PlayerScript.IsCarrying == false;
    }

    public void ToggleNoiseBar(bool active)
    {
        if(!copsArrivingCo && !CopsArrivingTimer && !applyingBonusTime)
        {
            if (!noiseBarAnim.gameObject.activeInHierarchy)
                noiseBarAnim.gameObject.SetActive(true);

            if (PlayerScript.IsCarrying)
            {
                noiseBarAnim.DORewind();
            }
            else
            {
                if(active)
                {
                    noiseBarAnim.DORewind();
                }
                else
                {
                    noiseBarAnim.DORestart();
                }
            }
        }
    }

    private void OnDestroy()
    {
        OnCopsTillArriveEvent = null;
        OnObjectiveAccomplishedEvent = null;
        OnTakeOffEvent = null;
        OnReviveEvent = null;
        OnCameraAndMotionAlerted = null;
        OnEngageWithCarryOrDrag = null;
    }
}
