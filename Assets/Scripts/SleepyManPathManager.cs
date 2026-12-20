using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepyManPathManager : MonoBehaviour
{
    [SerializeField] private Transform[] allPathPoints;

    private void Start()
    {
        GameManager.Instance.SubscribeToPathPoints(allPathPoints);
    }
}
