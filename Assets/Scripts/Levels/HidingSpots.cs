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
        List<Collider> guards = SwitchOffGuards();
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

    /// <summary>Guards walk on, so one that happens to stand in a doorway does not close it.</summary>
    private static List<Collider> SwitchOffGuards()
    {
        List<Collider> guards = new List<Collider>();

        foreach (SleepyManScript guard in Object.FindObjectsOfType<SleepyManScript>())
            guards.AddRange(guard.GetComponentsInChildren<Collider>());

        guards.RemoveAll(collider => !collider.enabled);
        guards.ForEach(collider => collider.enabled = false);
        return guards;
    }

    /// <summary>
    /// Logs every item of loot with its walking gap, so a goal that is missing or out of
    /// reach shows up in the browser console. Used when previewing a level.
    /// </summary>
    public static void LogLoot()
    {
        // Locks do not count, only walls and furniture.
        List<Collider> locks = new List<Collider>();

        foreach (Door door in Object.FindObjectsOfType<Door>())
            locks.Add(door.GetComponent<Collider>());

        locks.RemoveAll(collider => !collider.enabled);
        locks.ForEach(collider => collider.enabled = false);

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
