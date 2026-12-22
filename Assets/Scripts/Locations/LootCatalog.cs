using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Loot added after the original 31 items (0 to 30). The model has the same name in
/// Resources/Models/Props, the picture in Resources/LootIcons.
/// </summary>
public static class LootCatalog
{
    public class Item
    {
        public string Name;
        public int Worth;
        public ValuableObject.ValuableType Type;
        public ValuableObject.Size Size;
    }

    /// <summary>Not loot: the goal that is reached when the prisoner gets to the van.</summary>
    public const int Prisoner = 40;

    // The same numbers are used by Tools/Models/buildings.py.
    private static readonly Dictionary<int, Item> items = new Dictionary<int, Item>
    {
        { 32, Carry("gold_stack", 500, ValuableObject.Size.L) },
        { 33, Carry("money_bag", 350, ValuableObject.Size.S) },
        { 34, Carry("trophy", 120, ValuableObject.Size.S) },
        { 35, Carry("evidence", 80, ValuableObject.Size.S) },
        { 36, Drag("armour", 300, ValuableObject.Size.L) },
        { 37, Drag("throne", 900, ValuableObject.Size.XL) },
        { 38, Drag("chest", 800, ValuableObject.Size.L) },
        { 39, Carry("vase", 240, ValuableObject.Size.S) },
        { 41, Carry("grandma", 1000, ValuableObject.Size.S) },
        { 42, new Item { Name = "crown", Worth = 500, Type = ValuableObject.ValuableType.Pickable, Size = ValuableObject.Size.S } },
        { 43, Carry("candelabra", 200, ValuableObject.Size.S) }
    };

    public static bool Has(int index)
    {
        return items.ContainsKey(index);
    }

    public static Item Get(int index)
    {
        return items[index];
    }

    public static Sprite LoadIcon(int index)
    {
        return Resources.Load<Sprite>("LootIcons/" + items[index].Name);
    }

    private static Item Carry(string name, int worth, ValuableObject.Size size)
    {
        return new Item { Name = name, Worth = worth, Type = ValuableObject.ValuableType.Carryable, Size = size };
    }

    private static Item Drag(string name, int worth, ValuableObject.Size size)
    {
        return new Item { Name = name, Worth = worth, Type = ValuableObject.ValuableType.Draggable, Size = size };
    }
}
