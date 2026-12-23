using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IntroLevelManager : MonoBehaviour
{
    public static IntroLevelManager Instance { get; private set; }

    [SerializeField] private Button okButton;
    [SerializeField] private CanvasGroup canvasGrp;
    [SerializeField] private GameObject[] allIntros;

    private int level3HintCount = 0;
    private int levelIndex = 0;
    private GameObject storyCard;

    private void Awake()
    {
        Instance = this;

        okButton.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

            OnOk();
        });
    }

    private void Update()
    {
        if (storyCard != null && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
            OnOk();
    }

    private void OnOk()
    {
        ToggleCanvas(false);

        // The story card comes first, then the hint for the level if it has one.
        if (storyCard != null)
        {
            Destroy(storyCard);
            storyCard = null;
            OnStartIntro();
        }
    }

    private bool ShowStory()
    {
        StoryCatalog.Card card = StoryCatalog.Next(levelIndex);

        if (card == null)
            return false;

        // The card is the hint box with its pictures taken out and the text made to fill it.
        storyCard = Instantiate(allIntros[allIntros.Length - 1], allIntros[0].transform.parent);
        TextMeshProUGUI text = storyCard.GetComponentInChildren<TextMeshProUGUI>(true);
        Transform box = text.transform.parent;

        for (int i = box.childCount - 1; i >= 0; --i)
        {
            if (box.GetChild(i) != text.transform)
                Destroy(box.GetChild(i).gameObject);
        }

        text.rectTransform.anchoredPosition = Vector2.zero;
        text.rectTransform.sizeDelta = new Vector2(290f, 190f);
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 12f;
        text.fontSizeMax = 24f;
        text.text = "<color=#FFD21F><size=125%>" + card.Title + "</size></color>\n" + card.Text;

        storyCard.SetActive(true);
        ToggleCanvas(true);
        return true;
    }

    private IEnumerator Start()
    {
        levelIndex = DataManager.Instance.ReturnCurrentLevelIndex();
        yield return new WaitForSeconds(0.2f);

        if (!ShowStory())
            OnStartIntro();

        yield return null;
    }

    private void OnStartIntro()
    {
        // Sensors, cameras and guards are each explained the first time they turn up.
        int guards, cameras, sensors;
        JobDangers.Count(levelIndex, out guards, out cameras, out sensors);

        if (!TryHint(1, sensors) && !TryHint(2, cameras))
            TryHint(3, guards);
    }

    // The jobs that used to have the hints, for saves from before they were remembered.
    private static readonly int[] oldHintJobs = { -1, 3, 5, 7 };

    private bool TryHint(int number, int dangers)
    {
        DataManager.GlobalData data = DataManager.Instance.CurrentGlobalData;

        if (dangers == 0 || (data.HintsShown & (1 << number)) != 0 || data.JobWins[oldHintJobs[number]] > 0)
            return false;

        data.HintsShown |= 1 << number;
        allIntros[number].SetActive(true);
        ToggleCanvas(true);
        return true;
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
