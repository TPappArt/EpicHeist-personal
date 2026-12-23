using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }

    [Header("General")]
    [SerializeField] private TextMeshProUGUI currencyText;
    [SerializeField] private TextMeshProUGUI heistLevelText;
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button clothesButton;
    [SerializeField] private GameObject consentCanvasObj;
    [SerializeField] private GenericPopupScript optionsPopupScript;
    [SerializeField] private AllVansScript allVansScript;
    [SerializeField] private ShopUiPanel shopUiPanelScript;
    [SerializeField] private NewCharacterUnlockedScreen newCharacterUnlockedScreen;
    public PlayerItemsManager PlayerItemsManager;
    [SerializeField] private GameObject[] allObjsToDisableOnChangeClothes;
    [Header("Upgrades")]
    [SerializeField] private TextMeshProUGUI characterLevelText;
    [SerializeField] private int characterUpgradeBasePrice = 250;
    [SerializeField] private Button characterUpgradeButton;
    [SerializeField] private TextMeshProUGUI characterUpgradePriceText;
    [SerializeField] private CharacterProgressBar characterProgressBar;
    [SerializeField] private TextMeshProUGUI vanLevelText;
    [SerializeField] private int vanUpgradeBasePrice = 250;
    [SerializeField] private Button vanUpgradeButton;
    [SerializeField] private TextMeshProUGUI vanUpgradePriceText;
    [SerializeField] private VanProgressBar vanProgressBar;
    [Header("Rewards")]
    [SerializeField] private int rewardForCharLvlUp;
    [SerializeField] private TextMeshProUGUI rewardForCharLvlUpText;
    [SerializeField] private int rewardForVanLvlUp;
    [SerializeField] private TextMeshProUGUI rewardForVanLvlUpText;

    private float gatheredCurrencyCounter = 0;
    private float currentAnimatedCurrency = 0;
    private float finalAnimatedCurrency = 0;
    private Coroutine animateCurrencyCountCo;
    private float animatedCurrencyTransParam;
    private int characterUpgradeFinalPrice;
    private int vanUpgradeFinalPrice;
    private Hideout hideout;

    public GameObject VanObject { get { return allVansScript.gameObject; } }

    private void Awake()
    {
        Instance = this;

        playButton.onClick.AddListener(() => {

            hideout.OpenMap();

        });

        characterUpgradeButton.onClick.AddListener(() => {

            OnUpgradeCharacter();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        vanUpgradeButton.onClick.AddListener(() => {

            OnUpgradeVan();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        settingsButton.onClick.AddListener(() => {

            optionsPopupScript.OpenWindow();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        clothesButton.onClick.AddListener(() => {

            shopUiPanelScript.OpenShop(0);
            // sound button is on that function

        });

        Time.timeScale = 1f;
    }

    private void Start()
    {
        UpdateCurrency(0);
        UpdateLevelText();

        OnUpdateUpgradeCharPriceText();
        OnUpdateUpgradeVanPriceText();

        Image panel = shopUiPanelScript.transform.Find("ClothesListObj/ClothesList").GetComponent<Image>();
        Speech.Create(playButton.transform.parent, Camera.main);
        hideout = Hideout.Create(this, new MenuUi(playButton.transform.parent, heistLevelText, playButton, panel));
        MenuUi.SetLabel(playButton, "Pick a job");

        if (DataManager.Instance.CurrentGlobalData.MusicValue == 1)
            SoundManager.Instance.PlayMusic(SoundManager.MusicType.MainMenuMusic);

        //if (DataManager.Instance.CurrentGlobalData.LegalTermsAccepted == 0)
        //    consentCanvasObj.SetActive(true);
    }

    private void UpdateCurrency(int value)
    {
        if (value == 0)
        {
            gatheredCurrencyCounter = DataManager.Instance.ReturnCurrencyData();
            UpdateCurrencyText(DataManager.Instance.ReturnCurrencyData());
        }
        else
        {
            DataManager.Instance.UpdateCurrency(value);

            finalAnimatedCurrency = DataManager.Instance.ReturnCurrencyData();

            if (animateCurrencyCountCo != null)
                StopCoroutine(animateCurrencyCountCo);

            animateCurrencyCountCo = StartCoroutine(AnimateCurrencyCountCo());
        }
    }

    private IEnumerator AnimateCurrencyCountCo()
    {
        while (animatedCurrencyTransParam < 1f)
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

    private void UpdateLevelText()
    {
        int opened = LocationProgress.JustOpened;
        MenuUi.Fit(heistLevelText, heistLevelText.fontSize);
        heistLevelText.text = opened >= 0 ? (LocationCatalog.All[opened].IsSideJob ? Crew.Name + " needs a favour:\n" : "New on the map:\n") + LocationCatalog.All[opened].Name : "The Hideout";
    }

    /// <summary>Hides everything of the menu but the money and the settings, for the map.</summary>
    public void ShowMenu(bool visible)
    {
        heistLevelText.gameObject.SetActive(visible);
        playButton.gameObject.SetActive(visible);
        clothesButton.gameObject.SetActive(visible);
        characterUpgradeButton.transform.parent.gameObject.SetActive(visible);
        vanUpgradeButton.transform.parent.gameObject.SetActive(visible);

        // The first object is the canvas itself, the others are the level signs in the scene.
        for (int i = 1; i < allObjsToDisableOnChangeClothes.Length; ++i)
            allObjsToDisableOnChangeClothes[i].SetActive(visible);
    }

    /// <summary>Pays for something in the hideout, if there is enough money.</summary>
    public bool TryPay(int price)
    {
        if (DataManager.Instance.ReturnCurrencyData() < price)
            return false;

        UpdateCurrency(-price);
        CheckUpgradeAvailability();
        return true;
    }

    public void OnUpgradeCharacter()
    {
        int characterProgressBarIndex = DataManager.Instance.RequestCharacterProgressBar(false);

        if(characterProgressBarIndex == 5)
        {
            rewardForCharLvlUpText.text = "+" + rewardForCharLvlUp + ConstantStrings.MoneyIconString;
            rewardForCharLvlUpText.gameObject.SetActive(true);
            UpdateCurrency(rewardForCharLvlUp);
        }

        characterProgressBar.UpdateProgressBar(DataManager.Instance.RequestCharacterProgressBar(true));
        UpdateCurrency(-characterUpgradeFinalPrice);
        OnUpdateUpgradeCharPriceText();

        CheckForNewOutfit();
        DataManager.Instance.SaveGlobalData();
    }

    public void OnUpgradeVan()
    {
        float vanProgressBarValue = DataManager.Instance.RequestVanProgressBar(false);

        if(vanProgressBarValue == 1f)
        {
            rewardForVanLvlUpText.text = "+" + rewardForVanLvlUp + ConstantStrings.MoneyIconString;
            rewardForVanLvlUpText.gameObject.SetActive(true);
            UpdateCurrency(rewardForVanLvlUp);
        }

        vanProgressBar.UpdateProgressBar(true);
        UpdateCurrency(-vanUpgradeFinalPrice);
        OnUpdateUpgradeVanPriceText();

        allVansScript.UpdateVan();
        DataManager.Instance.SaveGlobalData();
    }

    private void OnUpdateUpgradeCharPriceText()
    {
        int upgradeIndex = DataManager.Instance.RequestCharacterLevelUpgradeIndex() + 1;

        characterUpgradeFinalPrice = (characterUpgradeBasePrice * upgradeIndex) + (upgradeIndex * 13);
        characterUpgradePriceText.text = characterUpgradeFinalPrice.ToString();

        characterLevelText.text = ConstantStrings.CharacterAndVanLevelString + (DataManager.Instance.RequestCharacterLevelIndex() + 1).ToString();

        CheckUpgradeAvailability();
    }

    private void OnUpdateUpgradeVanPriceText()
    {
        int upgradeIndex = DataManager.Instance.RequestVanLevelUpgradeIndex() + 1;

        vanUpgradeFinalPrice = (vanUpgradeBasePrice * upgradeIndex) + (upgradeIndex * 13);
        vanUpgradePriceText.text = vanUpgradeFinalPrice.ToString();

        vanLevelText.text = ConstantStrings.CharacterAndVanLevelString + (DataManager.Instance.RequestVanLevelIndex() + 1).ToString();

        CheckUpgradeAvailability();
    }

    private void CheckUpgradeAvailability()
    {
        if (DataManager.Instance.CurrentGlobalData.Currency < characterUpgradeFinalPrice)
        {
            characterUpgradePriceText.color = Color.red;
            characterUpgradeButton.interactable = false;
        }

        if (DataManager.Instance.CurrentGlobalData.Currency < vanUpgradeFinalPrice)
        {
            vanUpgradePriceText.color = Color.red;
            vanUpgradeButton.interactable = false;
        }
    }

    private void CheckForNewOutfit()
    {
        int newOutfitIndex = DataManager.Instance.CurrentOutfitToUnlockIndex();
        int characterProgressBarIndex = DataManager.Instance.RequestCharacterProgressBar(false);

        if (newOutfitIndex <= PlayerOutfitsToUnlock.TotalOutfitsToUnlock - 1)
        {
            if (characterProgressBarIndex == 3 || characterProgressBarIndex == 5)
            {
                newCharacterUnlockedScreen.OnInitNewOutfit(newOutfitIndex);

                DataManager.Instance.UpdateCurrentOutfitToUnlockIndex();
            }         
        }
    }

    public void OnChangeClothesCamera(bool changing)
    {
        if(changing)
        {
            foreach (GameObject obj in allObjsToDisableOnChangeClothes)
                obj.SetActive(false);

            CameraManager_Menu.Instance.OnClothesCamera();
        }
        else
        {
            foreach (GameObject obj in allObjsToDisableOnChangeClothes)
                obj.SetActive(true);

            CameraManager_Menu.Instance.OnNormalCamera();
            DataManager.Instance.SaveGlobalData();
        }
    }

    public void OnWithdrawConsent()
    {
        consentCanvasObj.SetActive(true);
    }
}
