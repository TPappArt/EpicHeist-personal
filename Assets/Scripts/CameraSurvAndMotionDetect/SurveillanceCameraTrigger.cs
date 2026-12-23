using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurveillanceCameraTrigger : MonoBehaviour
{
    // How much of the original floor area guards and cameras watch.
    private const float viewArea = 0.98f;

    [SerializeField] private MeshRenderer[] allMeshRenderers;
    [SerializeField] private Material[] allMeshMaterialsRed;

    private Material[] allDefaultMaterials;
    private Collider triggerCollider;

    private void Awake()
    {
        allDefaultMaterials = new Material[allMeshRenderers.Length];

        for (int i = 0; i < allMeshRenderers.Length; ++i)
        {
            allDefaultMaterials[i] = allMeshRenderers[i].material;
        }

        triggerCollider = GetComponent<Collider>();
        transform.localScale *= Mathf.Sqrt(viewArea);
    }

    private void Start()
    {
        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;

        bool isGuard = GetComponentInParent<SleepyManScript>() != null;

        if (!isGuard && Crew.CameraRest > 0f)
            StartCoroutine(Rest(Crew.CameraRest));
    }

    // Fingers and the fuses: the camera sees nothing until the power is back.
    private IEnumerator Rest(float seconds)
    {
        Vector3 size = transform.localScale;
        transform.localScale = Vector3.zero;

        while (seconds > 0f)
        {
            if (GameManager.Instance.IsInGameplay)
                seconds -= Time.deltaTime;

            yield return null;
        }

        transform.localScale = size;
    }

    private void OnTriggerEnter(Collider other)
    {
        // A player on another floor of the building is not seen.
        if (other.CompareTag(ConstantStrings.PlayerTag) && !PreviewTools.IsCalm &&
            Mathf.Abs(other.transform.position.y - transform.position.y) < Building.StoreyHeight * 0.6f)
        {
            //Debug.LogError("Test Surv Camera");
            GameManager.Instance.OnCopsArriving();
        }
    }

    private void OnPlayerDetected()
    {
        for(int i = 0; i < allMeshRenderers.Length; ++i)
        {
            allMeshRenderers[i].material = allMeshMaterialsRed[i];
        }

        triggerCollider.enabled = false;
    }

    private void OnRevive()
    {
        for (int i = 0; i < allMeshRenderers.Length; ++i)
        {
            allMeshRenderers[i].material = allDefaultMaterials[i];
        }

        triggerCollider.enabled = true;
    }
}
