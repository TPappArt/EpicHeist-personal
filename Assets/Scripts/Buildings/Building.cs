using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A building of its own, with one or more floors, read from Resources/Buildings.
/// Tools/Models/buildings.py lays the buildings out and writes those files.
/// </summary>
public class Building : MonoBehaviour
{
    public const float StoreyHeight = 2.5f;

    /// <summary>The building being played, or null in the other levels.</summary>
    public static Building Current { get; private set; }

    /// <summary>How the goal is worded, when it is not "Steal".</summary>
    public string Opening { get; private set; }
    public LevelCatalog.Goal[] Goals { get; private set; }
    /// <summary>Seconds to get back to the van once the cops are called. 0 keeps the normal time.</summary>
    public float EscapeTime { get; private set; }
    /// <summary>Where the stairs come out, one spot per upper floor.</summary>
    public readonly List<Vector3> Landings = new List<Vector3>();
    public bool HasKey { get; private set; }

    private class Storey
    {
        public Transform Root;
        public readonly List<Renderer> Renderers = new List<Renderer>();
    }

    private class LooseItem
    {
        public Transform Transform;
        public Renderer[] Renderers;
        public bool Visible = true;
    }

    private readonly List<Storey> storeys = new List<Storey>();
    private readonly List<LooseItem> loot = new List<LooseItem>();
    private int shownStorey = -1;

    public static Building Create(string name)
    {
        GameObject root = new GameObject("Building_" + name);
        root.SetActive(false);

        Building building = root.AddComponent<Building>();
        Current = building;
        building.Construct(name);

        root.SetActive(true);
        return building;
    }

    private void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    public void PickUpKey()
    {
        HasKey = true;
        GameManager.Instance.ShowToast("You found the key!");
    }

    #region Construction

    private void Construct(string name)
    {
        List<LevelCatalog.Goal> goals = new List<LevelCatalog.Goal>();
        List<LevelCatalog.Goal> laterGoals = new List<LevelCatalog.Goal>();
        bool prisonerIsGone = Crew.IsFree;
        GuardLook look = GuardLook.Uniform;
        AddStorey(0);

        foreach (BuildingFile.Line line in BuildingFile.Read(name))
        {
            Transform storey = storeys[storeys.Count - 1].Root;

            switch (line.Kind)
            {
                case "floor":
                    if (line.Int(0) > 0)
                        AddStorey(line.Int(0));
                    break;
                case "box":
                case "prop":
                    BuildingFile.Place(line, storey);
                    break;
                case "loot":
                    PlaceLoot(line, storey);
                    break;
                case "item":
                    PlaceItem(line, storey);
                    break;
                case "cash":
                    PlaceCopy(LevelPieces.Find("MoneyPickable"), line.Vector(0), 0f, storey);
                    break;
                case "coffee":
                    PlaceCopy(LevelPieces.Find("P_Cup"), line.Vector(0), 0f, storey);
                    break;
                case "camera":
                    PlaceWatcher("SurveillanceCamera (2)", line, storey);
                    break;
                case "sensor":
                    PlaceWatcher("MotionDetector", line, storey);
                    break;
                case "guard":
                    PlaceGuard(line, look, storey);
                    break;
                case "look":
                    look = (GuardLook)Enum.Parse(typeof(GuardLook), line.Text(0), true);
                    break;
                case "stairs":
                    Stairs.Create(line.Vector(0), storey);
                    Landings.Add(line.Vector(0) + new Vector3(0f, StoreyHeight, -3.6f));
                    break;
                case "vault":
                    Door.Create(line.Text(3), line.Vector(0), Door.LockType.Safecracker, storey);
                    break;
                case "celldoor":
                    Door door = Door.Create(line.Text(3), line.Vector(0), Door.LockType.Key, storey);

                    if (prisonerIsGone)
                        door.Open(true);
                    break;
                case "key":
                    if (!prisonerIsGone)
                        KeyPickup.Create(line.Vector(0), storey);
                    break;
                case "prisoner":
                    if (!prisonerIsGone)
                        Prisoner.Create(line.Vector(0), storey);
                    break;
                case "opening":
                    if (!prisonerIsGone)
                        Opening = line.Rest(0);
                    break;
                case "escape":
                    EscapeTime = line.Float(0);
                    break;
                case "goal":
                    goals.Add(ReadGoal(line));
                    break;
                case "again":
                    laterGoals.Add(ReadGoal(line));
                    break;
            }
        }

        Goals = (prisonerIsGone && laterGoals.Count > 0 ? laterGoals : goals).ToArray();
        CollectRenderers();
    }

    private void AddStorey(int number)
    {
        Transform root = new GameObject("Floor" + number).transform;
        root.SetParent(transform, false);
        storeys.Add(new Storey { Root = root });
    }

    private static LevelCatalog.Goal ReadGoal(BuildingFile.Line line)
    {
        return new LevelCatalog.Goal
        {
            Count = line.Int(0),
            Pocket = line.Int(1) == 1,
            Items = Array.ConvertAll(line.Text(2).Split(','), int.Parse),
            Text = line.Rest(3)
        };
    }

