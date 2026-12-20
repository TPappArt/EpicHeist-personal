using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameplayTutorialManager : MonoBehaviour
{
    public static GameplayTutorialManager Instance { get; private set; }

    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject blackBg;
    [SerializeField] private CanvasGroup canvasGrp;
    [SerializeField] private GameObject[] allTutorialPhases;

    private bool isInPhase = false;
    private int phaseIndex = 0;
    private Vector3 playerStartPos;
    private Transform playerTransform;
    private GameObject moneyPickable;

    private bool secondPhaseOpened = false;

    private void Awake()
    {
        Instance = this;

        closeButton.onClick.AddListener(() => 
        {
            ToggleCurrentPhase(false);
            UpdateTutorialPhase();
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        });
    }

    private void Start()
    {
        if (DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 1)
        {
            Destroy(gameObject);
        }

        playerTransform = GameManager.Instance.PlayerScript.transform;
        playerStartPos = playerTransform.position;
    }

    private void Update()
    {
        if(phaseIndex == 0)
        {
            if(playerStartPos.z - playerTransform.position.z > 1.3f)
            {
                OpenFirstPhase();
            }
        }
        else if(phaseIndex == 1)
        {
            if (!moneyPickable.activeInHierarchy)
            {
                OpenSecondPhase();
            }
        }
        else if (phaseIndex == 2)
        {
            if ((Input.GetKeyDown(KeyCode.Mouse0) || Input.anyKeyDown) && isInPhase)
            {
                ToggleCurrentPhase(false);
                UpdateTutorialPhase();
            }
        }

        //if(Input.GetKeyDown(KeyCode.Mouse0))
        //{
        //    ToggleCurrentPhase(false);
        //    UpdateTutorialPhase();
        //}
    }

    public void OpenFirstPhase()
    {
        ToggleCurrentPhase(true);

        moneyPickable = GameObject.Find("MoneyPickable");
    }

    public void OpenSecondPhase()
    {
        if (secondPhaseOpened)
            return;

        ToggleCurrentPhase(true, false);
        secondPhaseOpened = true;
    }

    public void OpenThirdPhase()
    {
        ToggleCurrentPhase(true);
        closeButton.gameObject.SetActive(false);
        blackBg.gameObject.SetActive(false);
    }

    private void ToggleCurrentPhase(bool active, bool applyOnInput = true)
    {
        canvasGrp.alpha = active ? 1f : 0f;
        canvasGrp.interactable = active;
        canvasGrp.blocksRaycasts = active;

        Time.timeScale = active ? 0 : 1;

        isInPhase = active;

        allTutorialPhases[phaseIndex].SetActive(active);

        if (applyOnInput)
        {
            GameManager.Instance.TogglePlayerInput(!active);
        }
    }

    private void UpdateTutorialPhase()
    {
        if(phaseIndex == 2)
        {
            DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial = 1;
            DataManager.Instance.CurrentGlobalData.FirstTimePlayed = 1;
            DataManager.Instance.UpdateLevel();
        }

        ++phaseIndex;
    }
}
