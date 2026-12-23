using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartupSceneManager : MonoBehaviour
{
    private void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Let the browser drive the frame rate (requestAnimationFrame).
        Application.targetFrameRate = -1;
#else
        Application.targetFrameRate = 120;
#endif
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private IEnumerator Start()
    {
        // The comic comes first. Addresses for trying out a level go without it.
        if (!DataManager.Instance.IsPreview)
            yield return Comic.Play("intro");

        yield return null;
        LoadFirstScene();
    }

    private static void LoadFirstScene()
    {
        bool startsInLevel = DataManager.Instance.CurrentGlobalData.FirstTimePlayed == 0 || DataManager.Instance.IsPreview;

        if (startsInLevel && !DataManager.Instance.IsHideoutPreview)
        {
            SceneManager.LoadScene("GameScene");
        } 
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
