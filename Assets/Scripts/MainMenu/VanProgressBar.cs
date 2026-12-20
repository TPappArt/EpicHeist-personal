using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VanProgressBar : MonoBehaviour
{
    [SerializeField] private Image fillBarImage;

    private void Start()
    {
        UpdateProgressBar(false);
    }

    public void UpdateProgressBar(bool updateProgress)
    {
        fillBarImage.fillAmount = DataManager.Instance.RequestVanProgressBar(updateProgress);
    }
}
