using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Which places are open, how much was taken from each, and which job is next.</summary>
public static class LocationProgress
{
    // Version of the list of places a save was made with.
    private const int currentMap = 2;

    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    /// <summary>The place opened by the last job, for the hideout to announce. -1 when there is none.</summary>
    public static int JustOpened = -1;

    /// <summary>Makes room in the save, and brings progress from older versions of the map along.</summary>
    public static void Prepare(DataManager.GlobalData data)
    {
        Array.Resize(ref data.JobWins, LevelCatalog.TotalLevels);

        if (data.HasLocations == 0)
        {
            for (int job = 0; job < data.LevelIndex && job <= LevelCatalog.LastRegularLevel; ++job)
                data.JobWins[job] = 1;
        }
        else if (data.HasLocations == 1)
        {
            MoveFromFirstMap(data);
        }

        Array.Resize(ref data.LocationTake, LocationCatalog.All.Length);
        Array.Resize(ref data.OpenPlaces, LocationCatalog.All.Length);
        Array.Resize(ref data.JobStars, LevelCatalog.TotalLevels);
        Array.Resize(ref data.Gear, Gear.All.Length);

        // Saves from before the stars have earned the first one of every job they did.
        for (int job = 0; job < data.JobStars.Length; ++job)
        {
            if (data.JobWins[job] > 0)
                data.JobStars[job] |= Stars.Done;
        }

        data.HasLocations = currentMap;
    }

    // The first map had seven places. Whatever could be visited there stays open.
    private static void MoveFromFirstMap(DataManager.GlobalData data)
    {
        int[] places = { LocationCatalog.Maple, LocationCatalog.Apartments, LocationCatalog.Bank, LocationCatalog.Market,
            LocationCatalog.Prison, LocationCatalog.Downtown, LocationCatalog.Castle };
        int[] targets = { 900, 900, 600, 1000, 0, 2000, 0 };
        int[][] jobs = { new[] { 0, 1, 2 }, new[] { 3, 4, 5 }, new[] { 15 }, new[] { 6, 7, 8 }, new[] { 16 }, new[] { 9, 10, 11, 12, 13, 14 }, new[] { 17 } };

        int[] oldTake = data.LocationTake;
        data.LocationTake = new int[LocationCatalog.All.Length];
        data.OpenPlaces = new int[LocationCatalog.All.Length];

        for (int i = 0; i < places.Length && i < oldTake.Length; ++i)
        {
            data.LocationTake[places[i]] = oldTake[i];
            bool isDone = jobs[i].Any(job => data.JobWins[job] > 0) && oldTake[i] >= targets[i];

            if (isDone && i + 1 < places.Length)
                data.OpenPlaces[places[i + 1]] = 1;
        }
    }

    public static bool IsDone(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        return Data.JobWins[place.Jobs.Last()] > 0 && Data.LocationTake[location] >= place.Target;
    }

    public static bool IsOpen(int location)
    {
        if (location == 0 || Data.OpenPlaces[location] == 1 || Wins(location) > 0)
            return true;

        if (LocationCatalog.All[location].IsSideJob && !Crew.IsFree)
            return false;

        if (LocationCatalog.All[location].IsSideJob)
            return IsDone(Before(location));

        // Saves from the first map can have a later place done already, which skips nothing.
        return Enumerable.Range(0, location).All(IsDone);
    }

    /// <summary>The place that has to be finished to open this one.</summary>
    public static int Before(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        return place.IsSideJob ? place.After : location - 1;
    }

    public static int Wins(int location)
    {
        return LocationCatalog.All[location].Jobs.Sum(job => Data.JobWins[job]);
    }

    /// <summary>
    /// The job done least often, so a place is played through before anything repeats. The
    /// last job of a place waits until the rest brought in enough.
    /// </summary>
    public static int NextJob(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        int last = place.Jobs.Last();
        IEnumerable<int> jobs = place.Jobs;

        if (Data.JobWins[last] == 0 && place.Jobs.Length > 1)
        {
            if (Data.LocationTake[location] >= place.Target)
                return last;

            jobs = place.Jobs.Where(job => job != last);
        }

        return jobs.OrderBy(job => Data.JobWins[job]).First();
    }

    /// <summary>Can this job be picked? The next one can, and every one that was done before.</summary>
    public static bool CanPick(int job)
    {
        int location = LocationCatalog.IndexOfJob(job);
        return IsOpen(location) && (Data.JobWins[job] > 0 || NextJob(location) == job);
    }

    /// <summary>The furthest place on the way to the castle that is open and not done yet, or the castle.</summary>
    public static int Suggested()
    {
        for (int i = 0; i < LocationCatalog.MainPlaces; ++i)
        {
            if (IsOpen(i) && !IsDone(i))
                return i;
        }

        return LocationCatalog.Castle;
    }

    /// <summary>Call after a won job, with everything it brought in.</summary>
    public static void AddTake(int job, int money)
    {
        int location = LocationCatalog.IndexOfJob(job);

        // The win itself was already counted; look at the map without it first.
        int wins = Data.JobWins[job];
        Data.JobWins[job] = Math.Max(0, wins - 1);
        bool[] wasOpen = LocationCatalog.All.Select((place, i) => IsOpen(i)).ToArray();
        Data.JobWins[job] = wins;

        Data.LocationTake[location] += Math.Max(0, money);

        // The main places come first in the list and are the ones to announce.
        JustOpened = Array.FindIndex(wasOpen, open => !open);

        while (JustOpened >= 0 && !IsOpen(JustOpened))
            JustOpened = Array.FindIndex(wasOpen, JustOpened + 1, open => !open);
    }
}
