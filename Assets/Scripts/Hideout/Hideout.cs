using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// The garage between jobs. It is built around the van and the character that were already
/// in the menu scene, from Resources/Buildings/Hideout.
/// </summary>
public class Hideout : MonoBehaviour
{
    private const float floorHeight = -0.182f;

    // Next to the character, looking at the camera.
    private static readonly Vector3 prisonerSpot = new Vector3(-1.95f, 0.045f, -7.6f);

    private static readonly string[] smallTalk =
    {
        "Orange is my colour.", "Got a job for me?", "The sofa is comfy. Too comfy.", "I miss the prison soup. No, I don't.",
        "Pick a pin, any pin!", "I polished the van. With your shirt."
    };

    private MainMenuManager menu;
    private MapBoard map;
    private CrewPanel crewPanel;
    private GameObject crew;
    private ShopPanel shop;
    private TalkPanel talk;
    private Transform decor;

    public static Hideout Create(MainMenuManager menu, MenuUi ui)
    {
        // Laid out as seen from the menu camera: x goes to the left, z comes closer.
        Transform view = CameraManager_Menu.Instance.NormalView;
        Vector3 backwards = -view.forward;
        backwards.y = 0f;

        GameObject obj = new GameObject("Hideout");
        obj.transform.position = new Vector3(view.position.x, floorHeight, view.position.z);
        obj.transform.rotation = Quaternion.LookRotation(backwards);

        Hideout hideout = obj.AddComponent<Hideout>();
        hideout.menu = menu;
        hideout.Build(ui);
        return hideout;
    }

    private void Build(MenuUi ui)
    {
        HideOldScenery("Ground");
        HideOldScenery("ScreenBg");

        foreach (BuildingFile.Line line in BuildingFile.Read("Hideout"))
        {
            if (line.Kind == "box" || line.Kind == "prop")
                BuildingFile.Place(line, transform);
            else if (line.Kind == "board")
                map = MapBoard.Create(line.Vector(0), line.Float(3), transform, this, ui);
        }

        if (Crew.IsFree)
        {
            crew = new GameObject("Crew");
            crew.transform.SetParent(transform, false);
            crew.transform.localPosition = prisonerSpot;

            Transform body = Costume.CreatePrisoner(menu.PlayerItemsManager.transform.Find("Player_GFX"), crew.transform);
            body.localPosition = Vector3.zero;
            body.localRotation = Quaternion.identity;

            CapsuleCollider collider = crew.AddComponent<CapsuleCollider>();
            collider.center = Vector3.up;
            collider.height = 2f;
            collider.radius = 0.4f;

            crewPanel = CrewPanel.Create(menu, ui);
        }

        decor = new GameObject("Decor").transform;
        decor.SetParent(transform, false);

        for (int i = 0; i < Decor.All.Length; ++i)
        {
            if (Decor.Has(i))
                PlaceDecor(i);
        }

        shop = ShopPanel.Create(menu, this, ui);
        talk = TalkPanel.Create(ui);
        StartCoroutine(AfterJob());
    }

    public void PlaceDecor(int item)
    {
        Decor.Place(item, decor);
    }

    // The comic, the stars and the talk about the last job. After that it gets quiet again.
    private IEnumerator AfterJob()
    {
        DataManager.GlobalData data = DataManager.Instance.CurrentGlobalData;
        Stars.Result result = Stars.Last;
        Stars.Last = null;

        // A talk that was cut short by closing the page is still in the save.
        int job = data.PendingTalk - 1;
        yield return Comic.Play(job >= 0 ? StoryCatalog.ComicAfter(job) : null);

        // The first visit starts with the two upgrades of the tutorial.
        while (data.PlayedMainMenuTutorial == 0)
            yield return null;

        if (job >= 0 || result != null)
        {
            yield return talk.Show(result, job >= 0 ? StoryCatalog.After(job) : new[] { StoryCatalog.Again() });
            data.PendingTalk = 0;
            DataManager.Instance.SaveGlobalData();
        }

        if (crew != null)
            yield return Chat();
    }

    private IEnumerator Chat()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(9f, 16f));

            if (crew.activeInHierarchy)
                Speech.Say(crew.transform, BanterLines.Pick(smallTalk), 3f);
        }
    }

    private static void HideOldScenery(string name)
    {
        GameObject obj = GameObject.Find(name);

        if (obj != null)
            obj.SetActive(false);
    }

    public void OpenMap()
    {
        map.Open();
    }

    /// <summary>The van and the people stand between the camera and the board while the map is open.</summary>
    public void ShowPeople(bool visible)
    {
        menu.VanObject.SetActive(visible);
        menu.PlayerItemsManager.gameObject.SetActive(visible);
        decor.gameObject.SetActive(visible);

        if (crew != null)
            crew.SetActive(visible);
    }

    public void ShowMenu(bool visible)
    {
        menu.ShowMenu(visible);
        shop.ShowButton(visible);

        if (crewPanel != null)
            crewPanel.ShowButton(visible);
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0) || talk.IsOpen || IsOverUi())
            return;

        RaycastHit hit;

        if (!Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out hit, 50f, Physics.AllLayers, QueryTriggerInteraction.Collide))
            return;

        if (map.IsOpen)
            map.OnTap(hit.collider);
        else if (map.IsBoard(hit.collider))
            map.Open();
        else if (crew != null && hit.collider.gameObject == crew)
            crewPanel.Open();
    }

    private static bool IsOverUi()
    {
        EventSystem events = EventSystem.current;

        if (events.IsPointerOverGameObject())
            return true;

        for (int i = 0; i < Input.touchCount; ++i)
        {
            if (events.IsPointerOverGameObject(Input.GetTouch(i).fingerId))
                return true;
        }

        return false;
    }
}
