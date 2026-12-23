using UnityEngine;

/// <summary>
/// Things for the hideout that can be bought in the shop. The models come from Tools/Models.
/// Positions are as in Resources/Buildings/Hideout: x goes to the left and z comes closer.
/// </summary>
public static class Decor
{
    public class Item
    {
        public string Name;
        public string Text;
        public string Model;
        public int Price;
        public Vector3 Position;
        public float Heading;
        public float Size = 1f;
    }

    // The numbers are stored in saves: add new ones at the end, at most 31.
    public static readonly Item[] All =
    {
        new Item { Name = "Plant", Text = "It is plastic. It is thriving.", Model = "plant", Price = 120,
            Position = new Vector3(2.6f, 0f, -8.7f), Heading = 0f, Size = 1.25f },
        new Item { Name = "Garden Gnome", Text = "He watches the door. And you.", Model = "gnome", Price = 180,
            Position = new Vector3(1.95f, 0f, -7.9f), Heading = -10f, Size = 1f },
        new Item { Name = "Card Trophy", Text = "Best Loser, 2nd place. It's Vinnie's.", Model = "trophy", Price = 260,
            Position = new Vector3(-2.58f, 0.52f, -8.25f), Heading = -10f, Size = 1f },
        new Item { Name = "Guitar", Text = "Nobody here can play. That stops nobody.", Model = "guitar", Price = 320,
            Position = new Vector3(-2.3f, 0f, -10f), Heading = 10f, Size = 1.05f },
        new Item { Name = "Neon Star", Text = "Because we are one.", Model = "neon_star", Price = 450,
            Position = new Vector3(3.35f, 4.35f, -14.3f), Heading = 0f, Size = 1f },
        new Item { Name = "Neon Note", Text = "It hums a little. In B flat.", Model = "neon_note", Price = 600,
            Position = new Vector3(0.35f, 4.75f, -14.3f), Heading = 0f, Size = 0.8f },
        new Item { Name = "Rubber Shark", Text = "From the harbour. Still a bit wet.", Model = "shark", Price = 850,
            Position = new Vector3(1.9f, 4.45f, -14.2f), Heading = 0f, Size = 0.8f },
        new Item { Name = "Arcade Machine", Text = "Fingers holds the high score. All of them.", Model = "arcade", Price = 1200,
            Position = new Vector3(-1.75f, 0f, -11.4f), Heading = 8f, Size = 1f },
        new Item { Name = "Dance Floor", Text = "For very quiet dancing.", Model = "dance_floor", Price = 1700,
            Position = new Vector3(-0.56f, 0.002f, -4.8f), Heading = 0f, Size = 0.62f },
        new Item { Name = "Treasure Chest", Text = "Empty. For now.", Model = "chest", Price = 2200,
            Position = new Vector3(1.05f, 0f, -5.4f), Heading = 20f, Size = 0.8f },
        new Item { Name = "Dinosaur Skull", Text = "A copy. Gerald said yes.", Model = "dino_skull", Price = 2800,
            Position = new Vector3(-3.55f, 4.3f, -14.1f), Heading = 8f, Size = 1.1f },
        new Item { Name = "Knight's Armour", Text = "There is nobody inside. We checked twice.", Model = "armour", Price = 3600,
            Position = new Vector3(2.75f, 0f, -10.2f), Heading = 15f, Size = 1f },
        new Item { Name = "Golden Sal", Text = "He holds the towels.", Model = "gold_statue", Price = 4800,
            Position = new Vector3(1.45f, 0f, -6.9f), Heading = 15f, Size = 0.85f },
        new Item { Name = "Sal's Old Throne", Text = "Grandma wants it back on Sundays.", Model = "throne", Price = 6500,
            Position = new Vector3(3.05f, 0f, -11.9f), Heading = 12f, Size = 1f }
    };

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    public static bool Has(int item)
    {
        return (Data.Decor & (1 << item)) != 0;
    }

    public static void Add(int item)
    {
        Data.Decor |= 1 << item;
    }

    public static void Place(int item, Transform hideout)
    {
        GameObject prop = ModelLibrary.Prop(All[item].Model, hideout);
        prop.transform.localPosition = All[item].Position;
        prop.transform.localRotation = Quaternion.Euler(0f, All[item].Heading, 0f);
        prop.transform.localScale = Vector3.one * All[item].Size;
    }
}