    private static void PlaceLoot(BuildingFile.Line line, Transform storey)
    {
        int index = line.Int(1);
        LootCatalog.Item item = LootCatalog.Get(index);
        Vector3 size = line.Vector(6);

        GameObject obj = ModelLibrary.Prop(line.Text(0), storey);
        obj.SetActive(false);
        obj.tag = ConstantStrings.ItemEngageableTag;
        obj.transform.localPosition = line.Vector(2);
        obj.transform.localRotation = Quaternion.Euler(0f, line.Float(5), 0f);

        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.size = size;
        box.center = Vector3.up * size.y / 2f;

        if (item.Type == ValuableObject.ValuableType.Pickable)
        {
            box.isTrigger = true;
        }
        else
        {
            // The same settings as on the original loot.
            Rigidbody body = obj.AddComponent<Rigidbody>();
            body.drag = 1f;
            body.angularDrag = 1f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        obj.AddComponent<ValuableObject>().Setup(index, item.Type, item.Size, item.Worth);
        obj.SetActive(true);
    }

    private static void PlaceItem(BuildingFile.Line line, Transform storey)
    {
        PlaceCopy(LevelPieces.FindItem(line.Int(0)), line.Vector(1), line.Float(4), storey);
    }

    private static void PlaceCopy(GameObject original, Vector3 position, float heading, Transform storey)
    {
        if (original == null)
            return;

        Transform source = original.transform;

        // Some models lie on their back in the file, so look for the axis that points sideways.
        Vector3 facing = Mathf.Abs(source.forward.y) > 0.9f ? source.up : source.forward;
        float turned = Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;

        GameObject copy = Instantiate(original, storey);
        copy.name = original.name;
        // The only necklace in the first nine levels is switched off there.
        copy.SetActive(true);
        copy.transform.rotation = Quaternion.Euler(0f, heading - turned, 0f) * source.rotation;
        copy.transform.localScale = source.lossyScale;
        copy.transform.position = Vector3.zero;
        copy.transform.position = position - Vector3.up * BottomOf(copy);
    }

    private static float BottomOf(GameObject obj)
    {
        BoxCollider box = obj.GetComponent<BoxCollider>();

        if (box == null)
            return 0f;

        float bottom = float.MaxValue;

        for (int i = 0; i < 8; ++i)
        {
            Vector3 corner = new Vector3((i & 1) - 0.5f, (i >> 1 & 1) - 0.5f, (i >> 2 & 1) - 0.5f);
            bottom = Mathf.Min(bottom, obj.transform.TransformPoint(box.center + Vector3.Scale(box.size, corner)).y);
        }

        return bottom;
    }

    // Cameras and motion sensors: a place on a wall and the two directions to turn between.
    private static void PlaceWatcher(string piece, BuildingFile.Line line, Transform storey)
    {
        GameObject original = LevelPieces.Find(piece);

        if (original == null)
            return;

        GameObject copy = Instantiate(original, storey);
        copy.transform.SetPositionAndRotation(line.Vector(0) + Vector3.up * original.transform.position.y, Quaternion.identity);

        SurveillanceCameraScript script = copy.GetComponentInChildren<SurveillanceCameraScript>(true);
        script.SetSweep(line.Float(3), line.Float(4));
        script.transform.localRotation = Quaternion.Euler(script.transform.localEulerAngles.x, line.Float(3), 0f);
    }

    private static void PlaceGuard(BuildingFile.Line line, GuardLook look, Transform storey)
    {
        GameObject original = LevelPieces.Find("SleepyMan");

        if (original == null)
            return;

        Vector3[] path = new Vector3[line.Count / 3];

        for (int i = 0; i < path.Length; ++i)
            path[i] = line.Vector(i * 3);

        GameObject guard = Instantiate(original, path[0], original.transform.rotation, storey);
        guard.name = "Guard";
        SleepyManScript script = guard.GetComponent<SleepyManScript>();
        script.OwnPath = path;
        script.Look = look;
        Costume.MakeGuard(guard.transform, look);
    }

    #endregion

    #region Floors

    // The floors above the player are hidden, otherwise they would cover everything.
    private void CollectRenderers()
    {
        foreach (Storey storey in storeys)
        {
            foreach (Transform child in storey.Root)
            {
                if (child.GetComponent<ValuableObject>() != null)
                    loot.Add(new LooseItem { Transform = child, Renderers = EnabledRenderers(child) });
                else
                    storey.Renderers.AddRange(EnabledRenderers(child));
            }
        }
    }

    private static Renderer[] EnabledRenderers(Transform root)
    {
        return Array.FindAll(root.GetComponentsInChildren<Renderer>(true), renderer => renderer.enabled);
    }

    /// <summary>Lets things that are added later follow the floor they stand on.</summary>
    public void AddToFloor(int storey, Renderer renderer)
    {
        storeys[storey].Renderers.Add(renderer);
        renderer.enabled = storey <= Mathf.Max(0, shownStorey);
    }

    public static int StoreyAt(float height)
    {
        return Mathf.Max(0, Mathf.RoundToInt(height / StoreyHeight));
    }

    private void Update()
    {
        if (storeys.Count == 1)
            return;

        int storey = StoreyAt(GameManager.Instance.PlayerScript.transform.position.y);

        if (storey != shownStorey)
        {
            shownStorey = storey;

            for (int i = 0; i < storeys.Count; ++i)
            {
                foreach (Renderer renderer in storeys[i].Renderers)
                {
                    if (renderer != null)
                        renderer.enabled = i <= storey;
                }
            }
        }

        foreach (LooseItem item in loot)
        {
            // Loot moves between floors, so go by where it is now.
            bool visible = item.Transform.position.y < (storey + 0.7f) * StoreyHeight;

            if (visible == item.Visible)
                continue;

            item.Visible = visible;

            foreach (Renderer renderer in item.Renderers)
                renderer.enabled = visible;
        }
    }

    #endregion
}
