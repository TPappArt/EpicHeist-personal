using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurveillanceCameraTrigger : MonoBehaviour
{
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
    }

    private void Start()
    {
        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;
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
