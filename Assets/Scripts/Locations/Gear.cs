/// <summary>Things from the shop that help on every job. Each can be bought several times and gets better.</summary>
public static class Gear
{
    public class Item
    {
        public string Name;
        public string Text;
        public string Icon;
        /// <summary>The price of each step.</summary>
        public int[] Prices;
    }

    // The numbers are stored in saves: add new ones at the end.
    private const int socks = 0, gloves = 1, thermos = 2, sneakers = 3, scales = 4;

    public static readonly Item[] All =
    {
        new Item { Name = "Woolly Socks", Text = "You make 10% less noise.", Icon = "socks", Prices = new[] { 750, 2250, 5500 } },
        new Item { Name = "Sticky Gloves", Text = "You grab things 15% faster.", Icon = "gloves", Prices = new[] { 1000, 3000, 7000 } },
        new Item { Name = "Big Thermos", Text = "Coffee works 25% better.", Icon = "thermos", Prices = new[] { 900, 2500, 6000 } },
        new Item { Name = "Fast Sneakers", Text = "You walk 5% faster.", Icon = "sneakers", Prices = new[] { 1250, 3500, 8000 } },
        new Item { Name = "Vinnie's Scales", Text = "Everything sells for 5% more.", Icon = "scales", Prices = new[] { 1500, 4500, 9000, 17500 } }
    };

    private static int[] Levels { get { return DataManager.Instance.CurrentGlobalData.Gear; } }

    public static int LevelOf(int item)
    {
        return Levels[item];
    }

    public static bool IsComplete(int item)
    {
        return Levels[item] >= All[item].Prices.Length;
    }

    public static void Add(int item)
    {
        ++Levels[item];
    }

    public static float ExtraSilence { get { return 0.1f * Levels[socks]; } }
    public static float GrabTime { get { return 1f - 0.15f * Levels[gloves]; } }
    public static float Coffee { get { return 1f + 0.25f * Levels[thermos]; } }
    public static float WalkSpeed { get { return 1f + 0.05f * Levels[sneakers]; } }
    public static float SellPrice { get { return 1f + 0.05f * Levels[scales]; } }
}
