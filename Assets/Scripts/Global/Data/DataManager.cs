using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    private const string SavegameFileName = "GameData_01.txt";

    private const int maxValue = 99999999;
    private const int maxLevelValue = 999;

    public static DataManager Instance { get; private set; }

#if UNITY_WEBGL && !UNITY_EDITOR
    // Defined in Assets/Plugins/WebGL/WebGLFileSync.jslib. Copies the in-memory
    // file system to the browser's IndexedDB so the save survives a page reload.
    [DllImport("__Internal")]
    private static extern void WebGLSyncFiles();
#endif

    private static void FlushSaveToBrowserStorage()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLSyncFiles();
#endif
    }

    [Serializable]
    public class GlobalData
    {
        [Header("Game Settings")]
        public int SoundValue = 1; // 0 = OFF; 1 = ON ;
        public int MusicValue = 1; // 0 = OFF; 1 = ON ;
        public int HapticsValue = 1; // 0 = OFF; 1 = ON ;
        public int LegalTermsAccepted = 0;
        public int NoAds = 0;
        public int InterstitialShowCount = 0;
        public int PurchasesRestored = 0;
        [Header("Game Data")]
        public int LevelIndex = 0;
        public int LevelVisualIndex = 0;
        public int Currency = 0;
        public int CharacterLevel = 0;
        public int CharacterUpgradeLevel = 0;
        public int CharacterProgressBarLevel = 0;
        public int VanLevel = 0;
        public int VanUpgradeLevel = 0;
        public float VanProgressBarLevel = 0;
        public int PlayedGameplayTutorial = 0;
        public int PlayedMainMenuTutorial = 0;
        public int FirstTimePlayed = 0;
        public int ShowedCoffeeIntro = 0;
        //Clothing Data
        public int[] CharacterClothesData = new int[5];
        //Locked Clothes
        public int[] CharacterLockedHats = new int[5];
        public int[] CharacterLockedGlasses = new int[5];
        public int[] CharacterLockedSuits = new int[5];
        public int[] CharacterLockedPants = new int[5];
        public int[] CharacterLockedShoes = new int[5];
        public int CurrentOutfitToUnlock = 0;
        //Places on the map
        public int HasLocations = 0; // Which map the fields below belong to, see LocationProgress
        public int CurrentJob = 0;
        public int[] JobWins = new int[0]; // Times each level was won
        public int[] LocationTake = new int[0]; // Money taken from each place
        public int[] OpenPlaces = new int[0]; // 1 for places that were open on the first map
        public int HintsShown = 0; // One bit for each hint about guards, cameras and sensors
        //The prisoner
        public int CrewFreed = 0;
        public int CrewSkills = 0; // One bit for each Crew.Skill
        //Stars, story and shop
        public int[] JobStars = new int[0]; // The stars of each level, see Stars
        public int PendingTalk = 0; // The job that still has to be talked about, plus one
        public int[] Gear = new int[0]; // How often each Gear was bought
        public int Decor = 0; // One bit for each thing bought for the hideout, see Decor
    }

    public GlobalData CurrentGlobalData;

    [HideInInspector] public bool DeletingData = false;

    private void Awake()
    {
        Application.targetFrameRate = 120;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        DontDestroyOnLoad(gameObject);

        InitDataManager();
    }

    public void InitDataManager()
    {
        DeletingData = false;

        LoadGlobalData();
        MakeRoomForFoundClothes();
        LocationProgress.Prepare(CurrentGlobalData);
        ApplyPreview();
        UnlockFirstClothes();
    }

    private void UnlockFirstClothes()
    {
        CurrentGlobalData.CharacterLockedHats[0] = 1;
        CurrentGlobalData.CharacterLockedGlasses[0] = 1;
        CurrentGlobalData.CharacterLockedSuits[0] = 1;
        CurrentGlobalData.CharacterLockedPants[0] = 1;
        CurrentGlobalData.CharacterLockedShoes[0] = 1;
    }

    // Saves from before the findable clothes have shorter lists.
    private void MakeRoomForFoundClothes()
    {
        Array.Resize(ref CurrentGlobalData.CharacterLockedHats, WardrobeCatalog.MaxPerCategory);
        Array.Resize(ref CurrentGlobalData.CharacterLockedGlasses, WardrobeCatalog.MaxPerCategory);
        Array.Resize(ref CurrentGlobalData.CharacterLockedSuits, WardrobeCatalog.MaxPerCategory);
        Array.Resize(ref CurrentGlobalData.CharacterLockedPants, WardrobeCatalog.MaxPerCategory);
        Array.Resize(ref CurrentGlobalData.CharacterLockedShoes, WardrobeCatalog.MaxPerCategory);
    }

    /// <summary>
    /// True when the page was opened with ?level=12 to look at one level, or with ?hideout=3
    /// to look at the hideout with three places finished.
    /// Nothing is saved in that case, so a player's real progress is safe.
    /// </summary>
    public bool IsPreview { get; private set; }
    public bool IsHideoutPreview { get; private set; }

    /// <summary>Starts over with an empty save. The settings stay as they are.</summary>
    public void ResetGame()
    {
        GlobalData old = CurrentGlobalData;

        CurrentGlobalData = new GlobalData
        {
            SoundValue = old.SoundValue,
            MusicValue = old.MusicValue,
            HapticsValue = old.HapticsValue,
            LegalTermsAccepted = old.LegalTermsAccepted,
            NoAds = old.NoAds,
            PurchasesRestored = old.PurchasesRestored
        };

        MakeRoomForFoundClothes();
        LocationProgress.Prepare(CurrentGlobalData);
        UnlockFirstClothes();
        LocationProgress.JustOpened = -1;
        Stars.Last = null;
        StoryCatalog.Reset();
        SaveGlobalData();
    }

    private static bool TryReadAddress(string key, out int number)
    {
        System.Text.RegularExpressions.Match match =
            System.Text.RegularExpressions.Regex.Match(Application.absoluteURL, "[?&]" + key + @"=(\d{1,2})(&|#|$)");

        number = match.Success ? int.Parse(match.Groups[1].Value) : 0;
        return match.Success;
    }

    private void ApplyPreview()
    {
        int level, placesDone;
        bool previewLevel = TryReadAddress("level", out level);
        IsHideoutPreview = TryReadAddress("hideout", out placesDone);

        if (!previewLevel && !IsHideoutPreview)
            return;

        IsPreview = true;
        level = Mathf.Clamp(level, 1, LevelCatalog.TotalLevels);

        CurrentGlobalData = new GlobalData();
        MakeRoomForFoundClothes();
        LocationProgress.Prepare(CurrentGlobalData);

        CurrentGlobalData.CurrentJob = level - 1;
        CurrentGlobalData.PlayedGameplayTutorial = level > 1 || IsHideoutPreview ? 1 : 0;
        CurrentGlobalData.PlayedMainMenuTutorial = 1;
        CurrentGlobalData.FirstTimePlayed = 1;

        for (int i = 0; i < Mathf.Min(placesDone, LocationCatalog.All.Length); ++i)
        {
            CurrentGlobalData.LocationTake[i] = LocationCatalog.All[i].Target;

            foreach (int job in LocationCatalog.All[i].Jobs)
            {
                CurrentGlobalData.JobWins[job] = 1;
                CurrentGlobalData.JobStars[job] = Stars.Done | (job % 3 == 0 ? Stars.Extra : 0) | (job % 2 == 0 ? Stars.Quiet : 0);
            }
        }

        if (IsHideoutPreview)
        {
            CurrentGlobalData.Currency = 1500;
            CurrentGlobalData.CrewFreed = CurrentGlobalData.JobWins[LevelCatalog.Prison];

            // &talk=17 looks as if level 17 was just done for the first time.
            int talk;

            if (TryReadAddress("talk", out talk))
            {
                CurrentGlobalData.PendingTalk = Mathf.Clamp(talk, 1, LevelCatalog.TotalLevels);
                Stars.Add(CurrentGlobalData.PendingTalk - 1, Stars.Done | Stars.Quiet, 480);
            }

            // &decor=all furnishes the garage.
            if (Application.absoluteURL.Contains("decor=all"))
                CurrentGlobalData.Decor = (1 << Decor.All.Length) - 1;
        }

        // &crew=all brings the prisoner along with everything he can learn.
        if (Application.absoluteURL.Contains("crew=all"))
        {
            CurrentGlobalData.CrewFreed = 1;

            foreach (Crew.Upgrade upgrade in Crew.Upgrades)
                CurrentGlobalData.CrewSkills |= 1 << (int)upgrade.Skill;
        }

        // ?level=12&clothes=all also fills the wardrobe.
        if (Application.absoluteURL.Contains("clothes=all"))
        {
            foreach (WardrobeCatalog.Piece piece in WardrobeCatalog.All)
                UnlockCharacterLockedClothes(piece.Category, piece.Index);
        }
    }

    #region Save/Load/Delete Data

    public void SaveGlobalData()
    {
        if (IsPreview)
            return;

        string jsonData = JsonUtility.ToJson(CurrentGlobalData);
        string jsonEncryptedAndSerialized = DataEncrypter.Encrypt(DataEncrypter.Serialize(jsonData));
        WriteToFile(jsonEncryptedAndSerialized);
    }

    private void LoadGlobalData()
    {
        string jsonData = ReadFromFile();
        CurrentGlobalData = new GlobalData();
        JsonUtility.FromJsonOverwrite(jsonData, CurrentGlobalData);
    }

    private static string SavegamePath()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Unity names persistentDataPath after the address of the build, and that address changes
        // with every update. A folder of our own keeps the progress.
        if (!Directory.Exists(WebSaveFolder))
        {
            string older = NewestWebSave();
            Directory.CreateDirectory(WebSaveFolder);

            if (older != null)
                File.Copy(older, WebSaveFolder + "/" + SavegameFileName);
        }

        return WebSaveFolder + "/" + SavegameFileName;
