using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance;

    [SerializeField] private bool startupLoader = default;
    [SerializeField] private GameObject sceneLoaderCanvas = default;
    [SerializeField] private TextMeshProUGUI loadingPercentageText = default;
    [SerializeField] private DOTweenAnimation screenFadeOutAnim = default;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        if(!startupLoader)
            DontDestroyOnLoad(gameObject);
    }

    public void LoadSceneUnsync(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsynchronously(sceneName));
    }

    public void ReloadScene()
    {
        StartCoroutine(LoadSceneAsynchronously(SceneManager.GetActiveScene().name));
    }

    IEnumerator LoadSceneAsynchronously(string sceneName)
    {
        sceneLoaderCanvas.SetActive(true);
        loadingPercentageText.text = "0%";

        yield return new WaitForSecondsRealtime(3f);
        Time.timeScale = 1f;

        AsyncOperation sceneOperation = SceneManager.LoadSceneAsync(sceneName);

        while (!sceneOperation.isDone)
        {
            float progress = Mathf.Clamp01(sceneOperation.progress / 0.9f);
            loadingPercentageText.text = (progress * 100f).ToString("F0") + "%";

            yield return null;
        }

        if (startupLoader)
            Destroy(gameObject);

        yield return new WaitForSeconds(0.5f);

        screenFadeOutAnim.DOPlay();

        yield return null;
    }
}
