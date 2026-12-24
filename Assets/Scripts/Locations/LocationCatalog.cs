using System;
using UnityEngine;

/// <summary>
/// The places on the hideout's map, from your own street over the river and up to Sal's
/// castle. Each main place is a chapter of the story in StoryCatalog. The jobs come one after the
/// other, and a place opens when every job of the one before is done. The side jobs for
/// Fingers come after them in the list. Jobs are level indexes, starting at 0; see LevelCatalog.
/// </summary>
public static class LocationCatalog
{
    public class Location
    {
        public string Name;
        public string Blurb;
        /// <summary>In the order in which they are offered. The last one is the big one.</summary>
        public int[] Jobs;
        /// <summary>Place of the pin on the map, 0 to 1 from the bottom left. city_map.py draws the same spots.</summary>
        public Vector2 Pin;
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
            Name = "Maple Street", Blurb = "Your own street, across the river from the castle. Everybody here owes Sal money.",
            Jobs = new[] { 0, 1, 2 }, Pin = new Vector2(0.20f, 0.21f)
        },
        new Location
        {
            Name = "Birchwood Flats", Blurb = "Sal owns every flat. Somebody in here knows a way into his castle.",
            Jobs = new[] { 18, 3, 19, 4, 20 }, Pin = new Vector2(0.44f, 0.225f)
        },
        new Location
        {
            Name = "Riverside Prison", Blurb = "Fingers Finnegan built the locks of the castle. Get the key, then get Fingers out.",
            Jobs = new[] { LevelCatalog.Prison }, Pin = new Vector2(0.63f, 0.37f)
        },
        new Location
        {
            Name = "Market Street", Blurb = "Every shop pays Sal for protection. Take his shops away.",
            Jobs = new[] { 21, 22, 12, 6, 11, 23 }, Pin = new Vector2(0.87f, 0.19f)
        },
        new Location
        {
            Name = "Downtown", Blurb = "Sal's office side of the river. Find out what he is so afraid of.",
            Jobs = new[] { 24, 9, 25, 7, 10, 13, 26 }, Pin = new Vector2(0.70f, 0.62f)
        },
        new Location
        {
            Name = "First City Bank", Blurb = "Box 1974 is behind the big round door. That's where Sal keeps his secret.",
            Jobs = new[] { LevelCatalog.Bank }, Pin = new Vector2(0.43f, 0.56f)
        },
        new Location
        {
            Name = "Gang Quarter", Blurb = "Three gangs guard the road up to the castle. Go through all of them.",
            Jobs = new[] { 27, 8, 28, 5, 14, 29 }, Pin = new Vector2(0.13f, 0.52f)
        },
        new Location
        {
            Name = "Sal's Castle", Blurb = "Three floors, tired guards and Grandma on the wall.",
            Jobs = new[] { LevelCatalog.Castle }, Pin = new Vector2(0.47f, 0.87f)
        },
        new Location
        {
            Name = "Power Plant", Blurb = "Fingers cannot sleep in the dark. He wants a glowing rod for his night light.",
            Jobs = new[] { LevelCatalog.PowerPlant }, After = Market, Pin = new Vector2(0.875f, 0.455f),
            Reward = "Fingers fiddles with the fuses: cameras stay off for the first 20 seconds."
        },
        new Location
        {
            Name = "Dino Museum", Blurb = "Fingers says a dinosaur owes him money. Bring its head, so they can talk.",
            Jobs = new[] { LevelCatalog.Museum }, After = Downtown, Pin = new Vector2(0.87f, 0.80f),
            Reward = "Fingers teaches you the raptor walk: you make a lot less noise."
        },
        new Location
        {
            Name = "Police Station", Blurb = "His lucky hat has been evidence since 1987. Walk in and look innocent.",
            Jobs = new[] { LevelCatalog.PoliceStation }, After = Bank, Pin = new Vector2(0.16f, 0.79f),
            Reward = "With his lucky hat on, Fingers holds off the cops for 6 seconds more."
        }
    };

    /// <summary>
    /// How far along the road to the castle a job is: 0 for the first one, 1 for the last. A side
    /// job is as far as the first job of the place that comes after it.
    /// </summary>
    public static float ProgressOf(int job)
    {
        Location place = All[IndexOfJob(job)];
        int before = place.IsSideJob ? 0 : Array.IndexOf(place.Jobs, job), all = 0;

        for (int i = 0; i < All.Length; ++i)
        {
            if (All[i].IsSideJob)
                continue;

            all += All[i].Jobs.Length;

            if (place.IsSideJob ? i <= place.After : i < IndexOfJob(job))
                before += All[i].Jobs.Length;
        }

        return before / (all - 1f);
    }

    public static int IndexOfJob(int job)
    {
        return Array.FindIndex(All, location => Array.IndexOf(location.Jobs, job) >= 0);
    }
}
