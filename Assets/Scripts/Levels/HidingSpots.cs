using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Finds floor the player can walk to in the loaded level, so clothes are never
/// hidden inside furniture or in a corner nobody can reach.
/// </summary>
public static class HidingSpots
{
    private const float step = 0.25f;
    private const float minX = -9.75f, minZ = -7f;
    private const int columns = 59, rows = 48;
    private static readonly Vector3 frontDoor = new Vector3(-5f, 0f, 4f);

    /// <summary>
    /// Picks a spot far from the front door. The same level always gives the same spot.
    /// </summary>
    public static bool TryFind(int levelIndex, out Vector3 spot)
    {
        List<Vector3> reachable = Reachable();
        List<Vector3> roomy = reachable.FindAll(position => IsFree(position, 0.42f));

        spot = Vector3.zero;

        if (roomy.Count == 0)
            return false;

        // Reachable() lists spots nearest first by walking distance: use the far third.
        int first = roomy.Count * 2 / 3;
        spot = roomy[first + (levelIndex * 37) % (roomy.Count - first)];
        return true;
    }

    public static List<Vector3> Reachable()
    {
        Physics.SyncTransforms();

        List<Vector3> found = new List<Vector3>();
        bool[,] seen = new bool[columns, rows];
        Queue<Vector2Int> open = new Queue<Vector2Int>();

        Vector2Int start = new Vector2Int(
            Mathf.RoundToInt((frontDoor.x - minX) / step), Mathf.RoundToInt((frontDoor.z - minZ) / step));
        seen[start.x, start.y] = true;
        open.Enqueue(start);

        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        while (open.Count > 0)
        {
            Vector2Int cell = open.Dequeue();
            found.Add(ToWorld(cell));

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = cell + direction;

                if (next.x < 0 || next.y < 0 || next.x >= columns || next.y >= rows || seen[next.x, next.y])
                    continue;

                seen[next.x, next.y] = true;

                if (IsFree(ToWorld(next), 0.22f))
                    open.Enqueue(next);
            }
        }

        return found;
    }

    /// <summary>Logs any loot the player cannot walk up to. Used when previewing a level.</summary>
    public static void LogUnreachableLoot(GameObject[] lootObjects)
    {
        List<Vector3> reachable = Reachable();
        int unreachable = 0;

        foreach (GameObject loot in lootObjects)
        {
            Bounds bounds = loot.GetComponent<Collider>().bounds;
            bounds.Expand(new Vector3(1.4f, 10f, 1.4f));

            if (!reachable.Exists(position => bounds.Contains(position)))
            {
                Debug.LogWarning("Cannot reach: " + loot.name + " at " + loot.transform.position);
                ++unreachable;
            }
        }

        Debug.Log("Level check: " + lootObjects.Length + " pieces of loot, " + unreachable +
            " out of reach, " + reachable.Count + " floor spots");
    }

    private static Vector3 ToWorld(Vector2Int cell)
    {
        return new Vector3(minX + cell.x * step, 0f, minZ + cell.y * step);
    }

    private static bool IsFree(Vector3 position, float halfWidth)
    {
        return !Physics.CheckBox(position + Vector3.up * 0.7f, new Vector3(halfWidth, 0.45f, halfWidth),
            Quaternion.identity, Physics.AllLayers, QueryTriggerInteraction.Ignore);
    }
}
