using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepyManScript : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;

    private Transform playerToFollow;
    private Quaternion rotation;
    private Vector3 lookPos;
    private Animator animator;

    private Vector3[] allPoints;
    private int currentPointIndex = 0;
    private bool followPoints;
    private float walkToPointParam;
    private Vector3 lastPos;
    private Coroutine walkToPointsCo;
    private float distToCurrentPoint;
    private bool pathPointsRequested;

    /// <summary>Set for guards in buildings. Others use the level's own path.</summary>
    [HideInInspector] public Vector3[] OwnPath;

    /// <summary>Who this is. The old man of the original levels, unless a building says otherwise.</summary>
    [HideInInspector] public GuardLook Look = GuardLook.Old;

    /// <summary>The points this guard walks between, once it has started.</summary>
    public Vector3[] Path { get { return allPoints; } }

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(0.2f);

        GameManager.OnCameraAndMotionAlerted += OnPlayerDetected;
        GameManager.OnReviveEvent += OnRevive;

        playerToFollow = GameManager.Instance.PlayerScript.transform;

        allPoints = OwnPath != null && OwnPath.Length > 0 ? OwnPath : GameManager.Instance.RequestAllPathPoints();

        lastPos = transform.position;
        distToCurrentPoint = Vector3.Distance(lastPos, allPoints[currentPointIndex]);

        walkToPointsCo = StartCoroutine(OnWalkToPointsCo());
        followPoints = true;
        pathPointsRequested = true;

        yield return null;
    }

    private void Update()
    {
        if (!pathPointsRequested)
            return;

        if(followPoints)
            lookPos = allPoints[currentPointIndex] - transform.position;
        else
            lookPos = playerToFollow.position - transform.position;

        lookPos.y = 0;

        if (lookPos == Vector3.zero)
            return;

        rotation = Quaternion.LookRotation(lookPos);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 6f);
    }

    private IEnumerator OnWalkToPointsCo()
    {
        while(currentPointIndex < allPoints.Length - 1)
        {
            walkToPointParam += Time.deltaTime / (distToCurrentPoint / walkSpeed);
            transform.position = Vector3.Lerp(lastPos, allPoints[currentPointIndex], walkToPointParam);

            if (walkToPointParam >= 1f)
            {
                lastPos = allPoints[currentPointIndex];
                ++currentPointIndex;
                distToCurrentPoint = Vector3.Distance(lastPos, allPoints[currentPointIndex]);
                walkToPointParam = 0f;
            }

            yield return null;
        }

        //--currentPointIndex;

        while (currentPointIndex > 0)
        {
            walkToPointParam += Time.deltaTime / (distToCurrentPoint / walkSpeed);
            transform.position = Vector3.Lerp(lastPos, allPoints[currentPointIndex], walkToPointParam);

            if (walkToPointParam >= 1f)
            {
                lastPos = allPoints[currentPointIndex];
                --currentPointIndex;
                distToCurrentPoint = Vector3.Distance(lastPos, allPoints[currentPointIndex]);
                walkToPointParam = 0f;
            }

            yield return null;
        }

        walkToPointsCo = StartCoroutine(OnWalkToPointsCo());

        yield return null;
    }

    private void OnPlayerDetected()
    {
        followPoints = false;
        animator.SetBool("Angry", true);
        StopCoroutine(walkToPointsCo);
    }

    private void OnRevive()
    {
        //walkToPointParam = 0f;
        animator.SetBool("Angry", false);
        followPoints = true;
        walkToPointsCo = StartCoroutine(OnWalkToPointsCo());
    }
}
