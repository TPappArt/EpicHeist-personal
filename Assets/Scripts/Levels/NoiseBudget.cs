using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// How much noise a level puts up with. It is measured from the loot of the level and the way
/// back to the van, so that a full first van, or everything there is in a small house, fills
/// the noise bar to 90% for a character without upgrades who picks the quieter things.
/// </summary>
public static class NoiseBudget
{
    private const float fullVanShare = 0.9f;

    // What a tidy walk makes more than the shortest way, measured in the first level.
    private const float detour = 1.02f;

    // The goals alone never take more than this, however heavy and far away they are.
    private const float goalsShare = 0.75f;

    // No level puts up with more than this for the sake of the other loot.
    private const float mostForExtras = 90f;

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

        float goals = 0f, extras = 0f;
        int taken = 0;

        foreach (ObjectivesManager.ObjCountAndIndexesClass goal in ObjectivesManager.Instance.Goals)
        {
            for (int i = 0; i < goal.ObjCount && !goal.NotCountableInVan; ++i)
            {
                ValuableObject loot = rest.Find(item => System.Array.IndexOf(goal.AllObjIndexes, item.ItemIndex) >= 0);

                if (loot == null)
                    break;

                goals += Noise(loot, ways[loot]);
                rest.Remove(loot);
                ++taken;
            }
        }

        // The rest of the van is filled from the quieter half. Greed for the heavy things wakes the owner.
        int quiet = (rest.Count + 1) / 2;

        for (int i = 0; i < quiet; ++i)
            extras += Noise(rest[i], ways[rest[i]]) / quiet * Mathf.Clamp(vanRoom - taken, 0, rest.Count);

        float budget = Mathf.Max(
            Mathf.Min((goals + extras) * detour / fullVanShare, mostForExtras), goals * detour / goalsShare);

        if (DataManager.Instance.IsPreview)
        {
            Debug.Log("Noise budget: " + budget.ToString("0.0") + ", " + taken + " goals make " + goals.ToString("0.0")
                + ", other loot " + string.Join(" ", rest.ConvertAll(loot => Noise(loot, ways[loot]).ToString("0.0")).ToArray()));
        }

        return budget;
    }

    private static float Noise(ValuableObject loot, float way)
    {
        return (way + doorToVan) / (walkSpeed * loot.CarrySpeed(0)) / loot.NoiseFrequency;
    }
}
