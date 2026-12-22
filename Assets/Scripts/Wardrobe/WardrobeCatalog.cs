using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Clothes that are found in levels instead of being unlocked with the character bar.
/// A piece is either one of the original meshes in new colours, or a model of its own
/// from Tools/Models/clothes.py. Both need an icon in Resources/WardrobeIcons.
/// Always add new pieces to the END of their category: saves store the index.
/// </summary>
public static class WardrobeCatalog
{
    public const int Hats = 0;
    public const int Face = 1;
    public const int Suits = 2;
    public const int Pants = 3;
    public const int Shoes = 4;

    /// <summary>Slots per category in the save file.</summary>
    public const int MaxPerCategory = 24;

    /// <summary>How many pieces of each category are part of the original game.</summary>
    private static readonly int[] originalCount = { 5, 4, 5, 5, 5 };

    public class Piece
    {
        public string Name;
        public string Icon;
        public int Category;
        /// <summary>Which original piece of the category supplies the mesh.</summary>
        public int BaseIndex;
        /// <summary>True when the piece has a model with the same name as its icon.</summary>
        public bool HasOwnModel;
        /// <summary>Position of this piece in its wardrobe category.</summary>
        public int Index;
        /// <summary>Material name on the original mesh, and its new colour.</summary>
        public Dictionary<string, Color> Colors = new Dictionary<string, Color>();
    }

    public static readonly List<Piece> All = new List<Piece>();

    private static readonly Color red = new Color(0.72f, 0.06f, 0.08f);
    private static readonly Color pink = new Color(0.84f, 0.20f, 0.50f);
    private static readonly Color gold = new Color(0.92f, 0.60f, 0.08f);
    private static readonly Color cream = new Color(0.86f, 0.84f, 0.78f);
    private static readonly Color night = new Color(0.09f, 0.07f, 0.17f);
    private static readonly Color ginger = new Color(0.72f, 0.27f, 0.05f);
    private static readonly Color purple = new Color(0.36f, 0.14f, 0.62f);
    private static readonly Color emerald = new Color(0.03f, 0.42f, 0.25f);
    private static readonly Color blue = new Color(0.08f, 0.24f, 0.72f);
    private static readonly Color green = new Color(0.10f, 0.48f, 0.18f);
    private static readonly Color ink = new Color(0.09f, 0.09f, 0.11f);

    static WardrobeCatalog()
    {
        Add(Hats, 0, "Red Beanie", "hat_red_beanie", "BlackCloth", red);
        Add(Hats, 1, "Pink Fedora", "hat_pink_fedora", "BlackCloth", pink);
        Add(Hats, 2, "Midnight Cowboy", "hat_midnight_cowboy", "BrownCloth", night, "BlackCloth", gold);
        Add(Hats, 3, "Captain Cap", "hat_captain", "BlueCloth", cream, "WhiteCloth", gold);
        Add(Hats, 4, "Golden Balaclava", "hat_gold_balaclava", "BlackCloth", gold);

        Add(Face, 1, "Ruby Shades", "face_ruby_shades", "Black", red);
        Add(Face, 2, "Wise Old Beard", "face_white_beard", "Black", cream);
        Add(Face, 3, "Ginger Moustache", "face_ginger_moustache", "BlackCloth", ginger);

        Add(Suits, 0, "Pirate Stripes", "suit_pirate_stripes", "BlackCloth", red);
        Add(Suits, 1, "White Tuxedo", "suit_white_tux", "BlackCloth", cream, "WhiteCloth", ink);
        Add(Suits, 2, "Purple Vest", "suit_purple_vest", "DarkGreenCloth", purple);
        Add(Suits, 3, "Emerald Coat", "suit_emerald_coat", "DarkBlueCloth", emerald);

        Add(Pants, 0, "Red Shorts", "pants_red_shorts", "BlackCloth", red);
        Add(Pants, 1, "White Tuxedo Pants", "pants_white_tux", "BlackCloth", cream);
        Add(Pants, 3, "Blue Track Pants", "pants_blue_track", "BlackCloth", blue);

        Add(Shoes, 1, "Red Sneakers", "shoes_red_sneakers", "Black", red);
        Add(Shoes, 0, "Golden Shoes", "shoes_gold", "BlackCloth", gold);
        Add(Shoes, 3, "Green Boots", "shoes_green_boots", "BrownCloth", green);

        AddModel(Hats, "Chef Hat", "hat_chef");
        AddModel(Hats, "Pirate Hat", "hat_tricorn");
        AddModel(Hats, "Hero Hair", "hat_hero_hair");
        AddModel(Hats, "Space Helmet", "hat_space_helmet");
        AddModel(Hats, "Knight Helmet", "hat_knight_helm");

        AddModel(Face, "Curly Moustache", "face_curly_moustache");
        AddModel(Face, "Eye Patch", "face_eyepatch");
        AddModel(Face, "Hero Mask", "face_hero_mask");

        AddModel(Suits, "Chef Jacket", "suit_chef");
        AddModel(Suits, "Pirate Coat", "suit_pirate_coat");
        AddModel(Suits, "Hero Cape", "suit_hero");
        AddModel(Suits, "Space Suit", "suit_space");
        AddModel(Suits, "Knight Armour", "suit_knight");

        AddModel(Pants, "Checked Trousers", "pants_checked");
        AddModel(Pants, "Pirate Breeches", "pants_breeches");
        AddModel(Pants, "Hero Tights", "pants_hero");
        AddModel(Pants, "Space Trousers", "pants_space");
        AddModel(Pants, "Knight Greaves", "pants_knight");

        AddModel(Shoes, "Kitchen Clogs", "shoes_kitchen_clogs");
        AddModel(Shoes, "Buckle Shoes", "shoes_buckle");
        AddModel(Shoes, "Hero Boots", "shoes_hero");
        AddModel(Shoes, "Moon Boots", "shoes_moon_boots");
        AddModel(Shoes, "Knight Boots", "shoes_knight");
    }

