using System;
using UnityEngine;

/// <summary>
/// The places on the hideout's map. A place opens once enough has been taken from the one
/// before it. Jobs are level indexes, starting at 0; see LevelCatalog.
/// </summary>
public static class LocationCatalog
{
    public class Location
    {
        public string Name;
        public string Blurb;
        public int[] Jobs;
        /// <summary>Money to take here before the next place opens.</summary>
        public int Target;
        /// <summary>Place of the pin on the map, 0 to 1 from the bottom left. city_map.py draws the same spots.</summary>
        public Vector2 Pin;
        /// <summary>New clothes that turn up here, by icon name.</summary>
        public string[] Clothes = new string[0];
    }

    public static readonly Location[] All =
    {
        new Location
        {
            Name = "Maple Street", Blurb = "Quiet houses, weak locks. A good place to learn.",
            Jobs = new[] { 0, 1, 2 }, Target = 900, Pin = new Vector2(0.14f, 0.24f),
            Clothes = new[] { "hat_chef", "shoes_kitchen_clogs", "face_curly_moustache", "pants_checked", "suit_chef" }
        },
        new Location
        {
            Name = "Old Town", Blurb = "Offices and odd neighbours. Somebody here owns a safe.",
            Jobs = new[] { 3, 4, 5 }, Target = 900, Pin = new Vector2(0.33f, 0.52f),
            Clothes = new[] { "face_eyepatch", "hat_tricorn", "pants_breeches", "shoes_buckle", "suit_pirate_coat" }
        },
        new Location
        {
            Name = "First City Bank", Blurb = "Tellers in front, gold behind the big round door.",
            Jobs = new[] { LevelCatalog.Bank }, Target = 600, Pin = new Vector2(0.17f, 0.80f)
        },
        new Location
        {
            Name = "Market Street", Blurb = "Jewels, loudspeakers and one man who walks in his sleep.",
            Jobs = new[] { 6, 7, 8 }, Target = 1000, Pin = new Vector2(0.50f, 0.20f),
            Clothes = new[] { "face_hero_mask", "shoes_hero", "hat_hero_hair", "pants_hero", "suit_hero" }
        },
        new Location
        {
            Name = "Riverside Prison", Blurb = "Fingers Finnegan is in cell three. Get the key, then get Fingers out.",
            Jobs = new[] { LevelCatalog.Prison }, Target = 0, Pin = new Vector2(0.52f, 0.84f)
        },
        new Location
        {
            Name = "Uptown", Blurb = "Everybody here works for Big Sal, and it pays well.",
            Jobs = new[] { 9, 10, 11, 12, 13, 14 }, Target = 2000, Pin = new Vector2(0.75f, 0.42f),
            Clothes = new[] { "shoes_moon_boots", "pants_space", "suit_space", "hat_space_helmet" }
        },
        new Location
        {
            Name = "Sal's Castle", Blurb = "Three floors, tired guards and Grandma on the wall.",
            Jobs = new[] { LevelCatalog.Castle }, Target = 0, Pin = new Vector2(0.86f, 0.80f),
            Clothes = new[] { "shoes_knight", "pants_knight", "hat_knight_helm", "suit_knight" }
        }
    };

    public static int IndexOfJob(int job)
    {
        return Array.FindIndex(All, location => Array.IndexOf(location.Jobs, job) >= 0);
    }
}
