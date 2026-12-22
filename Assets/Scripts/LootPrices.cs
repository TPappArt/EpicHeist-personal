using UnityEngine;

/// <summary>What loot sells for.</summary>
public static class LootPrices
{
    // Every price in the game is multiplied by this.
    private const float priceLevel = 0.5f;

    public static int Price(int relativeWorth, int vanUpgradeLevel)
    {
        return Mathf.RoundToInt((relativeWorth + (relativeWorth / 2 + 7) * vanUpgradeLevel) * priceLevel);
    }
}
