using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterProgressBar : MonoBehaviour
{
    [SerializeField] private Image[] allCircleImages;
    [SerializeField] private Image[] allDotsImages;
    [SerializeField] private Color progressColor;

    private void Start()
    {
        UpdateProgressBar(DataManager.Instance.RequestCharacterProgressBar(false));
    }

    public void UpdateProgressBar(int progressIndex)
    {
        foreach (Image img in allCircleImages)
            img.color = Color.white;

        foreach (Image img in allDotsImages)
            img.color = Color.white;

        for (int i = 0; i <= progressIndex - 1; ++i)
        {
            if (i > allCircleImages.Length - 1)
                continue;

            allCircleImages[i].color = progressColor;
        }

        for (int i = 0; i <= progressIndex - 2; ++i)
        {
            if (i > allDotsImages.Length - 1)
                continue;

            allDotsImages[i].color = progressColor;
        }
    }
}
