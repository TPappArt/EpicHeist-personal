using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds floor the player can walk to in the loaded level, so clothes are never
/// hidden inside furniture or in a corner nobody can reach.
/// </summary>
public static class HidingSpots
{
    private const float step = 0.25f;
    private const float minX = -9.75f, minZ = -10f;
    private const int columns = 59, rows = 60;
    private const float reach = 0.9f;
    private const float stairLength = 3.6f;
    private static readonly Vector3 frontDoor = new Vector3(-5f, 0f, 4f);

    /// <summary>
    /// Picks a spot far from the front door, or from the stairs on the upper floors. The same
    /// level always gives the same spot.
    /// </summary>
    public static bool TryFind(int levelIndex, int floor, out Vector3 spot)
    {
        List<Vector3> reachable = Reachable(floor == 0 ? frontDoor : Building.Current.Landings[floor - 1]);
        List<Vector3> roomy = reachable.FindAll(position => IsFree(position, 0.42f));

        spot = Vector3.zero;

        if (roomy.Count == 0)
            return false;

        // Reachable() lists spots nearest first by walking distance: use the far third.
        int first = roomy.Count * 2 / 3;
        spot = roomy[first + ((levelIndex + floor * 4) * 37) % (roomy.Count - first)];
        return true;
    }

    public static List<Vector3> Reachable()
    {
        return Reachable(frontDoor);
    }