#else
        return Application.persistentDataPath + "/" + SavegameFileName;
#endif
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    private const string WebSaveRoot = "/idbfs";
    private const string WebSaveFolder = WebSaveRoot + "/EpicHeist";

    /// <summary>The last save made by a version from before the fixed folder.</summary>
    private static string NewestWebSave()
    {
        string newest = null;

        foreach (string folder in Directory.GetDirectories(WebSaveRoot))
        {
            string path = folder + "/" + SavegameFileName;

            if (File.Exists(path) && (newest == null || File.GetLastWriteTimeUtc(path) > File.GetLastWriteTimeUtc(newest)))
                newest = path;
        }

        return newest;
    }
#endif

    private void WriteToFile(string json)
    {
        string path = SavegamePath();
        FileStream fileStream = new FileStream(path, FileMode.Create);

        using (StreamWriter writer = new StreamWriter(fileStream))
        {
            writer.Write(json);
        }

        FlushSaveToBrowserStorage();
    }

    private string ReadFromFile()
    {
        string path = SavegamePath();
        if (File.Exists(path))
        {
            using (StreamReader reader = new StreamReader(path))
            {
                string json = reader.ReadToEnd();
                string jsonDecryptedAndDeserialized = DataEncrypter.Deserialize<string>(DataEncrypter.Decrypt(json));
                return jsonDecryptedAndDeserialized;
            }
        }
        else
        {
            Debug.LogWarning("Savegame file not found !");
            return string.Empty;
        }
    }

    public void DeleteAllData()
    {
        DeletingData = true;

        //DELETE GLOBAL DATA
        File.Delete(SavegamePath());
        FlushSaveToBrowserStorage();

#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();
#endif

        Destroy(gameObject);
    }

    #endregion

    public int RequestCharacterLevelIndex()
    {
        return CurrentGlobalData.CharacterLevel;
    }

    public int RequestCharacterProgressBar(bool updateProgress)
    {
        if (updateProgress)
        {
            ++CurrentGlobalData.CharacterProgressBarLevel;

            if (CurrentGlobalData.CharacterProgressBarLevel > 5)
            {
                CurrentGlobalData.CharacterProgressBarLevel = 0;
                ++CurrentGlobalData.CharacterLevel;

                if (CurrentGlobalData.CharacterLevel > maxLevelValue)
                    CurrentGlobalData.CharacterLevel = maxValue;
            }

            ++CurrentGlobalData.CharacterUpgradeLevel;

            if (CurrentGlobalData.CharacterUpgradeLevel > maxLevelValue)
                CurrentGlobalData.CharacterUpgradeLevel = maxValue;
        }

        return CurrentGlobalData.CharacterProgressBarLevel;
    }

    public int RequestCharacterLevelUpgradeIndex()
    {
        return CurrentGlobalData.CharacterUpgradeLevel;
    }

    public int RequestVanLevelIndex()
    {
        return CurrentGlobalData.VanLevel;
    }

    public float RequestVanProgressBar(bool updateProgress)
    {
        if(updateProgress)
        {
            CurrentGlobalData.VanProgressBarLevel += 0.2f;

            if (CurrentGlobalData.VanProgressBarLevel > 1f)
            {
                CurrentGlobalData.VanProgressBarLevel = 0f;
                ++CurrentGlobalData.VanLevel;

                if (CurrentGlobalData.VanLevel > maxLevelValue)
                    CurrentGlobalData.VanLevel = maxValue;
            }

            ++CurrentGlobalData.VanUpgradeLevel;

            if (CurrentGlobalData.VanUpgradeLevel > maxLevelValue)
                CurrentGlobalData.VanUpgradeLevel = maxValue;
        }

        return CurrentGlobalData.VanProgressBarLevel;
    }

    public int RequestVanLevelUpgradeIndex()
    {
        return CurrentGlobalData.VanUpgradeLevel;
    }

    public void UpdateCurrency(int value)
    {
        CurrentGlobalData.Currency += value;

        if (CurrentGlobalData.Currency > maxValue)
            CurrentGlobalData.Currency = maxValue;
    }

    public int ReturnCurrencyData()
    {
        return CurrentGlobalData.Currency;
    }

    public void UpdateCurrentOutfitToUnlockIndex()
    {
        ++CurrentGlobalData.CurrentOutfitToUnlock;
    }

    public int CurrentOutfitToUnlockIndex()
    {
        return CurrentGlobalData.CurrentOutfitToUnlock;
    }

    public void UnlockCharacterLockedClothes(int category, int index)
    {
        switch (category)
        {
            case 0:
                CurrentGlobalData.CharacterLockedHats[index] = 1;
                break;
            case 1:
                CurrentGlobalData.CharacterLockedGlasses[index] = 1;
                break;
            case 2:
                CurrentGlobalData.CharacterLockedSuits[index] = 1;
                break;
            case 3:
                CurrentGlobalData.CharacterLockedPants[index] = 1;
                break;
            case 4:
                CurrentGlobalData.CharacterLockedShoes[index] = 1;
                break;
        }
    }

    public int ReturnCharacterLockedStateClothes(int category, int index)
    {
        switch (category)
        {
            case 0:
                return CurrentGlobalData.CharacterLockedHats[index];
            case 1:
                return CurrentGlobalData.CharacterLockedGlasses[index];
            case 2:
                return CurrentGlobalData.CharacterLockedSuits[index];
            case 3:
                return CurrentGlobalData.CharacterLockedPants[index];
            case 4:
                return CurrentGlobalData.CharacterLockedShoes[index];
        }

        Debug.LogError("Something went wrong returning clothes lock state...");
        return -1;
    }

    public void UpdatePlayerDataOfItems(int itemType, int categoryType, int index)
    {
        switch (itemType)
        {
            case 0:
                CurrentGlobalData.CharacterClothesData[categoryType] = index;
                break;
            case 1:
                // create other category as first
                break;
        }
    }

    public int ReturnPlayerDataIndexOfItems(int itemType, int categoryType)
    {
        switch (itemType)
        {
            case 0:
                return CurrentGlobalData.CharacterClothesData[categoryType];
            case 1:
                return -1; // create other category as first
        }

        return -1;
    }

    public void UpdateLevel()
    {
        ++CurrentGlobalData.LevelVisualIndex;
        ++CurrentGlobalData.LevelIndex;
        ++CurrentGlobalData.JobWins[CurrentGlobalData.CurrentJob];
    }

    public int ReturnCurrentLevelIndex()
    {
        return CurrentGlobalData.CurrentJob;
    }

    public int ReturnCurrentLevelVisualIndex()
    {
        return CurrentGlobalData.LevelVisualIndex + 1;
    }

    private void OnApplicationQuit()
    {
        if (DeletingData == true)
            return;

        SaveGlobalData();
    }

    private void OnApplicationFocus(bool focus)
    {
        if (DeletingData == true)
            return;

        if (!focus)
        {
            SaveGlobalData();
        }
    }

    private void OnApplicationPause(bool pause)
    {
        if (DeletingData == true)
            return;

        if (pause)
        {
            SaveGlobalData();
        }
    }
}
