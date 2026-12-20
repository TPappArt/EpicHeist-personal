using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchSleepParticlesToAnger : MonoBehaviour
{
    [SerializeField] private Material angryMaterial;

    private Material sleepMaterial;
    private ParticleSystemRenderer particleSystemRenderer;

    private void Awake()
    {
        particleSystemRenderer = GetComponent<ParticleSystemRenderer>();

        sleepMaterial = particleSystemRenderer.material;

        GameManager.OnReviveEvent += OnSwitchToSleepMaterial;
        GameManager.OnCopsTillArriveEvent += OnSwitchToAngerMaterial;
    }
    private void OnSwitchToSleepMaterial()
    {
        particleSystemRenderer.material = sleepMaterial;
    }

    private void OnSwitchToAngerMaterial()
    {
        particleSystemRenderer.material = angryMaterial;
    }
}
