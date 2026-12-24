using System.Collections.Generic;
using UnityEngine;

/// <summary>What the lookout reports about a job before it starts.</summary>
public static class JobDangers
{
    public static string Describe(int job)
    {
        int guards, cameras, sensors;
        Count(job, out guards, out cameras, out sensors);

        List<string> found = new List<string>();
        Add(found, guards, "guard");
        Add(found, cameras, "camera");
        Add(found, sensors, "motion sensor");

        return "Lookout: " + (found.Count > 0 ? string.Join(", ", found.ToArray()) : "all clear");
    }

    private static void Add(List<string> found, int count, string name)
    {
        if (count > 0)
            found.Add(count + " " + name + (count > 1 ? "s" : ""));
    }

    public static void Count(int job, out int guards, out int cameras, out int sensors)
    {
        guards = cameras = sensors = 0;

        if (LevelCatalog.IsBuilding(job))
        {
            foreach (BuildingFile.Line line in BuildingFile.Read(LevelCatalog.BuildingName(job)))
            {
                guards += line.Kind == "guard" ? 1 : 0;
                cameras += line.Kind == "camera" ? 1 : 0;
                sensors += line.Kind == "sensor" ? 1 : 0;
            }
        }
        else if (LevelCatalog.IsComposed(job))
        {
            foreach (string hazard in LevelCatalog.Get(job).Hazards)
            {
                guards += hazard.Contains(":SleepyMan") ? 1 : 0;
                cameras += hazard.Contains(":SurveillanceCamera") ? 1 : 0;
                sensors += hazard.Contains(":MotionDetector") ? 1 : 0;
            }
        }
        else
        {
            GameObject level = Resources.Load<GameObject>(ConstantStrings.LevelPathString + (job + 1));
            guards = level.GetComponentsInChildren<SleepyManScript>().Length;
            cameras = level.GetComponentsInChildren<SurveillanceFollower>().Length;
            sensors = level.GetComponentsInChildren<MotionDetectorTrigger>().Length;
        }
    }
}
