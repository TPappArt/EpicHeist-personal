using System;
using System.Linq;

/// <summary>Which places are open, how much was taken from each, and which job is next.</summary>
public static class LocationProgress
{
    private static DataManager.GlobalData Data { get { return DataManager.Instance.CurrentGlobalData; } }

    /// <summary>The place opened by the last job, for the hideout to announce. -1 when there is none.</summary>
    public static int JustOpened = -1;

    /// <summary>Makes room in the save, and turns progress from before the map into finished places.</summary>
    public static void Prepare(DataManager.GlobalData data)
    {
        Array.Resize(ref data.JobWins, LevelCatalog.TotalLevels);
        Array.Resize(ref data.LocationTake, LocationCatalog.All.Length);

        if (data.HasLocations == 1)
            return;

        data.HasLocations = 1;

        for (int job = 0; job < data.LevelIndex && job <= LevelCatalog.LastRegularLevel; ++job)
            data.JobWins[job] = 1;

        for (int i = 0; i < LocationCatalog.All.Length; ++i)
        {
            if (LocationCatalog.All[i].Jobs.All(job => data.JobWins[job] > 0))
                data.LocationTake[i] = LocationCatalog.All[i].Target;
        }
    }

    public static bool IsDone(int location)
    {
        return Wins(location) > 0 && Data.LocationTake[location] >= LocationCatalog.All[location].Target;
    }

    public static bool IsOpen(int location)
    {
        return location == 0 || IsDone(location - 1) || Wins(location) > 0;
    }

    public static int Wins(int location)
    {
        return LocationCatalog.All[location].Jobs.Sum(job => Data.JobWins[job]);
    }

    /// <summary>The job done least often, so a place is played through before anything repeats.</summary>
    public static int NextJob(int location)
    {
        return LocationCatalog.All[location].Jobs.OrderBy(job => Data.JobWins[job]).First();
    }

    /// <summary>The furthest place that is open and not done yet, or the last one.</summary>
    public static int Suggested()
    {
        for (int i = 0; i < LocationCatalog.All.Length; ++i)
        {
            if (IsOpen(i) && !IsDone(i))
                return i;
        }

        return LocationCatalog.All.Length - 1;
    }

    /// <summary>Call after a won job, with everything it brought in.</summary>
    public static void AddTake(int job, int money)
    {
        int location = LocationCatalog.IndexOfJob(job);
        bool nextWasOpen = location == LocationCatalog.All.Length - 1 || IsOpen(location + 1);

        Data.LocationTake[location] += Math.Max(0, money);

        if (!nextWasOpen && IsOpen(location + 1))
            JustOpened = location + 1;
    }
}
