using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateHandByTime : MonoBehaviour
{
    [SerializeField] private Transform handToRotate;
    [SerializeField] private float timeInterval = 1f;

    Coroutine rotateHandCo;

    private IEnumerator RotateHandCo()
    {
        yield return new WaitForSecondsRealtime(timeInterval);

        handToRotate.transform.rotation = Quaternion.Euler(0f, 180f, 107.4f);

        yield return new WaitForSecondsRealtime(timeInterval);

        handToRotate.transform.rotation = Quaternion.Euler(0f, 0f, 107.4f);

        rotateHandCo = StartCoroutine(RotateHandCo());
        yield return null;
    }

    private void OnEnable()
    {
        rotateHandCo = StartCoroutine(RotateHandCo());
    }
    private void OnDestroy()
    {
        if (rotateHandCo != null)
            StopCoroutine(rotateHandCo);
    }
}
