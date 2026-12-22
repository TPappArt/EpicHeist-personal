using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

/// <summary>Fingers in the cell. Once the door is open he walks in the player's footsteps to the van.</summary>
public class Prisoner : MonoBehaviour
{
    private const float stepLength = 0.15f;
    private const int stepsBehind = 6;
    private const float speed = 3.2f;
    private const float vanReach = 1.9f;

    public static Prisoner Current { get; private set; }

    private readonly Queue<Vector3> footsteps = new Queue<Vector3>();
    private Animator animator;
    private Vector3 lastFootstep;
    private Vector3 van;
    private bool following;

    public static void Create(Vector3 position, Transform storey)
    {
        GameObject obj = new GameObject("Prisoner");
        obj.transform.SetParent(storey, false);
        obj.transform.localPosition = position;

        Transform playerBody = GameManager.Instance.PlayerScript.transform.Find("Player_GFX");
        Transform body = Costume.CreatePrisoner(playerBody, obj.transform);
        body.localPosition = Vector3.zero;
        body.localRotation = Quaternion.identity;

        Prisoner prisoner = obj.AddComponent<Prisoner>();
        prisoner.animator = body.GetComponent<Animator>();
        Current = prisoner;
    }

    private void Start()
    {
        van = FindObjectOfType<DeliverObjTrigger>().transform.position;
    }

    private void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    public void Follow()
    {
        following = true;
        lastFootstep = PlayerPosition();
        footsteps.Enqueue(lastFootstep);
        GameManager.Instance.ShowToast(Crew.Name + ": \"About time! Lead the way.\"");
    }

    private void Update()
    {
        bool walking = false;

        if (following)
        {
            RememberFootsteps();

            if (footsteps.Count > stepsBehind || NearVan(PlayerPosition()))
                walking = WalkToNextFootstep();

            if (NearVan(transform.position))
                GetIn();
        }

        animator.SetBool("IsWalking", walking);
        animator.speed = walking ? speed / 2f : 1f;
    }

    private static Vector3 PlayerPosition()
    {
        return GameManager.Instance.PlayerScript.transform.position;
    }

    private bool NearVan(Vector3 position)
    {
        position.y = van.y;
        return Vector3.Distance(position, van) < vanReach;
    }

    private void RememberFootsteps()
    {
        Vector3 player = PlayerPosition();

        if (Vector3.Distance(player, lastFootstep) > stepLength)
        {
            lastFootstep = player;
            footsteps.Enqueue(player);
        }
    }

    private bool WalkToNextFootstep()
    {
        if (footsteps.Count == 0)
            return false;

        Vector3 target = footsteps.Peek();
        Vector3 direction = target - transform.position;
        direction.y = 0f;

        if (direction.magnitude > 0.02f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), Time.deltaTime * 10f);

        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.05f)
            footsteps.Dequeue();

        return true;
    }

    private void GetIn()
    {
        following = false;
        SoundManager.Instance.PlaySound(SoundManager.SoundType.DropOffSound);
        GameManager.Instance.OnPrisonerInVan();
        transform.DOScale(0f, 0.5f).SetEase(Ease.InBack, 3f).OnComplete(() => gameObject.SetActive(false));
    }
}
