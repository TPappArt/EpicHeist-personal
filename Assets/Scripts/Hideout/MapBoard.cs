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
    private TextMeshProUGUI cardTitle, cardText, cardProgress;
    private Button robButton;
    private int selected;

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

        for (int i = 0; i < LocationCatalog.All.Length; ++i)
            pins.Add(BuildPin(i, font));

        selected = LocationProgress.JustOpened >= 0 ? LocationProgress.JustOpened : LocationProgress.Suggested();
    }

    private Collider BuildPin(int location, TMP_FontAsset font)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        bool isOpen = LocationProgress.IsOpen(location);
        string model = LocationProgress.IsDone(location) ? "pin_done" : !isOpen ? "pin_locked" : place.IsSideJob ? "pin_star" : "pin_open";

        GameObject pin = ModelLibrary.Prop(model, transform);
        pin.transform.localPosition = new Vector3(
            (0.5f - place.Pin.x) * mapWidth, mapMiddle + (place.Pin.y - 0.5f) * mapHeight, 0.04f);

        SphereCollider area = pin.AddComponent<SphereCollider>();
        area.radius = 0.24f;

        // The name sits on a strip of paper under the pin.
        GameObject strip = ModelLibrary.Box(pin.transform, new Vector3(0f, -0.235f, 0f), new Vector3(isOpen ? 0.62f : 0.24f, 0.13f, 0.012f),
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
        return area;
    }

    private void BuildScreen(MenuUi ui)
    {
        RectTransform group = ui.Group("MapScreen");
        screen = group.gameObject;

        ui.Text(group, new Vector2(0.5f, 1f), new Vector2(0f, -72f), new Vector2(320f, 50f), 36f, MenuUi.Yellow).text = "Pick a job";

        RectTransform panel = ui.Panel(group, new Vector2(0.5f, 0f), new Vector2(0f, 212f), new Vector2(390f, 190f));

        Vector2 top = new Vector2(0.5f, 1f);
        cardTitle = ui.Text(panel, top, new Vector2(0f, -30f), new Vector2(350f, 36f), 30f, MenuUi.Yellow);
        cardText = ui.Text(panel, top, new Vector2(0f, -82f), new Vector2(350f, 58f), 21f, Color.white);
        cardProgress = ui.Text(panel, top, new Vector2(0f, -145f), new Vector2(350f, 58f), 19f, Color.white);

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
            float size = IsOpen && i == selected ? 1.35f + Mathf.Sin(Time.time * 6f) * 0.08f : 1.15f;
            pins[i].transform.localScale = Vector3.one * size;
        }
    }

    private void Select(int location)
    {
        selected = location;
        LocationCatalog.Location place = LocationCatalog.All[location];
        bool isOpen = LocationProgress.IsOpen(location);
        robButton.interactable = isOpen;

        if (!isOpen)
        {
            cardTitle.text = "Not yet";
            cardText.text = HowToOpen(location);
            cardProgress.text = "";
            return;
        }

        cardTitle.text = place.Name;
        cardText.text = place.Blurb;
        cardProgress.text = Progress(location);

        if (Crew.Has(Crew.Skill.Lookout))
            cardProgress.text += "\n" + JobDangers.Describe(LocationProgress.NextJob(location));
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
        int wins = LocationProgress.Wins(location);
        string next = "Next job: " + StoryCatalog.TitleOf(LocationProgress.NextJob(location));

        if (place.IsSideJob)
            return wins == 0 ? next : place.Reward;

        if (place.Target == 0)
            return next;

        if (LocationProgress.IsDone(location))
            return next + "\nTaken: " + Taken(location) + ", all done here";

        bool isBigJob = LocationProgress.NextJob(location) == place.Jobs[place.Jobs.Length - 1];
        return (isBigJob ? "The big job: " + StoryCatalog.TitleOf(LocationProgress.NextJob(location)) : next)
            + "\nTaken: " + Taken(location) + " of " + place.Target;
    }

    private static int Taken(int location)
    {
        return DataManager.Instance.CurrentGlobalData.LocationTake[location];
    }

    private void Rob()
    {
        LocationProgress.JustOpened = -1;
        DataManager.Instance.CurrentGlobalData.CurrentJob = LocationProgress.NextJob(selected);
        DataManager.Instance.SaveGlobalData();
        SceneManager.LoadScene("GameScene");
    }
}
