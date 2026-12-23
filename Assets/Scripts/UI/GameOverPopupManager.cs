using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPopupManager : MonoBehaviour
{
    [System.Serializable]
    public class RecenterItemClass
    {
        public RectTransform RectTrans;
        public Vector3 InitialPos;
        public Vector3 NewPos;
    }

    [SerializeField] private Button loseProgressButton;
    [SerializeField] private Button reviveWithAdButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private GameObject notEnoughSpaceUI;
    [SerializeField] private RecenterItemClass[] allRecenterItems;

    private CanvasGroup windowCanvasGroup;
    // One second chance per job. Fingers can add one of his own, see GameManager.
    private bool reviveUsed;

    private void Awake()
    {
        windowCanvasGroup = GetComponent<CanvasGroup>();

        loseProgressButton.onClick.AddListener(() => {

            OnLoseProgress();

        });

        reviveWithAdButton.onClick.AddListener(() => {

            if (reviveUsed)
                return;

            reviveUsed = true;
            GameManager.Instance.OnPlayerRevive();

        });

        continueButton.onClick.AddListener(() => {

            OnLoseProgress();

        });
    }

    private void OnLoseProgress()
    {
        loseProgressButton.interactable = false;
        reviveWithAdButton.interactable = false;

        GameManager.Instance.OnLoseMoneyProgress();
    }

    public void ToggleWindow(bool toggle, bool recenter, bool noMoreSpaceInVan)
    {
        if(toggle)
            windowCanvasGroup.alpha = 1f;
        else
            windowCanvasGroup.alpha = 0f;

        windowCanvasGroup.blocksRaycasts = toggle;
        windowCanvasGroup.interactable = toggle;

        for (int i = 0; i < allRecenterItems.Length; ++i)
        {
            if(recenter)
                allRecenterItems[i].RectTrans.anchoredPosition = allRecenterItems[i].NewPos;
            else
                allRecenterItems[i].RectTrans.anchoredPosition = allRecenterItems[i].InitialPos;
        }

        if (toggle && reviveUsed)
        {
            reviveWithAdButton.gameObject.SetActive(false);

            // The button that is left moves to the middle.
            RectTransform lose = (RectTransform)loseProgressButton.transform;
            lose.anchoredPosition = new Vector2(0f, lose.anchoredPosition.y);
        }

        if(noMoreSpaceInVan)
        {
            loseProgressButton.gameObject.SetActive(false);
            reviveWithAdButton.gameObject.SetActive(false);

            notEnoughSpaceUI.SetActive(true);
        }
    }
}
