using System.Collections.Generic;
using UnityEngine;

/// <summary>Finds furniture, pickups, guards and cameras in the first nine levels, to use copies of them elsewhere.</summary>
public static class LevelPieces
{
    private static readonly Dictionary<string, GameObject> byName = new Dictionary<string, GameObject>();
    private static readonly Dictionary<int, GameObject> byItem = new Dictionary<int, GameObject>();
    private static bool loaded;

    public static GameObject Find(string name)
    {
        Load();

        GameObject piece;

        if (!byName.TryGetValue(name, out piece))
            Debug.LogError("Not in any level: " + name);

        return piece;
    }

    public static GameObject FindItem(int index)
    {
        Load();

        GameObject piece;

        if (!byItem.TryGetValue(index, out piece))
            Debug.LogError("No level has loot item " + index);

        return piece;
    }

    private static void Load()
    {
        if (loaded)
            return;

        loaded = true;

        for (int level = 1; level <= LevelCatalog.PrefabLevels; ++level)
        {
            GameObject prefab = Resources.Load<GameObject>(ConstantStrings.LevelPathString + level);

            foreach (Transform piece in prefab.GetComponentsInChildren<Transform>(true))
            {
                if (!byName.ContainsKey(piece.name))
                    byName.Add(piece.name, piece.gameObject);

                ValuableObject item = piece.GetComponent<ValuableObject>();

                if (item != null && item.ItemIndex >= 0 && !byItem.ContainsKey(item.ItemIndex))
                    byItem.Add(item.ItemIndex, piece.gameObject);
            }
        }
    }
}
