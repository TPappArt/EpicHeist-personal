/// <summary>
/// Levels 1 to 9 are prefabs. Levels 10 to 15 are put together from the rooms of those
/// prefabs by LevelComposer, from the entries in Extra. Levels 16 and up are buildings of
/// their own, laid out in Tools/Models/buildings.py and built by Building.
///
/// Rooms seen from the van (the hall is the first room you enter):
///
///   Side  | Hall (double width)
///   ------+---------+--------
///   Far   | Middle  | Corner
/// </summary>
public static class LevelCatalog
{
    public const int PrefabLevels = 9;
    public const int LastRegularLevel = 14;

    // Level indexes of the buildings.
    public const int Bank = 15;
    public const int Prison = 16;
    public const int Castle = 17;
    public const int PowerPlant = 30;
    public const int Museum = 31;
    public const int PoliceStation = 32;

    /// <summary>File names in Resources/Buildings, starting with the level after LastRegularLevel.</summary>
    private static readonly string[] buildings = 
    {
        "Bank", "Prison", "Castle",
        "Flat2B", "Laundry", "Penthouse",
        "Grocery", "MusicShop", "JewelleryStore",
        "Startup", "LawFirm", "Headquarters",
        "BikerGarage", "Casino", "BigTuna",
        "PowerPlant", "Museum", "PoliceStation"
    };

    public class Goal
    {
        public string Text;
        public int Count;
        public int[] Items;
        /// <summary>Small loot goes in a pocket and takes no room in the van.</summary>
        public bool Pocket;
    }

    public class Definition
    {
        /// <summary>Level whose walls and doorways are used.</summary>
        public int Shell;
        /// <summary>Level each room's furniture comes from. 0 leaves the room out.</summary>
        public int Hall, Side, Middle, Far, Corner;
        /// <summary>Guards, cameras and sensors, as "level:object name".</summary>
        public string[] Hazards;
        public string WallColor;
        public string FloorColor;
        /// <summary>Keep the goals that need van space at 3 or fewer, the size of the first van.</summary>
        public Goal[] Goals;
    }

    public static readonly Definition[] Extra =
    {
        // 10: the accountant
        new Definition
        {
            Shell = 5, Hall = 3, Middle = 5, Corner = 7,
            Hazards = new[] { "7:SurveillanceCamera (1)" },
            WallColor = "#3FB8AF", FloorColor = "#2A6F78",
            Goals = new[]
            {
                new Goal { Text = "computer", Count = 1, Items = new[] { 19 } },
                new Goal { Text = "safe", Count = 1, Items = new[] { 22 } }
            }
        },
        // 11: the TV star
        new Definition
        {
            Shell = 8, Hall = 5, Side = 9, Middle = 4, Far = 6,
            Hazards = new[] { "4:MotionDetector" },
            WallColor = "#F2789F", FloorColor = "#8E3B63",
            Goals = new[] { new Goal { Text = "televisions", Count = 2, Items = new[] { 26, 27 } } }
        },
        // 12: the jeweller
        new Definition
        {
            Shell = 9, Hall = 7, Side = 8, Middle = 7, Far = 8, Corner = 5,
            Hazards = new[] { "7:SurveillanceCamera (1)", "7:SurveillanceCamera (2)" },
            WallColor = "#8C7AE6", FloorColor = "#46407F",
            Goals = new[]
            {
                new Goal { Text = "necklaces", Count = 4, Items = new[] { 20 }, Pocket = true },
                new Goal { Text = "cash register", Count = 1, Items = new[] { 14 } }
            }
        },
        // 13: the chef
        new Definition
        {
            Shell = 9, Hall = 8, Side = 9, Middle = 8, Far = 9, Corner = 5,
            Hazards = new[] { "9:SleepyMan", "9:AllSleepyManPathPoints" },
            WallColor = "#FFB347", FloorColor = "#A65E2E",
            Goals = new[]
            {
                new Goal { Text = "fridge", Count = 1, Items = new[] { 12 } },
                new Goal { Text = "coffee machine", Count = 1, Items = new[] { 2 } }
            }
        },
        // 14: the collector
        new Definition
        {
            Shell = 6, Hall = 5, Side = 4, Middle = 6, Far = 8,
            Hazards = new[] { "6:SurveillanceCamera", "5:MotionDetector (1)" },
            WallColor = "#6FCF7C", FloorColor = "#2F6B4F",
            Goals = new[]
            {
                new Goal { Text = "teapot", Count = 1, Items = new[] { 25 } },
                new Goal { Text = "lava lamp", Count = 1, Items = new[] { 18 } }
            }
        },
        // 15: Big Sal
        new Definition
        {
            Shell = 9, Hall = 8, Side = 9, Middle = 4, Far = 9, Corner = 7,
            Hazards = new[] { "9:SleepyMan", "9:AllSleepyManPathPoints", "4:MotionDetector", "7:SurveillanceCamera (2)" },
            WallColor = "#C0392B", FloorColor = "#4A2328",
            Goals = new[]
            {
                new Goal { Text = "safes", Count = 2, Items = new[] { 22 } },
                new Goal { Text = "Grandma painting", Count = 1, Items = new[] { 4 } }
            }
        }
    };

    public static int TotalLevels { get { return PrefabLevels + Extra.Length + buildings.Length; } }

    public static bool IsComposed(int levelIndex)
    {
        return levelIndex >= PrefabLevels && levelIndex <= LastRegularLevel;
    }

    public static bool IsBuilding(int levelIndex)
    {
        return levelIndex > LastRegularLevel;
    }

    public static string BuildingName(int levelIndex)
    {
        return buildings[levelIndex - LastRegularLevel - 1];
    }

    public static Definition Get(int levelIndex)
    {
        return Extra[levelIndex - PrefabLevels];
    }
}
