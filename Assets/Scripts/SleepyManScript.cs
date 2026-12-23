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

    // A guard who stopped can be pushed away, so he never blocks a doorway for good.
    private const float pushDistance = 0.85f, pushSpeed = 2.6f, bodyRadius = 0.26f, longestBlock = 0.6f;
    private float blockedTime;
    private Collider[] ownColliders;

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

        if (!followPoints)
            StepAside();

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

    private void StepAside()
    {
        Vector3 apart = transform.position - playerToFollow.position;
        float height = Mathf.Abs(apart.y);
        apart.y = 0f;

        Vector3 walking = GameManager.Instance.PlayerScript.WalkDirection;
        bool isPushed = height < 1f && apart.magnitude < pushDistance && Vector3.Dot(walking, apart.normalized) > 0.3f;

        if (!isPushed)
        {
            blockedTime = Mathf.Max(0f, blockedTime - Time.deltaTime);

            if (apart.magnitude > pushDistance + 0.3f || height > 1f)
                SetSolid(true);

            return;
        }

        // Along with the player first, then more and more to the side.
        foreach (float turn in new[] { 0f, 35f, -35f, 70f, -70f, 100f, -100f })
        {
            Vector3 way = Quaternion.Euler(0f, turn, 0f) * walking;

            if (!HasRoom(way))
                continue;

            transform.position += way * pushSpeed * Time.deltaTime;
            return;
        }

        // In a corner there is nowhere to go: let the player squeeze past.
        blockedTime += Time.deltaTime;

        if (blockedTime > longestBlock)
            SetSolid(false);
    }

    private bool HasRoom(Vector3 way)
    {
        Vector3 middle = transform.position + Vector3.up * 0.9f;

        foreach (RaycastHit hit in Physics.SphereCastAll(middle, bodyRadius, way, 0.15f, Physics.AllLayers, QueryTriggerInteraction.Ignore))
        {
            if (!hit.transform.IsChildOf(transform) && !hit.transform.IsChildOf(playerToFollow))
                return false;
        }

        return true;
    }

    private void SetSolid(bool solid)
    {
        if (ownColliders == null)
            ownColliders = System.Array.FindAll(GetComponentsInChildren<Collider>(), part => part.enabled && !part.isTrigger);

        foreach (Collider part in ownColliders)
            part.enabled = solid;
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
        SetSolid(true);

        // Walk on from here, he may have been pushed away from his path.
        lastPos = transform.position;
        distToCurrentPoint = Mathf.Max(0.01f, Vector3.Distance(lastPos, allPoints[currentPointIndex]));
        walkToPointParam = 0f;
        walkToPointsCo = StartCoroutine(OnWalkToPointsCo());
    }
}
