using System;
using UnityEngine;

/// <summary>
/// The places on the hideout's map. The main places open one after the other, once enough was
/// taken from the one before and its last job is done. The side jobs for Fingers come after
/// them in the list. Jobs are level indexes, starting at 0; see LevelCatalog.
/// </summary>
public static class LocationCatalog
{
    public class Location
    {
        public string Name;
        public string Blurb;
        /// <summary>In the order in which they are offered. The last one is the big one.</summary>
        public int[] Jobs;
        /// <summary>Money to take here before the last job, and with it the next place, comes up.</summary>
        public int Target;
        /// <summary>Place of the pin on the map, 0 to 1 from the bottom left. city_map.py draws the same spots.</summary>
        public Vector2 Pin;
        /// <summary>New clothes that turn up here, by icon name.</summary>
        public string[] Clothes = new string[0];
        /// <summary>For side jobs: the place that has to be finished first, and what Fingers does in return.</summary>
        public int After;
        public string Reward;

        public bool IsSideJob { get { return Reward != null; } }
    }

    public const int Maple = 0, Apartments = 1, Prison = 2, Market = 3, Downtown = 4, Bank = 5, Gangs = 6, Castle = 7;
    /// <summary>The places that make up the way to the castle; the side jobs follow.</summary>
    public const int MainPlaces = 8;

    public static readonly Location[] All =
    {
        new Location
        {
            Name = "Maple Street", Blurb = "Quiet houses, weak locks. A good place to learn.",
            Jobs = new[] { 0, 1, 2 }, Target = 500, Pin = new Vector2(0.13f, 0.22f),
            Clothes = new[] { "hat_chef", "shoes_kitchen_clogs", "face_curly_moustache", "pants_checked", "suit_chef" }
        },
        new Location
        {
            Name = "Birchwood Flats", Blurb = "Six floors, thin walls and a caretaker who never sleeps properly.",
            Jobs = new[] { 18, 3, 19, 4, 20 }, Target = 1200, Pin = new Vector2(0.37f, 0.19f),
            Clothes = new[] { "face_eyepatch", "hat_tricorn", "pants_breeches", "shoes_buckle", "suit_pirate_coat" }
        },
        new Location
        {
            Name = "Riverside Prison", Blurb = "Fingers Finnegan is in cell three. Get the key, then get Fingers out.",
            Jobs = new[] { LevelCatalog.Prison }, Target = 0, Pin = new Vector2(0.62f, 0.22f)
        },
        new Location
        {
            Name = "Market Street", Blurb = "Cheese, guitars and, at the end of the street, diamonds.",
            Jobs = new[] { 21, 5, 22, 12, 6, 23 }, Target = 2500, Pin = new Vector2(0.87f, 0.27f),
            Clothes = new[] { "face_hero_mask", "shoes_hero", "hat_hero_hair", "pants_hero", "suit_hero" }
        },
        new Location
        {
            Name = "Downtown", Blurb = "Tall offices full of people who are out for lunch.",
            Jobs = new[] { 24, 9, 25, 7, 10, 13, 26 }, Target = 4000, Pin = new Vector2(0.71f, 0.55f),
            Clothes = new[] { "shoes_moon_boots", "pants_space", "suit_space", "hat_space_helmet" }
        },
        new Location
        {
            Name = "First City Bank", Blurb = "Tellers in front, gold behind the big round door.",
            Jobs = new[] { LevelCatalog.Bank }, Target = 0, Pin = new Vector2(0.45f, 0.53f)
        },
        new Location
        {
            Name = "Gang Quarter", Blurb = "Three gangs work for Big Sal. Go through all of them to reach him.",
            Jobs = new[] { 27, 8, 28, 11, 14, 29 }, Target = 5000, Pin = new Vector2(0.18f, 0.56f)
        },
        new Location
        {
            Name = "Sal's Castle", Blurb = "Three floors, tired guards and Grandma on the wall.",
            Jobs = new[] { LevelCatalog.Castle }, Target = 0, Pin = new Vector2(0.15f, 0.86f),
            Clothes = new[] { "shoes_knight", "pants_knight", "hat_knight_helm", "suit_knight" }
        },
        new Location
        {
            Name = "Power Plant", Blurb = "Fingers cannot sleep in the dark. He wants a glowing rod for his night light.",
            Jobs = new[] { LevelCatalog.PowerPlant }, After = Market, Pin = new Vector2(0.90f, 0.76f),
            Reward = "Fingers fiddles with the fuses: cameras stay off for the first 20 seconds."
        },
        new Location
        {
            Name = "Dino Museum", Blurb = "Fingers says a dinosaur owes him money. Bring its head, so they can talk.",
            Jobs = new[] { LevelCatalog.Museum }, After = Downtown, Pin = new Vector2(0.65f, 0.85f),
            Reward = "Fingers teaches you the raptor walk: you make a lot less noise."
        },
        new Location
        {
            Name = "Police Station", Blurb = "His lucky hat has been evidence since 1987. Walk in and look innocent.",
            Jobs = new[] { LevelCatalog.PoliceStation }, After = Bank, Pin = new Vector2(0.40f, 0.85f),
            Reward = "With his lucky hat on, Fingers holds off the cops for 6 seconds more."
        }
    };

    public static int IndexOfJob(int job)
    {
        return Array.FindIndex(All, location => Array.IndexOf(location.Jobs, job) >= 0);
    }
}
