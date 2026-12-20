using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsLootedPopupScript : MonoBehaviour
{
    private CanvasGroup windowCanvasGroup;

    private void Awake()
    {
        windowCanvasGroup = GetComponent<CanvasGroup>();
    }

    public void ToggleWindow(bool toggle)
    {
        if (toggle)
            windowCanvasGroup.alpha = 1f;
        else
            windowCanvasGroup.alpha = 0f;

        windowCanvasGroup.blocksRaycasts = toggle;
        windowCanvasGroup.interactable = toggle;
    }
}
