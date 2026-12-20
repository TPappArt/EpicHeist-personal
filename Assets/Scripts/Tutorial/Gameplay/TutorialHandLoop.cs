using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TutorialHandLoop : MonoBehaviour
{
    [SerializeField] private Image circleFill;

    private float circleFillValue;
    private Coroutine circleFillCo;

    private IEnumerator CircleFillCo()
    {
        circleFillValue = 0f;

        while(circleFillValue < 1f)
        {
            circleFillValue += Time.unscaledDeltaTime;
            circleFill.fillAmount = circleFillValue;
            yield return null;
        }

        circleFillCo = StartCoroutine(CircleFillCo());

        yield return null;
    }

    private void OnEnable()
    {
        circleFillCo = StartCoroutine(CircleFillCo());
    }

    private void OnDestroy()
    {
        if(circleFillCo != null)
            StopCoroutine(circleFillCo);
    }
}
