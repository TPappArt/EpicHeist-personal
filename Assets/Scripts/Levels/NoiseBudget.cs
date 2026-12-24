using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// How much noise a level puts up with. It is measured from the loot of the level and the way
/// back to the van, so that a full first van, or everything there is in a small house, fills
/// the noise bar to 90% for a character without upgrades.
/// </summary>
public static class NoiseBudget
{
    private const float fullVanShare = 0.9f;

    // Nobody walks the shortest way: a bit of room for turning and going around things.
    private const float detour = 1.1f;

    private const float walkSpeed = 3f;
    private const float doorToVan = 3.6f;

    /// <summary>
    /// The seconds the noise bar lasts, or 0 when nothing in the level makes noise. Call it
    /// when the level and its goals are ready.
    /// </summary>
    public static float Measure(int vanRoom)
    {
        Dictionary<ValuableObject, float> ways = HidingSpots.WaysToDoor();
        List<ValuableObject> rest = new List<ValuableObject>(ways.Keys);
        rest.RemoveAll(loot => loot.Type == ValuableObject.ValuableType.Pickable);
        rest.Sort((a, b) => Noise(a, ways[a]).CompareTo(Noise(b, ways[b])));

        float total = 0f;
        int taken = 0;

        foreach (ObjectivesManager.ObjCountAndIndexesClass goal in ObjectivesManager.Instance.Goals)
        {
            for (int i = 0; i < goal.ObjCount && !goal.NotCountableInVan; ++i)
            {
                ValuableObject loot = rest.Find(item => System.Array.IndexOf(goal.AllObjIndexes, item.ItemIndex) >= 0);

                if (loot == null)
                    break;

                total += Noise(loot, ways[loot]);
                rest.Remove(loot);
                ++taken;
            }
        }

        // Anything can come along with the goals, so the rest of the van counts as average loot.
        if (rest.Count > 0)
        {
            float average = 0f;
            rest.ForEach(loot => average += Noise(loot, ways[loot]) / rest.Count);
            total += average * Mathf.Clamp(vanRoom - taken, 0, rest.Count);
        }

        float budget = total * detour / fullVanShare;

        if (DataManager.Instance.IsPreview)
            Debug.Log("Noise budget: " + budget.ToString("0.0") + ", goals take " + taken + ", other loot " + rest.Count);

        return budget;
    }

    private static float Noise(ValuableObject loot, float way)
    {
        return (way + doorToVan) / (walkSpeed * loot.CarrySpeed(0)) / loot.NoiseFrequency;
    }
}
