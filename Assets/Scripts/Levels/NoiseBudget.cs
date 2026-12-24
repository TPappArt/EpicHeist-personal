using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// How much noise a level puts up with. It is measured from the loot of the level and the way
/// back to the van, for the character a player can afford by then. In the first level everything
/// there is comes to 90% of the noise bar for a character without upgrades. Later levels expect
/// upgrades and leave less room for other loot, so that somebody who never buys any needs coffee
/// first, and gets stuck in the end.
/// </summary>
public static class NoiseBudget
{
    private const float fullVanShare = 0.9f;

    // What a tidy walk makes more than the shortest way, measured in the first level.
    private const float detour = 1.02f;

    // The goals alone never take more than this of the bar, in the first and in the last level.
    private const float firstGoalsShare = 0.75f, lastGoalsShare = 0.85f;

    // Room for other loot that is left in the last level, in pieces.
    private const float lastExtras = 0.5f;

    // No level puts up with more than this for the sake of the other loot.
    private const float mostForExtras = 90f;

    // The character upgrades expected in the last level, and how late they come. A player who
    // sells everything with the 20% bonus and spends the money on a bit of everything has about 12.
    private const float lastUpgrades = 10f, upgradeCurve = 1.4f;

    private const float walkSpeed = 3f;
    private const float doorToVan = 3.6f;

    /// <summary>
    /// The seconds the noise bar lasts, or 0 when nothing in the level makes noise. Call it
    /// when the level and its goals are ready. Progress is 0 for the first job and 1 for the last.
    /// </summary>
    public static float Measure(int vanRoom, float progress)
    {
        float upgrades = lastUpgrades * Mathf.Pow(progress, upgradeCurve);

        Dictionary<ValuableObject, float> ways = HidingSpots.WaysToDoor();
        List<ValuableObject> rest = new List<ValuableObject>(ways.Keys);
        List<ValuableObject> wanted = new List<ValuableObject>();
        rest.RemoveAll(loot => loot.Type == ValuableObject.ValuableType.Pickable);
        rest.Sort((a, b) => Noise(a, ways[a], upgrades).CompareTo(Noise(b, ways[b], upgrades)));

        foreach (ObjectivesManager.ObjCountAndIndexesClass goal in ObjectivesManager.Instance.Goals)
        {
            for (int i = 0; i < goal.ObjCount && !goal.NotCountableInVan; ++i)
            {
                ValuableObject loot = rest.Find(item => System.Array.IndexOf(goal.AllObjIndexes, item.ItemIndex) >= 0);

                if (loot == null)
                    break;

                wanted.Add(loot);
                rest.Remove(loot);
            }
        }

        float goals = 0f, extras = 0f;
        wanted.ForEach(loot => goals += Noise(loot, ways[loot], upgrades));

        // The rest of the van is filled from the quieter half. Greed for the heavy things wakes the owner.
        int quiet = (rest.Count + 1) / 2;
        float room = Mathf.Clamp(vanRoom - wanted.Count, 0, rest.Count);

        // Without a goal to carry, the other loot is all there is to be careful about.
        if (wanted.Count > 0)
            room = Mathf.Min(room, Mathf.Lerp(vanRoom - wanted.Count, lastExtras, progress));

        for (int i = 0; i < quiet; ++i)
            extras += Noise(rest[i], ways[rest[i]], upgrades) / quiet * room;

        float budget = detour * Mathf.Max(
            Mathf.Min((goals + extras) / fullVanShare, mostForExtras),
            goals / Mathf.Lerp(firstGoalsShare, lastGoalsShare, progress));

        if (DataManager.Instance.IsPreview)
        {
            float untrained = 0f;
            wanted.ForEach(loot => untrained += Noise(loot, ways[loot], 0f));

            Debug.Log("Noise budget: " + budget.ToString("0.0") + ", progress " + progress.ToString("0.00")
                + ", expects " + upgrades.ToString("0.0") + " upgrades, " + wanted.Count + " goals take "
                + (goals * detour / budget).ToString("0%") + ", without upgrades " + (untrained * detour / budget).ToString("0%")
                + ", one more thing " + (extras / Mathf.Max(room, 0.01f) / budget).ToString("0%"));
        }

        return budget;
    }

    private static float Noise(ValuableObject loot, float way, float upgrades)
    {
        return (way + doorToVan) / (walkSpeed * loot.CarrySpeed(upgrades)) / loot.NoiseFrequency
            / (1f + upgrades * GameManager.SilencePerUpgrade);
    }
}
