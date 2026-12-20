using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HelpTipScript : MonoBehaviour
{
    [SerializeField] private RectTransform helpHandTip;
    [SerializeField] private float animSpeed = 2f;
    [SerializeField] private RectTransform[] allPoints;

    private Vector2 initialHandPos;
    private Vector2 currentHandPos;

    private int pointsCount;
    private int allPointsCount;
    private float posParam;

    private Coroutine followPointsCo;

    private void Awake()
    {
        initialHandPos = helpHandTip.anchoredPosition;
        currentHandPos = initialHandPos;

        allPointsCount = allPoints.Length;
    }

    private void Start()
    {
        followPointsCo = StartCoroutine(OnFollowPoints());
    }

    private void Update()
    {
        helpHandTip.anchoredPosition = currentHandPos;
    }

    private IEnumerator OnFollowPoints()
    {
        while(pointsCount < allPointsCount)
        {
            posParam += Time.deltaTime * animSpeed;
            currentHandPos = Vector2.Lerp(initialHandPos, allPoints[pointsCount].anchoredPosition, posParam);

            if(posParam >= 1f)
            {
                initialHandPos = allPoints[pointsCount].anchoredPosition;
                ++pointsCount;
                posParam = 0f;
            }
            yield return null;
        }

        initialHandPos = allPoints[0].anchoredPosition;
        pointsCount = 0;
        posParam = 0f;
        followPointsCo = StartCoroutine(OnFollowPoints());

        yield return null;
    }

    public void CloseCoroutineAndDestroy()
    {
        if(followPointsCo != null)
            StopCoroutine(OnFollowPoints());

        Destroy(gameObject);
    }
}
