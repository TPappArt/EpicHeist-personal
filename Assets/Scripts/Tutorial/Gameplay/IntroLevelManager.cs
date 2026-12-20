using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class IntroLevelManager : MonoBehaviour
{
    public static IntroLevelManager Instance { get; private set; }

    [SerializeField] private Button okButton;
    [SerializeField] private CanvasGroup canvasGrp;
    [SerializeField] private GameObject[] allIntros;

    private int level3HintCount = 0;
    private int levelIndex = 0;

    private void Awake()
    {
        Instance = this;

        okButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

            ToggleCanvas(false);
        });
    }

    private IEnumerator Start()
    {
        levelIndex = DataManager.Instance.CurrentGlobalData.LevelVisualIndex;
        yield return new WaitForSeconds(0.2f);
        OnStartIntro();
        yield return null;
    }

    private void OnStartIntro()
    {
        if (levelIndex == 3)
        {
            allIntros[1].SetActive(true);
            ToggleCanvas(true);
        }
        else if (levelIndex == 5)
        {
            allIntros[2].SetActive(true);
            ToggleCanvas(true);
        }
        else if (levelIndex == 7)
        {
            allIntros[3].SetActive(true);
            ToggleCanvas(true);
        }
    }

    public void OnCoffeHint()
    {
        if (DataManager.Instance.CurrentGlobalData.ShowedCoffeeIntro == 1)
            return;

        foreach(GameObject obj in allIntros)
        {
            obj.SetActive(false);
        }

        allIntros[0].SetActive(true);
        ToggleCanvas(true);
        DataManager.Instance.CurrentGlobalData.ShowedCoffeeIntro = 1;
    }

    private void ToggleCanvas(bool active)
    {
        canvasGrp.alpha = active ? 1f : 0f;
        canvasGrp.interactable = active;
        canvasGrp.blocksRaycasts = active;

        Time.timeScale = active ? 0 : 1;
    }
}
