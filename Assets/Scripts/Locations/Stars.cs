using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The three stars of every job: it is done, there was something extra in the van, and nobody
/// called the cops. A star that was earned once stays.
/// </summary>
public static class Stars
{
    public const int Done = 1, Extra = 2, Quiet = 4;
    public const int PerJob = 3;

    public static readonly int[] Order = { Done, Extra, Quiet };

    /// <summary>What a job brought in, for the hideout to show.</summary>
    public class Result
    {
        public int Job;
        public int Stars;
        public int NewStars;
        public int Money;
    }

    /// <summary>The job that was just done, or null.</summary>
    public static Result Last;

    private static int[] Earned { get { return DataManager.Instance.CurrentGlobalData.JobStars; } }

    public static int Of(int job)
    {
        return Earned[job];
    }

    public static int Count(int stars)
    {
        return Order.Count(star => (stars & star) != 0);
    }

    public static void Add(int job, int stars, int money)
    {
        Last = new Result { Job = job, Stars = stars, NewStars = stars & ~Earned[job], Money = money };
        Earned[job] |= stars;
    }

    public static int OfPlace(int location)
    {
        return LocationCatalog.All[location].Jobs.Sum(job => Count(Earned[job]));
    }

    public static int MostOfPlace(int location)
    {
        return LocationCatalog.All[location].Jobs.Length * PerJob;
    }

    /// <summary>0 to 3 stars for a whole place. The third one takes every star of every job.</summary>
    public static int RatingOfPlace(int location)
    {
        return 3 * OfPlace(location) / MostOfPlace(location);
    }

    public static int Total { get { return Earned.Sum(stars => Count(stars)); } }
    public static int Most { get { return LocationCatalog.All.Length > 0 ? LevelCatalog.TotalLevels * PerJob : 0; } }

    public static Sprite Picture(bool earned)
    {
        return Resources.Load<Sprite>(earned ? "Hideout/star" : "Hideout/star_empty");
    }

    /// <summary>Three stars in a row, for menus and for the top of the screen.</summary>
    public static Image[] Row(Transform parent, Vector2 anchor, Vector2 position, float size, float gap)
    {
        Image[] row = new Image[PerJob];

        for (int i = 0; i < row.Length; ++i)
        {
            row[i] = new GameObject("Star" + i, typeof(RectTransform)).AddComponent<Image>();
            row[i].raycastTarget = false;

            RectTransform rect = row[i].rectTransform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = Vector2.one * size;
            rect.anchoredPosition = position + new Vector2((i - 1) * (size + gap), 0f);
            row[i].sprite = Picture(false);
        }

        return row;
    }

    /// <summary>Fills the stars of a job, each at its own place in the row.</summary>
    public static void Show(Image[] row, int stars)
    {
        for (int i = 0; i < row.Length; ++i)
            row[i].sprite = Picture((stars & Order[i]) != 0);
    }
}