    /// <summary>Every spot that can be walked to from the start, on the same floor.</summary>
    private static List<Vector3> Reachable(Vector3 from)
    {
        // Guards walk on, so one that happens to stand in a doorway does not close it.
        List<Collider> guards = SwitchOff<SleepyManScript>();
        Physics.SyncTransforms();

        List<Vector3> found = new List<Vector3>();
        bool[,] seen = new bool[columns, rows];
        Queue<Vector2Int> open = new Queue<Vector2Int>();

        Vector2Int start = new Vector2Int(
            Mathf.RoundToInt((from.x - minX) / step), Mathf.RoundToInt((from.z - minZ) / step));
        seen[start.x, start.y] = true;
        open.Enqueue(start);

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();
            found.Add(ToWorld(cell, from.y));

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = cell + direction;

                if (next.x < 0 || next.y < 0 || next.x >= columns || next.y >= rows || seen[next.x, next.y])
                    continue;

                seen[next.x, next.y] = true;

                if (IsFree(ToWorld(next, from.y), 0.22f))
                    open.Enqueue(next);
            }
        }

        guards.ForEach(collider => collider.enabled = true);
        return found;
    }

    private static List<Collider> SwitchOff<T>() where T : Component
    {
        List<Collider> colliders = new List<Collider>();

        foreach (T owner in Object.FindObjectsOfType<T>())
            colliders.AddRange(owner.GetComponentsInChildren<Collider>());

        colliders.RemoveAll(collider => !collider.enabled);
        colliders.ForEach(collider => collider.enabled = false);
        return colliders;
    }

    /// <summary>How far each piece of loot is from the front door, on foot. Leaves out what cannot be reached.</summary>
    public static Dictionary<ValuableObject, float> WaysToDoor()
    {
        List<Collider> locks = SwitchOff<Door>();
        List<Collider> guards = SwitchOff<SleepyManScript>();
        Physics.SyncTransforms();

        ValuableObject[] allLoot = Object.FindObjectsOfType<ValuableObject>();
        Dictionary<ValuableObject, float> ways = new Dictionary<ValuableObject, float>();
        List<Vector3> landings = Building.Current != null ? Building.Current.Landings : new List<Vector3>();
        Vector3 start = frontDoor;
        float before = 0f;

        for (int floor = 0; floor <= landings.Count; ++floor)
        {
            Dictionary<Vector2Int, float> walked = Walk(start);

            foreach (ValuableObject loot in allLoot)
            {
                Bounds bounds = loot.GetComponent<Collider>().bounds;

                if (bounds.min.y < start.y - 0.5f || bounds.min.y > start.y + 2.2f)
                    continue;

                float way = Nearest(walked, bounds, start.y);

                if (way < float.MaxValue)
                    ways[loot] = before + way;
            }

            if (floor == landings.Count)
                break;

            // The foot of the stairs is right under where they come out, a stair length towards the door.
            Vector3 foot = new Vector3(landings[floor].x, start.y, landings[floor].z + stairLength);
            float toStairs = Nearest(walked, new Bounds(foot, Vector3.one * 0.5f), start.y);

            if (toStairs == float.MaxValue)
                break;

            before += toStairs + stairLength;
            start = landings[floor];
        }

        guards.ForEach(collider => collider.enabled = true);
        locks.ForEach(collider => collider.enabled = true);
        return ways;
    }

    // The walk to the spot next to something, or MaxValue when nobody gets close enough to grab it.
    private static float Nearest(Dictionary<Vector2Int, float> walked, Bounds bounds, float height)
    {
        float best = float.MaxValue;

        foreach (KeyValuePair<Vector2Int, float> cell in walked)
        {
            Vector3 position = ToWorld(cell.Key, height);
            Vector3 offset = bounds.ClosestPoint(position) - position;
            offset.y = 0f;

            if (offset.magnitude < reach)
                best = Mathf.Min(best, cell.Value + offset.magnitude);
        }

        return best;
    }

    /// <summary>The length of the shortest way to every spot of a floor, diagonals too.</summary>
    private static Dictionary<Vector2Int, float> Walk(Vector3 from)
    {
        Dictionary<Vector2Int, float> walked = new Dictionary<Vector2Int, float>();
        Dictionary<Vector2Int, bool> free = new Dictionary<Vector2Int, bool>();
        Queue<Vector2Int> open = new Queue<Vector2Int>();

        Vector2Int start = new Vector2Int(
            Mathf.RoundToInt((from.x - minX) / step), Mathf.RoundToInt((from.z - minZ) / step));
        walked[start] = 0f;
        open.Enqueue(start);

        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();

            for (int x = -1; x <= 1; ++x)
            {
                for (int y = -1; y <= 1; ++y)
                {
                    Vector2Int next = cell + new Vector2Int(x, y);
                    float way = walked[cell] + step * Mathf.Sqrt(x * x + y * y);
                    float known;
                    bool isFree;

                    if (next.x < 0 || next.y < 0 || next.x >= columns || next.y >= rows
                        || (walked.TryGetValue(next, out known) && known <= way + 0.001f))
                        continue;

                    if (!free.TryGetValue(next, out isFree))
                        free[next] = isFree = IsFree(ToWorld(next, from.y), 0.22f);

                    if (!isFree)
                        continue;

                    walked[next] = way;
                    open.Enqueue(next);
                }
            }
        }

        return walked;
    }

    /// <summary>
    /// Logs every item of loot with its walking gap, so a goal that is missing or out of
    /// reach shows up in the browser console. Used when previewing a level.
    /// </summary>
    public static void LogLoot()
    {
        // Locks do not count, only walls and furniture.
        List<Collider> locks = SwitchOff<Door>();

        List<Vector3> reachable = Reachable();

        if (Building.Current != null)
        {
            foreach (Vector3 landing in Building.Current.Landings)
                reachable.AddRange(Reachable(landing));
        }

        locks.ForEach(collider => collider.enabled = true);

        List<string> lines = new List<string>();

        foreach (ValuableObject loot in Object.FindObjectsOfType<ValuableObject>())
        {
            Collider collider = loot.GetComponent<Collider>();
            float gap = float.MaxValue;

            foreach (Vector3 position in reachable)
            {
                Vector3 offset = collider.bounds.ClosestPoint(position) - position;

                if (Mathf.Abs(offset.y) > 1.5f)
                    continue;

                offset.y = 0f;
                gap = Mathf.Min(gap, offset.magnitude);
            }

            lines.Add(loot.ItemIndex + " " + loot.name + " " + gap.ToString("0.00"));
        }

        Debug.Log("Level check: " + reachable.Count + " floor spots; loot (id name gap): " +
            string.Join(", ", lines.ToArray()));
    }

    private static Vector3 ToWorld(Vector2Int cell, float height)
    {
        return new Vector3(minX + cell.x * step, height, minZ + cell.y * step);
    }

    private static bool IsFree(Vector3 position, float halfWidth)
    {
        return !Physics.CheckBox(position + Vector3.up * 0.7f, new Vector3(halfWidth, 0.45f, halfWidth),
            Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);
    }
}
