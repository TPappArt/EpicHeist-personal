using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

public class StartupSceneManager : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")] private static extern void ComicPlay();
    [DllImport("__Internal")] private static extern int ComicIsDone();
#endif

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
#if UNITY_WEBGL && !UNITY_EDITOR
        // The comic of the web page comes first. Addresses for trying out a level go without it.
        if (!DataManager.Instance.IsPreview)
        {
            ComicPlay();

            while (ComicIsDone() == 0)
                yield return null;
        }
#endif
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
