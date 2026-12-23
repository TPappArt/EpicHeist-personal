using UnityEngine;

/// <summary>What loot sells for.</summary>
public static class LootPrices
{
    // Every price in the game is multiplied by this.
    private const float priceLevel = 0.5f;

    // Every van upgrade adds this part of the price, so the loot does not outgrow the shop.
    private const float perVanUpgrade = 0.25f;

    public static int Price(int relativeWorth, int vanUpgradeLevel)
    {
        return Mathf.RoundToInt(relativeWorth * (1f + perVanUpgrade * vanUpgradeLevel) * priceLevel * Gear.SellPrice);
    }
}
