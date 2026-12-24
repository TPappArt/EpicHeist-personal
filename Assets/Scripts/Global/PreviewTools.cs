using UnityEngine;

/// <summary>
/// Help for trying out a level: add &calm=1 to a preview address, such as ?level=17&calm=1.
/// Guards and cameras then ignore the player, and the console shows where the
/// player is and how full the noise bar is.
/// </summary>
public class PreviewTools : MonoBehaviour
{
    private const float reportEvery = 0.25f;

    private float nextReport;

    public static bool IsCalm
    {
        get { return DataManager.Instance.IsPreview && Application.absoluteURL.Contains("calm=1"); }
    }

    private void Update()
    {
        if (Time.unscaledTime < nextReport)
            return;

        nextReport = Time.unscaledTime + reportEvery;
        Vector3 position = GameManager.Instance.PlayerScript.transform.position;
        Debug.Log("Player at " + position.x.ToString("0.00") + " " + position.y.ToString("0.00") + " " + position.z.ToString("0.00"));
        Debug.Log("Noise " + Mathf.RoundToInt(GameManager.Instance.NoiseLevel * 100f) + "%");
    }
}
