using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OnCopsTillArriveUI_Van : MonoBehaviour
{
    [SerializeField] private GameObject onCopsArriveUI;

    private void Awake()
    {
        GameManager.OnObjectiveAccomplishedEvent += EnableCopsUI;
        GameManager.OnTakeOffEvent += DisableCopsUI;
    }

    private void EnableCopsUI()
    {
        onCopsArriveUI.SetActive(true);
    }

    private void DisableCopsUI()
    {
        onCopsArriveUI.SetActive(false);
    }
}
