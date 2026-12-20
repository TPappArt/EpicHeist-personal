using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SurveillanceFollower : MonoBehaviour
{
    private bool followPlayer;
    private Transform playerToFollow;
    private Quaternion initialRot;
    private Quaternion rotation;
    private Vector3 lookPos;

    private void Start()
    {
        playerToFollow = GameManager.Instance.PlayerScript.transform;
        initialRot = transform.rotation;

        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;
    }

    private void Update()
    {
        if (followPlayer)
        {
            lookPos = playerToFollow.position - transform.position;
            lookPos.y = 0;
            rotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 2f);
        }
    }

    private void OnPlayerDetected()
    {
        followPlayer = true;
    }

    private void OnRevive()
    {
        followPlayer = false;
        transform.rotation = initialRot;
    }
}
