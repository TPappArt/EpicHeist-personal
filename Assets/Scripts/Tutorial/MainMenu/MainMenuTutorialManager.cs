using UnityEngine;
using UnityEngine.UI;

public class MainMenuTutorialManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGrp;
    [SerializeField] private GameObject[] allPhases;
    [SerializeField] private Button characterUpgradeButton;
    [SerializeField] private Button vanUpgradeButton;

    private void Awake()
    {
        characterUpgradeButton.onClick.AddListener(() => 
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            MainMenuManager.Instance.OnUpgradeCharacter();
            OpenPhase(1);
        });

        vanUpgradeButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            MainMenuManager.Instance.OnUpgradeVan();
            OnTutorialFinished();
        });
    }

    private void Start()
    {
        if (DataManager.Instance.CurrentGlobalData.PlayedMainMenuTutorial == 1)
        {
            Destroy(gameObject);
        }
        else
        {
            canvasGrp.alpha = 1f;
            canvasGrp.interactable = true;
            canvasGrp.blocksRaycasts = true;

            // Someone who left between the two upgrades goes on with the second one.
            OpenPhase(DataManager.Instance.RequestCharacterProgressBar(false) > 0 ? 1 : 0);
        }
    }

    private void OpenPhase(int index)
    {
        foreach(GameObject obj in allPhases)
        {
            obj.SetActive(false);
        }

        allPhases[index].SetActive(true);
    }

    private void OnTutorialFinished()
    {
        DataManager.Instance.CurrentGlobalData.PlayedMainMenuTutorial = 1;
        DataManager.Instance.SaveGlobalData();
        Destroy(gameObject);
    }
}
