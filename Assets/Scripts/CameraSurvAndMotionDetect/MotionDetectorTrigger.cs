using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotionDetectorTrigger : MonoBehaviour
{
    [SerializeField] private float timeToGetSpoted = 1f;
    [SerializeField] private float flickerStartSpeed = 5f;
    [SerializeField] private float flickerIncreaseSpeed = 1.5f;
    [SerializeField] private MeshRenderer sightMeshRenderer;
    [SerializeField] private Material sightMaterialRed;

    private Collider triggerCollider;
    private Material sightDefaultMaterial;
    private Color colorSightDefault;
    private float flickerSpeed;
    private bool playerWalkInTrigger;

    private Coroutine flickerCo;
    private Coroutine startCountDown;
    private Coroutine returnToNormalAlphaCo;

    private void Awake()
    {
        sightDefaultMaterial = sightMeshRenderer.material;
        colorSightDefault = sightMeshRenderer.material.color;

        triggerCollider = GetComponent<Collider>();
    }

    private void Start()
    {
        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;

        flickerSpeed = flickerStartSpeed;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(ConstantStrings.PlayerTag) && !PreviewTools.IsCalm)
        {
            if (GameManager.Instance.PlayerScript.IsWalking())
            {
                OnPlayerWalkInTrigger();

                //Debug.LogError("Test Motion Detector");
                //GameManager.Instance.OnCopsArriving();
            }
            else
            {
                OnPlayerExitTrigger();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(ConstantStrings.PlayerTag))
        {
            OnPlayerExitTrigger();
        }
    }

    private void OnPlayerWalkInTrigger()
    {      
        if (!playerWalkInTrigger)
        {
            SoundManager.Instance.PlaySound(SoundManager.SoundType.MotionDetectorSound);

            if (returnToNormalAlphaCo != null)
                StopCoroutine(returnToNormalAlphaCo);

            flickerCo = StartCoroutine(StartFlickering());
            startCountDown = StartCoroutine(StartCountdownToSpot());
            playerWalkInTrigger = true;
        }
    }

    private void OnPlayerExitTrigger()
    {
        if (playerWalkInTrigger)
        {
            if (flickerCo != null)
                StopCoroutine(flickerCo);

            if (startCountDown != null)
                StopCoroutine(startCountDown);

            flickerSpeed = flickerStartSpeed;
            colorSightDefault.a = 1f;
            sightDefaultMaterial.color = colorSightDefault;

            returnToNormalAlphaCo = StartCoroutine(ReturnSightToNormalAlpha());

            playerWalkInTrigger = false;
        }
    }

    private IEnumerator StartFlickering()
    {
        while(colorSightDefault.a > 0f)
        {
            colorSightDefault.a -= Time.deltaTime * flickerSpeed;
            sightDefaultMaterial.color = colorSightDefault;
            yield return null;
        }

        flickerSpeed += flickerIncreaseSpeed;

        while (colorSightDefault.a < 1f)
        {
            colorSightDefault.a += Time.deltaTime * flickerSpeed;
            sightDefaultMaterial.color = colorSightDefault;
            yield return null;
        }

        flickerSpeed += flickerIncreaseSpeed;

        flickerCo = StartCoroutine(StartFlickering());
        yield return null;
    }

    private IEnumerator StartCountdownToSpot()
    {
        yield return new WaitForSeconds(timeToGetSpoted);

        GameManager.Instance.OnCopsArriving();

        yield return null;
    }

    private IEnumerator ReturnSightToNormalAlpha()
    {
        while (colorSightDefault.a < 1f)
        {
            colorSightDefault.a += Time.deltaTime * flickerSpeed;
            sightDefaultMaterial.color = colorSightDefault;
            yield return null;
        }

        yield return null;
    }

    private void OnPlayerDetected()
    {
        // Switching the trigger off does not report the player leaving it.
        OnPlayerExitTrigger();
        sightMeshRenderer.material = sightMaterialRed;
        triggerCollider.enabled = false;
    }

    private void OnRevive()
    {
        sightMeshRenderer.material = sightDefaultMaterial;
        triggerCollider.enabled = true;
    }
}