    private static void AddModel(int category, string name, string icon)
    {
        All.Add(new Piece
        {
            Name = name,
            Icon = icon,
            Category = category,
            HasOwnModel = true,
            Index = originalCount[category] + InCategory(category).Count
        });
    }

    private static void Add(int category, int baseIndex, string name, string icon, string material, Color color,
        string secondMaterial = null, Color secondColor = default(Color))
    {
        Piece piece = new Piece
        {
            Name = name,
            Icon = icon,
            Category = category,
            BaseIndex = baseIndex,
            Index = originalCount[category] + InCategory(category).Count
        };

        piece.Colors[material] = color;

        if (secondMaterial != null)
            piece.Colors[secondMaterial] = secondColor;

        All.Add(piece);
    }

    public static List<Piece> InCategory(int category)
    {
        return All.FindAll(piece => piece.Category == category);
    }

    public static Sprite LoadIcon(Piece piece)
    {
        Sprite icon = Resources.Load<Sprite>("WardrobeIcons/" + piece.Icon);

        if (icon == null)
            Debug.LogWarning("Missing wardrobe icon: " + piece.Icon);

        return icon;
    }

    public static bool IsFound(Piece piece)
    {
        return DataManager.Instance.ReturnCharacterLockedStateClothes(piece.Category, piece.Index) == 1;
    }

    /// <summary>
    /// The pieces hidden in a level: its own one, or one that was missed earlier, and the
    /// next piece of the outfit that belongs to the place. Empty when all were found.
    /// </summary>
    public static List<Piece> PiecesForLevel(int levelIndex)
    {
        List<Piece> pieces = new List<Piece>();
        int own = OwnPiece(levelIndex);

        if (own >= 0 && !IsFound(All[own]))
            pieces.Add(All[own]);
        else
            AddFirst(pieces, All.FindAll(piece => !piece.HasOwnModel && !BelongsToLevelAhead(piece)));

        int place = LocationCatalog.IndexOfJob(levelIndex);
        int before = pieces.Count;
        AddFirst(pieces, OutfitOf(place));

        // Outfits from other open places turn up once the outfit of this one is complete.
        for (int i = 0; i < LocationCatalog.All.Length && pieces.Count == before; ++i)
        {
            if (LocationProgress.IsOpen(i))
                AddFirst(pieces, OutfitOf(i));
        }

        return pieces;
    }

    private static void AddFirst(List<Piece> pieces, List<Piece> candidates)
    {
        Piece piece = candidates.Find(candidate => !IsFound(candidate));

        if (piece != null)
            pieces.Add(piece);
    }

    /// <summary>The outfit of a place, in the order in which its pieces turn up.</summary>
    public static List<Piece> OutfitOf(int location)
    {
        List<Piece> outfit = new List<Piece>();

        foreach (string icon in LocationCatalog.All[location].Clothes)
            outfit.Add(All.Find(piece => piece.Icon == icon));

        return outfit;
    }

    // One piece per level, mixing the categories so finds feel different from each other.
    private static readonly string[] levelIcons =
    {
        null, "hat_red_beanie", "shoes_red_sneakers", "face_ruby_shades", "suit_pirate_stripes",
        "pants_red_shorts", "hat_pink_fedora", "face_ginger_moustache", "suit_purple_vest",
        "shoes_green_boots", "hat_captain", "pants_white_tux", "suit_white_tux",
        "hat_midnight_cowboy", "suit_emerald_coat"
    };

    private static int OwnPiece(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levelIcons.Length || levelIcons[levelIndex] == null)
            return -1;

        return All.FindIndex(piece => piece.Icon == levelIcons[levelIndex]);
    }

    private static bool BelongsToLevelAhead(Piece piece)
    {
        int level = System.Array.IndexOf(levelIcons, piece.Icon);
        return level >= 0 && DataManager.Instance.CurrentGlobalData.JobWins[level] == 0;
    }
}
