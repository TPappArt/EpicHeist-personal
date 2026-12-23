using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>The board with the city map. Every pin is a place to rob; see LocationCatalog.</summary>
public class MapBoard : MonoBehaviour
{
    private const float mapWidth = 2.86f, mapHeight = 2.036f, mapMiddle = 1.1f;
    private const float viewDistance = 6.5f, viewDrop = 0.95f;

    private readonly List<Collider> pins = new List<Collider>();
    private Hideout hideout;
    private Collider board;

    private GameObject screen;
    private TextMeshProUGUI cardTitle, cardText, cardProgress, starTotal;
    private Button robButton;
    private int selected, selectedJob;

    // One button for every job of the chosen place, with its stars underneath.
    private const int mostJobs = 7;
    private const float jobStep = 53f;
    private readonly Button[] jobButtons = new Button[mostJobs];
    private readonly Image[][] jobStars = new Image[mostJobs][];

    public bool IsOpen { get; private set; }

    public static MapBoard Create(Vector3 position, float size, Transform parent, Hideout hideout, MenuUi ui)
    {
        GameObject obj = ModelLibrary.Prop("map_board", parent);
        obj.transform.localPosition = position;
        obj.transform.localScale = Vector3.one * size;

        MapBoard map = obj.AddComponent<MapBoard>();
        map.hideout = hideout;
        map.BuildBoard(ui.Font);
        map.BuildScreen(ui);
        return map;
    }

    #region Construction

    private void BuildBoard(TMP_FontAsset font)
    {
        BoxCollider box = gameObject.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, mapMiddle, 0f);
        box.size = new Vector3(3.1f, 2.2f, 0.06f);
        board = box;

        // Pictures and texts face away from +z, the board faces towards it.
        SpriteRenderer picture = new GameObject("CityMap").AddComponent<SpriteRenderer>();
        picture.sprite = Resources.Load<Sprite>("Hideout/city_map");
        picture.transform.SetParent(transform, false);
        picture.transform.localPosition = new Vector3(0f, mapMiddle, 0.03f);
        picture.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        picture.transform.localScale = new Vector3(
            mapWidth / picture.sprite.bounds.size.x, mapHeight / picture.sprite.bounds.size.y, 1f);

        BuildRoute();

        for (int i = 0; i < LocationCatalog.All.Length; ++i)
            pins.Add(BuildPin(i, font));

