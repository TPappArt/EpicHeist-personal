using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Builds a level from LevelCatalog: the walls of one level prefab, furnished with rooms
/// and hazards from others. Everything is placed before the level is switched on, so
/// objects that were swapped out never start running.
/// </summary>
public static class LevelComposer
{
    private enum Room { Hall, Side, Middle, Far, Corner }

    public static GameObject Build(LevelCatalog.Definition definition)
    {
        GameObject holder = new GameObject("ComposedLevel");
        holder.SetActive(false);

        Transform shell = Object.Instantiate(LoadLevel(definition.Shell), holder.transform).transform;

        foreach (Transform child in Children(shell))
        {
            if (IsHazard(child))
            {
                Object.DestroyImmediate(child.gameObject);
            }
            else if (!IsBlock(child))
            {
                foreach (Transform item in Children(child))
                {
                    if (!IsStructure(item))
                        Object.DestroyImmediate(item.gameObject);
                }
            }
        }

        Furnish(shell, Room.Hall, definition.Hall);
        Furnish(shell, Room.Side, definition.Side);
        Furnish(shell, Room.Middle, definition.Middle);
        Furnish(shell, Room.Far, definition.Far);
        Furnish(shell, Room.Corner, definition.Corner);

        foreach (string hazard in definition.Hazards)
            AddHazard(shell, hazard);

        Paint(shell, definition);

        holder.SetActive(true);
        return holder;
    }

    private static GameObject LoadLevel(int number)
    {
        return Resources.Load<GameObject>(ConstantStrings.LevelPathString + number);
    }

    private static void Furnish(Transform shell, Room room, int fromLevel)
    {
        if (fromLevel == 0)
            return;

        Transform source = LoadLevel(fromLevel).transform;

        foreach (Transform child in source)
        {
            if (IsHazard(child) || IsBlock(child))
                continue;

            foreach (Transform item in child)
            {
                if (IsStructure(item) || RoomAt(item.position) != room)
                    continue;

                GameObject copy = Object.Instantiate(item.gameObject, item.position, item.rotation, shell);
                copy.name = item.name;
            }
        }
    }

    private static void AddHazard(Transform shell, string hazard)
    {
        int split = hazard.IndexOf(':');
        Transform source = LoadLevel(int.Parse(hazard.Substring(0, split))).transform.Find(hazard.Substring(split + 1));

        if (source == null)
        {
            Debug.LogError("Level hazard not found: " + hazard);
            return;
        }

        GameObject copy = Object.Instantiate(source.gameObject, source.position, source.rotation, shell);
        copy.name = source.name;
    }

    private static void Paint(Transform shell, LevelCatalog.Definition definition)
    {
        Dictionary<string, Material> painted = new Dictionary<string, Material>();

        foreach (MeshRenderer renderer in shell.GetComponentsInChildren<MeshRenderer>(true))
        {
            bool isFloor = renderer.name.StartsWith("Ground");

            if (!isFloor && !renderer.name.StartsWith("Wall") && !renderer.name.StartsWith("Block"))
                continue;

            string html = isFloor ? definition.FloorColor : definition.WallColor;

            if (!painted.ContainsKey(html))
            {
                Color color;
                ColorUtility.TryParseHtmlString(html, out color);
                Material material = new Material(renderer.sharedMaterial);
                material.SetColor("_BaseColor", color);
                painted[html] = material;
            }

            renderer.sharedMaterial = painted[html];
        }
    }

    private static Room RoomAt(Vector3 position)
    {
        if (position.z >= 0f)
            return position.x >= 0f ? Room.Side : Room.Hall;

        if (position.x >= 0f)
            return Room.Far;

        return position.x >= -5f ? Room.Middle : Room.Corner;
    }

    private static bool IsStructure(Transform item)
    {
        return item.name == "Walls" || item.name.StartsWith("Ground");
    }

    private static bool IsBlock(Transform child)
    {
        return child.name.StartsWith("TopRightRight");
    }

    private static bool IsHazard(Transform child)
    {
        return child.name.StartsWith("SleepyMan") || child.name.StartsWith("AllSleepyMan") ||
            child.name.StartsWith("MotionDetector") || child.name.StartsWith("SurveillanceCamera");
    }

    private static List<Transform> Children(Transform parent)
    {
        List<Transform> children = new List<Transform>();

        foreach (Transform child in parent)
            children.Add(child);

        return children;
    }
}
