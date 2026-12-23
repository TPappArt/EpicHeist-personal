using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurveillanceCameraScript : MonoBehaviour
{
    [SerializeField] private bool isMotionDetector;
    [SerializeField] private float minAngle = 30f;
    [SerializeField] private float maxAngle = 30f;
    [SerializeField] private float rotateSpeed = 3f;

    private Coroutine rotationCo;
    private Vector3 initialRotation;
    private Quaternion initialQuaternionRotation;
    private Quaternion startRotation;
    private Quaternion endRotation;
    private float rotationParameter = 0f;

    /// <summary>For cameras placed in code: how far it turns, in degrees. Call it before the first frame.</summary>
    public void SetSweep(float min, float max)
    {
        minAngle = min;
        maxAngle = max;
    }

    private void Start()
    {
        initialRotation = transform.localEulerAngles;
        initialQuaternionRotation = transform.localRotation;

        startRotation = Quaternion.Euler(initialRotation.x, minAngle, initialRotation.z);
        endRotation = Quaternion.Euler(initialRotation.x, maxAngle, initialRotation.z);

        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;

        rotationCo = StartCoroutine(Rotate());
    }

    private void OnPlayerDetected()
    {
        if(rotationCo != null)
            StopCoroutine(rotationCo);

        rotationParameter = 0f;

        if(!isMotionDetector)
            StartCoroutine(RotateToInitialPos());
    }

    private void OnRevive()
    {
        // Back to work, from wherever the camera was looking.
        StopAllCoroutines();
        enabled = true;
        rotationParameter = 0f;
        rotationCo = StartCoroutine(Rotate());
    }

    private IEnumerator RotateToInitialPos()
    {
        Quaternion currentRot = transform.localRotation;

        while (rotationParameter < 1f)
        {
            rotationParameter += Time.deltaTime * 2f;
            transform.localRotation = Quaternion.Lerp(currentRot, initialQuaternionRotation, rotationParameter);
            yield return null;
        }

        this.enabled = false;
        yield return null;
    }

    private IEnumerator Rotate()
    {
        while(rotationParameter < 1f)
        {
            rotationParameter += Time.deltaTime * rotateSpeed;
            transform.localRotation = Quaternion.Lerp(startRotation, endRotation, rotationParameter);
            yield return null;
        }

        while (rotationParameter > 0f)
        {
            rotationParameter -= Time.deltaTime * rotateSpeed;
            transform.localRotation = Quaternion.Lerp(startRotation, endRotation, rotationParameter);
            yield return null;
        }

        rotationCo = StartCoroutine(Rotate());
        yield return null;
    }
}
