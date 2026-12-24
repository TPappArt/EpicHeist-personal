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
            // The first map had other places; what was taken from them says nothing about these.
            data.LocationTake = new int[LocationCatalog.All.Length];
        }

        Array.Resize(ref data.LocationTake, LocationCatalog.All.Length);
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

    /// <summary>A place is done when every one of its jobs is.</summary>
    public static bool IsDone(int location)
    {
        return LocationCatalog.All[location].Jobs.All(job => Data.JobWins[job] > 0);
    }

    /// <summary>
    /// Places open strictly one after the other. A save from when jobs could be skipped keeps
    /// the later places it was in, but only for doing the finished jobs again.
    /// </summary>
    public static bool IsOpen(int location)
    {
        return Wins(location) > 0 || IsReached(location);
    }

    private static bool IsReached(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];

        if (place.IsSideJob)
            return Crew.IsFree && IsReached(place.After) && IsDone(place.After);

        return Enumerable.Range(0, location).All(IsDone);
    }

    /// <summary>The first place on the way to this one that is not finished yet.</summary>
    public static int Before(int location)
    {
        LocationCatalog.Location place = LocationCatalog.All[location];
        int last = place.IsSideJob ? place.After : location - 1;

        for (int i = 0; i < last; ++i)
        {
            if (!IsDone(i))
                return i;
        }

        return last;
    }

    public static int Wins(int location)
    {
        return LocationCatalog.All[location].Jobs.Sum(job => Data.JobWins[job]);
    }

    public static int JobsDone(int location)
    {
        return LocationCatalog.All[location].Jobs.Count(job => Data.JobWins[job] > 0);
    }

    /// <summary>The first job that was not done yet. When there is none, the one done least often.</summary>
    public static int NextJob(int location)
    {
        int[] jobs = LocationCatalog.All[location].Jobs;

        if (!IsReached(location))
            jobs = jobs.Where(job => Data.JobWins[job] > 0).DefaultIfEmpty(jobs[0]).ToArray();

        return jobs.OrderBy(job => Data.JobWins[job]).First();
    }

    /// <summary>Can this job be picked? Every one that was done before can, and the next one in line.</summary>
    public static bool CanPick(int job)
    {
        int location = LocationCatalog.IndexOfJob(job);
        return Data.JobWins[job] > 0 || (IsReached(location) && NextJob(location) == job);
    }

    /// <summary>The first place on the way to the castle that is not done yet, or the castle.</summary>
    public static int Suggested()
    {
        for (int i = 0; i < LocationCatalog.MainPlaces; ++i)
        {
            if (!IsDone(i))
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
