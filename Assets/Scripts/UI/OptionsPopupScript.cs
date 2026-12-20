using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MoreMountains.NiceVibrations;

public class OptionsPopupScript : GenericPopupScript
{
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle hapticsToggle;
    [SerializeField] private Button rateUsButton;
    [SerializeField] private Button withdrawConsentButton;
    [SerializeField] private Button restorePurchasesButton;
    [SerializeField] private TextMeshProUGUI currentVersionNumber;

    protected override void Start()
    {
        base.Start();
        UpdateTogglesByDataSaved();

        rateUsButton.onClick.AddListener(() =>
        {
            OnRateUsButton();
        });

        soundToggle.onValueChanged.AddListener(delegate {

            SoundToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        musicToggle.onValueChanged.AddListener(delegate {

            MusicToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        hapticsToggle.onValueChanged.AddListener(delegate {

            HapticsToggleBool();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        });

        withdrawConsentButton.onClick.AddListener(() =>
        {
            if(GameManager.Instance != null)
                GameManager.Instance.OnWithdrawConsent();
            else
                MainMenuManager.Instance.OnWithdrawConsent();

            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        });

        restorePurchasesButton.onClick.AddListener(() =>
        {
            //GameManagerUI.Instance.OnRestorePurchases();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        });

        CheckRestorePurchaseButton();

        OnCloseWindowAction += OnUnpauseGame;

#if UNITY_ANDROID
        currentVersionNumber.text = "v" + Application.version + " (" + GameVersion.Android_BuildNumber.ToString() + ")";
#elif UNITY_IOS
        currentVersionNumber.text = "v" + Application.version + " (" + GameVersion.iOS_BuildNumber.ToString() + ")";
#endif
    }

    private void SoundToggleBool()
    {
        bool isOn = !soundToggle.isOn;

        if(isOn)
            DataManager.Instance.CurrentGlobalData.SoundValue = 1;
        else
            DataManager.Instance.CurrentGlobalData.SoundValue = 0;
    }

    private void MusicToggleBool()
    {
        bool isOn = !musicToggle.isOn;

        if (isOn)
        {
            if (MainMenuManager.Instance != null)
            {
                SoundManager.Instance.PlayMusic(SoundManager.MusicType.MainMenuMusic);
                SoundManager.Instance.SetMusicVolume(0.65f);
            }
            else
            {
                if(GameManager.Instance.CopsArrivingTimer)
                    SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusicAlert);
                else
                    SoundManager.Instance.PlayMusic(SoundManager.MusicType.GameplayMusic);

                SoundManager.Instance.SetMusicVolume(0.75f);
            }

            SoundManager.Instance.OnUnMuteMusic();
            DataManager.Instance.CurrentGlobalData.MusicValue = 1;
        }
        else
        {
            SoundManager.Instance.OnMuteMusic();
            DataManager.Instance.CurrentGlobalData.MusicValue = 0;
        }
    }

    private void HapticsToggleBool()
    {
        bool isOn = !hapticsToggle.isOn;

        if (isOn)
        {
            DataManager.Instance.CurrentGlobalData.HapticsValue = 1;
            MMVibrationManager.SetHapticsActive(true);
            MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);
        }
        else
        {
            DataManager.Instance.CurrentGlobalData.HapticsValue = 0;
            MMVibrationManager.SetHapticsActive(false);
        }
    }

    private void UpdateTogglesByDataSaved()
    {
        if (DataManager.Instance.CurrentGlobalData.MusicValue == 0)
            musicToggle.isOn = true;

        if (DataManager.Instance.CurrentGlobalData.SoundValue == 0)
            soundToggle.isOn = true;

        if (DataManager.Instance.CurrentGlobalData.HapticsValue == 0)
        {
            hapticsToggle.isOn = true;
            MMVibrationManager.SetHapticsActive(false);
        }
    }

    private void OnRateUsButton()
    {
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

#if UNITY_IOS
        Application.OpenURL("https://apps.apple.com/");
#elif UNITY_ANDROID
        Application.OpenURL("https://play.google.com/store/");
#endif

    }

    public void CheckRestorePurchaseButton()
    {
        if (Application.platform == RuntimePlatform.Android || DataManager.Instance.CurrentGlobalData.PurchasesRestored == 1)
        {
            restorePurchasesButton.gameObject.SetActive(false);
        }
    }

    private void OnUnpauseGame()
    {
        Time.timeScale = 1f;
    }
}
