using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Comic speech bubbles. A bubble floats over whoever says something, and leans into the
/// screen when the speaker is outside of it. The pictures come from Tools/Models/bubbles.py.
/// </summary>
public class Speech : MonoBehaviour
{
    private const float fontSize = 19f, widestLine = 168f, screenMargin = 12f;
    // Keeps bubbles clear of the bars at the top and the joystick at the bottom.
    private const float topMargin = 118f, bottomMargin = 90f;

    private class Bubble
    {
        public Transform Speaker;
        public float Height;
        public float TimeLeft;
        public RectTransform Root, Tail;
        public Vector2 Size;
        public bool Leaving;
    }

    private static Speech instance;

    private readonly List<Bubble> bubbles = new List<Bubble>();
    private RectTransform area;
    private Canvas canvas;
    private Camera view;
    private TMP_FontAsset font;
    private Sprite cloud, tail, burst;

    public static void Create(Transform canvasRoot, Camera view)
    {
        RectTransform area = new GameObject("Speech", typeof(RectTransform)).GetComponent<RectTransform>();
        area.SetParent(canvasRoot, false);
        area.SetAsFirstSibling();
        area.anchorMin = Vector2.zero;
        area.anchorMax = Vector2.one;
        area.offsetMin = area.offsetMax = Vector2.zero;

        instance = area.gameObject.AddComponent<Speech>();
        instance.area = area;
        instance.view = view;
        instance.canvas = area.GetComponentInParent<Canvas>().rootCanvas;
        instance.font = Resources.Load<TMP_FontAsset>("Fonts/Summer_Blaster SDF");
        instance.cloud = Resources.Load<Sprite>("Speech/cloud");
        instance.tail = Resources.Load<Sprite>("Speech/tail");
        instance.burst = Resources.Load<Sprite>("Speech/burst");
    }

    /// <summary>Lets somebody say something. A new line takes the place of an older one.</summary>
    public static void Say(Transform speaker, string text, float seconds = 2.6f, float height = 2.05f)
    {
        if (instance != null)
            instance.Add(speaker, text, seconds, height, false);
    }

    /// <summary>The same in a jagged bubble with large letters.</summary>
    public static void Shout(Transform speaker, string text, float seconds = 1.8f, float height = 2.05f)
    {
        if (instance != null)
            instance.Add(speaker, text, seconds, height, true);
    }

    private void Add(Transform speaker, string text, float seconds, float height, bool isShout)
    {
        Bubble old = bubbles.Find(bubble => bubble.Speaker == speaker);

        if (old != null)
            Remove(old);

        Bubble added = new Bubble { Speaker = speaker, Height = height, TimeLeft = seconds };
        added.Root = NewRect("Bubble", area);

        TextMeshProUGUI label = NewRect("Text", added.Root).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.fontSize = isShout ? fontSize * 1.5f : fontSize;
        label.color = isShout ? new Color(0.84f, 0.1f, 0.14f) : new Color(0.09f, 0.09f, 0.13f);
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.text = text;

        Vector2 words = label.GetPreferredValues(text, widestLine, 0f);
        words.x = Mathf.Min(words.x, widestLine) + 2f;
        label.rectTransform.sizeDelta = words;
        added.Size = isShout ? new Vector2(words.x * 1.35f + 44f, words.y * 1.6f + 38f) : words + new Vector2(34f, 24f);

        added.Tail = NewImage("Tail", added.Root, tail, new Vector2(24f, 22f)).rectTransform;
        Image shape = NewImage("Shape", added.Root, isShout ? burst : cloud, added.Size);
        shape.type = isShout ? Image.Type.Simple : Image.Type.Sliced;
        shape.pixelsPerUnitMultiplier = 3f;

        // From back to front: the shape, the tail over its outline, the words.
        shape.transform.SetAsFirstSibling();
        label.transform.SetAsLastSibling();

        bubbles.Add(added);
        Follow(added);
        added.Root.localScale = Vector3.zero;
        added.Root.localRotation = Quaternion.Euler(0f, 0f, isShout ? Random.Range(-7f, 7f) : Random.Range(-2f, 2f));
        added.Root.DOScale(1f, 0.28f).SetEase(Ease.OutBack);

        if (isShout)
            added.Root.DOShakeRotation(0.5f, 12f, 18).SetDelay(0.2f);
    }

    private static RectTransform NewRect(string name, Transform parent)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    private static Image NewImage(string name, Transform parent, Sprite sprite, Vector2 size)
    {
        Image image = NewRect(name, parent).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.raycastTarget = false;
        image.rectTransform.sizeDelta = size;
        return image;
    }

    private void LateUpdate()
    {
        for (int i = bubbles.Count - 1; i >= 0; --i)
        {
            Bubble bubble = bubbles[i];
            bubble.TimeLeft -= Time.deltaTime;

            if (bubble.Speaker == null || !bubble.Speaker.gameObject.activeInHierarchy)
            {
                Remove(bubble);
                continue;
            }

            Follow(bubble);

            if (bubble.TimeLeft <= 0f && !bubble.Leaving)
            {
                bubble.Leaving = true;
                bubble.Root.DOKill();
                bubble.Root.DOScale(0f, 0.18f).SetEase(Ease.InBack).OnComplete(() => Remove(bubble));
            }
        }
    }

    private void Follow(Bubble bubble)
    {
        Vector2 point;
        Vector3 pixel = view.WorldToScreenPoint(bubble.Speaker.position + Vector3.up * bubble.Height);
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, pixel, uiCamera, out point);

        Rect screen = area.rect;
        Vector2 half = bubble.Size / 2f;
        Vector2 middle = point + new Vector2(0f, half.y + 16f);
        Vector2 inside = new Vector2(
            Mathf.Clamp(middle.x, screen.xMin + half.x + screenMargin, screen.xMax - half.x - screenMargin),
            Mathf.Clamp(middle.y, screen.yMin + half.y + bottomMargin, screen.yMax - half.y - topMargin));

        bubble.Root.anchoredPosition = inside;

        // The tail points at the speaker as long as he is right below.
        float aside = middle.x - inside.x;
        bool isBelow = Mathf.Abs(aside) < half.x + 20f && Mathf.Abs(middle.y - inside.y) < 30f;
        bubble.Tail.gameObject.SetActive(isBelow);
        bubble.Tail.anchoredPosition = new Vector2(Mathf.Clamp(aside, 24f - half.x, half.x - 24f), -half.y - 6f);
    }

    private void Remove(Bubble bubble)
    {
        bubbles.Remove(bubble);
        bubble.Root.DOKill();
        Destroy(bubble.Root.gameObject);
    }

    private void OnDestroy()
    {
        foreach (Bubble bubble in bubbles)
            bubble.Root.DOKill();
    }
}
