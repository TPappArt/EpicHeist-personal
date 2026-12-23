using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// What comes up in the hideout after a job: the stars it earned, and then the next bit of the
/// story. A tap shows the whole line, the next one goes on.
/// </summary>
public class TalkPanel : MonoBehaviour
{
    private const float lettersPerSecond = 48f;

    private static readonly string[] captions = { "Job done", "Extra loot", "Nobody heard" };

    private GameObject screen, result, talk;
    private TextMeshProUGUI title, money, speaker, line;
    private Image[] stars;
    private TextMeshProUGUI[] starTexts;
    private Image face;
    private bool tapped;

    public bool IsOpen { get { return screen.activeSelf; } }

    public static TalkPanel Create(MenuUi ui)
    {
        RectTransform group = ui.Group("TalkScreen");
        TalkPanel panel = group.gameObject.AddComponent<TalkPanel>();
        panel.Build(ui, group);
        return panel;
    }

    #region Construction

    private void Build(MenuUi ui, RectTransform group)
    {
        screen = new GameObject("Screen", typeof(RectTransform));
        RectTransform root = (RectTransform)screen.transform;
        root.SetParent(group, false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = root.offsetMax = Vector2.zero;

        Image shade = ui.Fill(root, new Color(0f, 0f, 0f, 0.45f));
        Button anywhere = shade.gameObject.AddComponent<Button>();
        anywhere.transition = Selectable.Transition.None;
        anywhere.onClick.AddListener(() => tapped = true);

        BuildResult(ui, root);
        BuildTalk(ui, root);
        screen.SetActive(false);
    }

    private void BuildResult(MenuUi ui, Transform root)
    {
        RectTransform box = ui.Panel(root, new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(400f, 270f));
        LetTapsThrough(box);
        result = box.gameObject;
        Vector2 top = new Vector2(0.5f, 1f);

        title = ui.Text(box, top, new Vector2(0f, -38f), new Vector2(360f, 44f), 34f, MenuUi.Yellow);
        stars = Stars.Row(box, top, new Vector2(0f, -112f), 78f, 36f);
        starTexts = new TextMeshProUGUI[stars.Length];

        for (int i = 0; i < stars.Length; ++i)
        {
            starTexts[i] = ui.Text(box, top, new Vector2((i - 1) * 114f, -168f), new Vector2(112f, 26f), 19f, Color.white);
            starTexts[i].text = captions[i];
        }

        money = ui.Text(box, top, new Vector2(0f, -220f), new Vector2(360f, 40f), 30f, Color.white);
    }

    private void BuildTalk(MenuUi ui, Transform root)
    {
        RectTransform box = ui.Panel(root, new Vector2(0.5f, 0f), new Vector2(0f, 150f), new Vector2(458f, 210f));
        LetTapsThrough(box);
        talk = box.gameObject;

        face = new GameObject("Face", typeof(RectTransform)).AddComponent<Image>();
        face.raycastTarget = false;
        RectTransform rect = face.rectTransform;
        rect.SetParent(box, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(170f, 170f);

        speaker = ui.Text(box, new Vector2(0f, 1f), new Vector2(250f, -28f), new Vector2(300f, 40f), 30f, MenuUi.Yellow);
        line = ui.Text(box, new Vector2(0.5f, 0.5f), new Vector2(0f, -18f), new Vector2(416f, 136f), 25f, Color.white);
        line.alignment = TextAlignmentOptions.TopLeft;

        TextMeshProUGUI hint = ui.Text(box, new Vector2(1f, 0f), new Vector2(-70f, 20f), new Vector2(120f, 24f), 17f, new Color(1f, 1f, 1f, 0.6f));
        hint.text = "Tap to go on";
    }

    private static void LetTapsThrough(Transform box)
    {
        foreach (Image image in box.GetComponentsInChildren<Image>())
            image.raycastTarget = false;
    }

    #endregion

    private void Update()
    {
        if (IsOpen && (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)))
            tapped = true;
    }

    /// <summary>Shows the stars of the last job, if there is one, and lets everybody talk.</summary>
    public IEnumerator Show(Stars.Result job, string[] lines)
    {
        transform.SetAsLastSibling();
        result.SetActive(false);
        talk.SetActive(false);
        screen.SetActive(true);

        if (job != null)
            yield return ShowResult(job);

        bool isAlone = System.Array.TrueForAll(lines, text => text.StartsWith("Y"));
        talk.SetActive(true);

        foreach (string text in lines)
            yield return Say(text[0], text.Substring(2), isAlone);

        screen.SetActive(false);
    }

    private IEnumerator ShowResult(Stars.Result job)
    {
        title.text = StoryCatalog.TitleOf(job.Job);
        money.text = ConstantStrings.MoneyIconString + " +" + job.Money;
        Stars.Show(stars, 0);
        result.SetActive(true);

        for (int i = 0; i < stars.Length; ++i)
        {
            bool isEarned = (job.Stars & Stars.Order[i]) != 0;
            bool isNew = (job.NewStars & Stars.Order[i]) != 0;
            starTexts[i].color = isNew ? MenuUi.Yellow : isEarned ? Color.white : new Color(1f, 1f, 1f, 0.45f);
        }

        yield return new WaitForSecondsRealtime(0.3f);
        tapped = false;

        for (int i = 0; i < stars.Length; ++i)
        {
            if ((job.Stars & Stars.Order[i]) == 0)
                continue;

            stars[i].sprite = Stars.Picture(true);
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

            for (float t = 0f; t < 1f && !tapped; t += Time.unscaledDeltaTime * 4f)
            {
                stars[i].transform.localScale = Vector3.one * Mathf.Lerp(1.8f, 1f, t * (2f - t));
                yield return null;
            }

            stars[i].transform.localScale = Vector3.one;
        }

        yield return Tap();
        result.SetActive(false);
    }

    private IEnumerator Say(char who, string text, bool isThought)
    {
        speaker.text = NameOf(who) + (isThought ? ", thinking" : "");
        face.sprite = Resources.Load<Sprite>("Faces/" + FaceOf(who));

        // The player stands on the left and everybody else on the right.
        bool isPlayer = who == 'Y';
        RectTransform rect = face.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(isPlayer ? 0f : 1f, 1f);
        rect.anchoredPosition = new Vector2(isPlayer ? 88f : -88f, 72f);
        speaker.rectTransform.anchorMin = speaker.rectTransform.anchorMax = new Vector2(isPlayer ? 0f : 1f, 1f);
        speaker.rectTransform.anchoredPosition = new Vector2(isPlayer ? 314f : -314f, -28f);
        speaker.alignment = isPlayer ? TextAlignmentOptions.Left : TextAlignmentOptions.Right;

        line.text = isThought ? "<i>" + text + "</i>" : text;
        line.maxVisibleCharacters = 0;
        yield return null;
        tapped = false;

        for (float shown = 0f; shown < text.Length && !tapped; shown += Time.unscaledDeltaTime * lettersPerSecond)
        {
            line.maxVisibleCharacters = (int)shown;
            yield return null;
        }

        line.maxVisibleCharacters = int.MaxValue;
        yield return Tap();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private IEnumerator Tap()
    {
        tapped = false;

        while (!tapped)
            yield return null;

        tapped = false;
    }

    private static string NameOf(char who)
    {
        switch (who)
        {
            case 'F': return Crew.Name;
            case 'V': return "Cousin Vinnie";
            case 'S': return "Big Sal";
            case 'G': return "Grandma";
            default: return "You";
        }
    }

    private static string FaceOf(char who)
    {
        switch (who)
        {
            case 'F': return "fingers";
            case 'V': return "vinnie";
            case 'S': return "sal";
            case 'G': return "grandma";
            default: return "you";
        }
    }
}
