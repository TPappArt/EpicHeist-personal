using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>Makes buttons, texts and panels that look like the ones already in the menu scene.</summary>
public class MenuUi
{
    public static readonly Color Yellow = new Color(1f, 0.82f, 0.12f);

    private readonly Transform canvas;
    private readonly TextMeshProUGUI textSample;
    private readonly Button buttonSample;
    private readonly Image panelSample;

    public MenuUi(Transform canvas, TextMeshProUGUI textSample, Button buttonSample, Image panelSample)
    {
        this.canvas = canvas;
        this.textSample = textSample;
        this.buttonSample = buttonSample;
        this.panelSample = panelSample;
    }

    public TMP_FontAsset Font { get { return textSample.font; } }

    /// <summary>An empty group that covers the screen, to show and hide things together.</summary>
    public RectTransform Group(string name)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(canvas, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        return rect;
    }

    /// <summary>Anchor 0 to 1 from the bottom left of the parent; the position is in units from there.</summary>
    public RectTransform Panel(Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        Image image = new GameObject("Panel", typeof(RectTransform)).AddComponent<Image>();
        image.sprite = panelSample.sprite;
        image.type = panelSample.type;
        image.material = panelSample.material;
        image.pixelsPerUnitMultiplier = panelSample.pixelsPerUnitMultiplier;
        Color color = panelSample.color;
        color.a = Mathf.Max(color.a, 0.95f);
        image.color = color;
        Place(image.rectTransform, parent, anchor, position, size);

        // The sample is see-through; a dark back keeps the text readable.
        Image back = Fill(image.transform, new Color(0.11f, 0.2f, 0.34f, 0.97f));
        back.rectTransform.offsetMin = new Vector2(5f, 5f);
        back.rectTransform.offsetMax = new Vector2(-5f, -5f);
        return image.rectTransform;
    }

    /// <summary>A plain colour over the whole parent. It also stops taps from reaching what is behind it.</summary>
    public Image Fill(Transform parent, Color color)
    {
        Image image = new GameObject("Fill", typeof(RectTransform)).AddComponent<Image>();
        image.color = color;
        Place(image.rectTransform, parent, Vector2.zero, Vector2.zero, Vector2.zero);
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
        return image;
    }

    public TextMeshProUGUI Text(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, float fontSize, Color color)
    {
        TextMeshProUGUI text = Object.Instantiate(textSample);
        text.gameObject.SetActive(true);
        text.name = "Text";
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        text.color = color;
        Fit(text, fontSize);
        Place(text.rectTransform, parent, anchor, position, size);
        return text;
    }

    public Button Button(Transform parent, Vector2 anchor, Vector2 position, Vector2 size, string label, UnityAction onClick)
    {
        Button button = Object.Instantiate(buttonSample);
        button.name = label;
        button.onClick = new Button.ButtonClickedEvent();
        button.onClick.AddListener(() =>
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            onClick();
        });

        Place((RectTransform)button.transform, parent, anchor, position, size);
        SetLabel(button, label);
        return button;
    }

    public static void SetLabel(Button button, string label)
    {
        TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>(true);
        text.text = label;
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(8f, 3f);
        text.rectTransform.offsetMax = new Vector2(-8f, -3f);
        text.alignment = TextAlignmentOptions.Center;
        Fit(text, text.fontSizeMax > text.fontSize ? text.fontSizeMax : text.fontSize);
    }

    /// <summary>Lets a text shrink when it does not fit its box.</summary>
    public static void Fit(TextMeshProUGUI text, float largest)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = 8f;
        text.fontSizeMax = largest;
    }

    private static void Place(RectTransform rect, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.SetParent(parent, false);
        rect.localScale = Vector3.one;
        rect.localRotation = Quaternion.identity;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition3D = position;
        rect.sizeDelta = size;
    }
}