        selected = LocationProgress.JustOpened >= 0 ? LocationProgress.JustOpened : LocationProgress.Suggested();
    }

    private static Vector3 OnBoard(Vector2 pin, float height)
    {
        return new Vector3((0.5f - pin.x) * mapWidth, mapMiddle + (pin.y - 0.5f) * mapHeight, height);
    }

    // The way to the castle in dashes: red as far as it is open, grey after that.
    private void BuildRoute()
    {
        const float dash = 0.055f, gap = 0.045f, around = 0.14f;

        for (int i = 1; i < LocationCatalog.MainPlaces; ++i)
        {
            Vector3 from = OnBoard(LocationCatalog.All[i - 1].Pin, 0.033f), to = OnBoard(LocationCatalog.All[i].Pin, 0.033f);
            Vector3 way = (to - from).normalized;
            float length = Vector3.Distance(from, to) - around;
            Color32 color = LocationProgress.IsOpen(i) ? new Color32(213, 67, 63, 255) : new Color32(150, 145, 135, 255);

            for (float at = around; at < length; at += dash + gap)
            {
                GameObject part = ModelLibrary.Box(transform, Vector3.zero, new Vector3(dash, 0.024f, 0.006f), color, false);
                part.name = "Route";
                part.transform.localRotation = Quaternion.FromToRotation(Vector3.right, way);
                part.transform.localPosition = from + way * (at + dash / 2f);
            }
        }
    }

    // Three stars under the name of the place, on the same strip of paper.
    private static void BuildStars(Transform pin, int location)
    {
        int rating = Stars.RatingOfPlace(location);

        for (int i = 0; i < Stars.PerJob; ++i)
        {
            SpriteRenderer star = new GameObject("Star").AddComponent<SpriteRenderer>();
            star.sprite = Stars.Picture(i < rating);
            star.transform.SetParent(pin, false);
            star.transform.localPosition = new Vector3((1 - i) * 0.11f, -0.292f, 0.012f);
            star.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            star.transform.localScale = Vector3.one * (0.1f / star.sprite.bounds.size.x);
        }
    }

    private Collider BuildPin(int location, TMP_FontAsset font)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        bool isOpen = LocationProgress.IsOpen(location);
        string model = LocationProgress.IsDone(location) ? "pin_done" : !isOpen ? "pin_locked" : place.IsSideJob ? "pin_star" : "pin_open";

        GameObject pin = ModelLibrary.Prop(model, transform);
        pin.transform.localPosition = OnBoard(place.Pin, 0.04f);

        SphereCollider area = pin.AddComponent<SphereCollider>();
        area.radius = 0.24f;

        // The name sits on a strip of paper under the pin.
        GameObject strip = ModelLibrary.Box(pin.transform, new Vector3(0f, isOpen ? -0.35f : -0.235f, 0f), new Vector3(isOpen ? 0.6f : 0.24f, isOpen ? 0.23f : 0.13f, 0.012f),
            isOpen ? new Color32(255, 255, 255, 255) : new Color32(190, 194, 200, 255), false);
        strip.name = "Label";

        TextMeshPro label = new GameObject("Name").AddComponent<TextMeshPro>();
        label.transform.SetParent(pin.transform, false);
        label.transform.localPosition = new Vector3(0f, -0.17f, 0.012f);
        label.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        label.font = font;
        label.rectTransform.sizeDelta = new Vector2(0.58f, 0.12f);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 0.1f;
        label.fontSizeMax = 0.9f;
        label.color = new Color(0.15f, 0.16f, 0.2f);
        label.text = isOpen ? place.Name : "???";

        if (isOpen)
            BuildStars(pin.transform, location);

        return area;
    }

    private void BuildScreen(MenuUi ui)
    {
        RectTransform group = ui.Group("MapScreen");
        screen = group.gameObject;

        ui.Text(group, new Vector2(0.5f, 1f), new Vector2(32f, -57f), new Vector2(280f, 44f), 27f, MenuUi.Yellow).text = "The Road to Big Sal";
        starTotal = ui.Text(group, new Vector2(0.5f, 1f), new Vector2(60f, -98f), new Vector2(160f, 34f), 26f, Color.white);

        Image star = new GameObject("Star", typeof(RectTransform)).AddComponent<Image>();
        star.sprite = Stars.Picture(true);
        star.raycastTarget = false;
        star.rectTransform.SetParent(group, false);
        star.rectTransform.anchorMin = star.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        star.rectTransform.anchoredPosition = new Vector2(-20f, -97f);
        star.rectTransform.sizeDelta = new Vector2(34f, 34f);

        RectTransform panel = ui.Panel(group, new Vector2(0.5f, 0f), new Vector2(0f, 236f), new Vector2(430f, 262f));

        Vector2 top = new Vector2(0.5f, 1f);
        cardTitle = ui.Text(panel, top, new Vector2(0f, -27f), new Vector2(396f, 36f), 29f, MenuUi.Yellow);
        cardText = ui.Text(panel, top, new Vector2(0f, -72f), new Vector2(396f, 48f), 19f, Color.white);
        cardProgress = ui.Text(panel, top, new Vector2(0f, -212f), new Vector2(396f, 78f), 21f, Color.white);

        for (int i = 0; i < mostJobs; ++i)
        {
            int number = i;
            jobButtons[i] = ui.Button(panel, top, Vector2.zero, new Vector2(46f, 40f), "", () => PickJob(number));
            jobStars[i] = Stars.Row(jobButtons[i].transform, new Vector2(0.5f, 0f), new Vector2(0f, -8f), 16f, -1f);
        }

        robButton = ui.Button(group, new Vector2(0.5f, 0f), new Vector2(62f, 72f), new Vector2(246f, 48f), "Rob it", Rob);
        ui.Button(group, new Vector2(0.5f, 0f), new Vector2(-133f, 72f), new Vector2(120f, 48f), "Back", Close);

        screen.SetActive(false);
    }

    #endregion

    public bool IsBoard(Collider collider)
    {
        return collider == board || pins.Contains(collider);
    }

    public void Open()
    {
        if (IsOpen)
            return;

        IsOpen = true;
        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);

        Vector3 middle = transform.TransformPoint(0f, mapMiddle, 0f);
        Vector3 position = middle + transform.forward * viewDistance + Vector3.down * viewDrop;
        CameraManager_Menu.Instance.OnMapCamera(position, Quaternion.LookRotation(-transform.forward));

        hideout.ShowMenu(false);
        Select(selected);
        Comic.Prepare(LocationProgress.IsOpen(LocationCatalog.Castle) ? StoryCatalog.ComicBefore(LevelCatalog.Castle) : null);
        StopAllCoroutines();
        StartCoroutine(ShowScreen(true));
    }

    private void Close()
    {
        IsOpen = false;
        CameraManager_Menu.Instance.OnNormalCamera();
        StopAllCoroutines();
        StartCoroutine(ShowScreen(false));
    }

    // The van goes out of the way, or comes back, while the camera is moving.
    private IEnumerator ShowScreen(bool open)
    {
        if (!open)
            screen.SetActive(false);

        yield return new WaitForSeconds(0.3f);
        hideout.ShowPeople(!open);
        yield return new WaitForSeconds(0.3f);

        if (open)
            screen.SetActive(true);
        else
            hideout.ShowMenu(true);
    }

    public void OnTap(Collider collider)
    {
        int pin = pins.IndexOf(collider);

        if (pin < 0)
            return;

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        Select(pin);
    }

    private void Update()
    {
        // The chosen pin bounces.
        for (int i = 0; i < pins.Count; ++i)
        {
            float size = IsOpen && i == selected ? 1.2f + Mathf.Sin(Time.time * 6f) * 0.06f : 1f;
            pins[i].transform.localScale = Vector3.one * size;
        }
    }

    private void Select(int location)
    {
        selected = location;
        LocationCatalog.Location place = LocationCatalog.All[location];
        bool isOpen = LocationProgress.IsOpen(location);
        robButton.interactable = isOpen;

        starTotal.text = Stars.Total + " / " + Stars.Most;
        ShowJobs(isOpen ? place.Jobs : new int[0]);

        if (!isOpen)
        {
            cardTitle.text = "Not yet";
            cardText.text = HowToOpen(location);
            cardProgress.text = "";
            return;
        }

        cardTitle.text = place.IsSideJob ? "A favour for Fingers: " + place.Name : "Chapter " + (location + 1) + ": " + place.Name;
        cardText.text = place.IsSideJob && LocationProgress.Wins(location) > 0 ? place.Reward : place.Blurb;
        PickJob(System.Array.IndexOf(place.Jobs, LocationProgress.NextJob(location)));
    }

    private void ShowJobs(int[] jobs)
    {
        for (int i = 0; i < mostJobs; ++i)
        {
            jobButtons[i].gameObject.SetActive(i < jobs.Length);

            if (i >= jobs.Length)
                continue;

            bool canPick = LocationProgress.CanPick(jobs[i]);
            ((RectTransform)jobButtons[i].transform).anchoredPosition = new Vector2((i - (jobs.Length - 1) / 2f) * jobStep, -122f);
            jobButtons[i].interactable = canPick;
            MenuUi.SetLabel(jobButtons[i], canPick ? (i + 1).ToString() : "?");
            Stars.Show(jobStars[i], Stars.Of(jobs[i]));
        }
    }

    private void PickJob(int number)
    {
        selectedJob = LocationCatalog.All[selected].Jobs[number];

        for (int i = 0; i < mostJobs; ++i)
            jobButtons[i].transform.localScale = Vector3.one * (i == number ? 1.18f : 0.94f);

        cardProgress.text = "<color=#FFD21F>" + StoryCatalog.TitleOf(selectedJob) + "</color>\n<size=85%>" + Progress(selected);

        if (Crew.Has(Crew.Skill.Lookout))
            cardProgress.text += "\n" + JobDangers.Describe(selectedJob);
    }

    private static string HowToOpen(int location)
    {
        if (LocationCatalog.All[location].IsSideJob && !Crew.IsFree)
            return "Somebody has to ask you for this first. Somebody who is still in prison.";

        int number = LocationProgress.Before(location);
        LocationCatalog.Location before = LocationCatalog.All[number];

        if (!LocationProgress.IsOpen(number))
            return LocationCatalog.All[location].IsSideJob ? "Finish " + before.Name + " first." : "Finish the places before this one first.";

        int missing = before.Target - Taken(number);
        string story = StoryCatalog.TitleOf(LocationProgress.NextJob(number));

        return missing > 0
            ? "Take " + missing + " more from " + before.Name + ", then do the big job there."
            : "Do the big job at " + before.Name + " first: " + story + ".";
    }

    private static string Progress(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];

        if (LocationProgress.IsDone(location))
            return "Stars: " + Stars.OfPlace(location) + " of " + Stars.MostOfPlace(location);

        if (place.Target == 0)
            return "The big one. Take your time.";

        return Taken(location) >= place.Target
            ? "The big job is open!"
            : "Taken: " + Taken(location) + " of " + place.Target + " for the big job";
    }

    private static int Taken(int location)
    {
        return DataManager.Instance.CurrentGlobalData.LocationTake[location];
    }

    private void Rob()
    {
        robButton.interactable = false;
        LocationProgress.JustOpened = -1;
        DataManager.Instance.CurrentGlobalData.CurrentJob = selectedJob;
        DataManager.Instance.SaveGlobalData();
        StartCoroutine(Leave());
    }

    private IEnumerator Leave()
    {
        yield return Comic.Play(StoryCatalog.ComicBefore(selectedJob));
        SceneManager.LoadScene("GameScene");
    }
}
