using System.Collections;
using UnityEngine;

/// <summary>The lookout's skill: a dotted line on the floor where guards and sleepwalkers walk.</summary>
public class GuardRoutes : MonoBehaviour
{
    private const float dotSpacing = 0.45f;
    private static readonly Color32 dotColor = new Color32(255, 210, 31, 255);

    public static void Create()
    {
        new GameObject("GuardRoutes").AddComponent<GuardRoutes>();
    }

    private IEnumerator Start()
    {
        // Guards ask for their path a moment after the level starts.
        yield return new WaitForSecondsRealtime(0.5f);

        foreach (SleepyManScript guard in FindObjectsOfType<SleepyManScript>())
        {
            if (guard.Path == null)
                continue;

            for (int i = 0; i < guard.Path.Length - 1; ++i)
                Mark(guard.Path[i], guard.Path[i + 1]);
        }
    }

    private void Mark(Vector3 from, Vector3 to)
    {
        int dots = Mathf.CeilToInt(Vector3.Distance(from, to) / dotSpacing);

        for (int i = 0; i <= dots; ++i)
        {
            Vector3 position = Vector3.Lerp(from, to, (float)i / dots) + Vector3.up * 0.02f;
            GameObject dot = ModelLibrary.Box(transform, position, new Vector3(0.12f, 0.015f, 0.12f), dotColor, false);

            if (Building.Current != null)
                Building.Current.AddToFloor(Building.StoreyAt(from.y), dot.GetComponent<Renderer>());
        }
    }
}
