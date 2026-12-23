using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.NiceVibrations;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float engagementTime = 1f;
    [SerializeField] private Rigidbody playerRB;
    [SerializeField] private ConfigurableJoint playerHookJoint;
    [SerializeField] private BoxCollider playerCarryCollider;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private AudioClip[] footstepSounds;

    [HideInInspector] public float MoveSpeedMulti;
    private bool noInput = false;
    private Vector3 joystickDirection;
    private Vector3 lookDirection;
    private float rBodyVelocity;

    private int carryState = 0;
    private Coroutine engagingItemCo;
    private Coroutine engagingBonusTimeCo;
    private ValuableObject engagedItem;
    private Rigidbody engagedItemRigidbody;
    private bool engagingItem = false;
    [HideInInspector] public bool IsCarrying = false;
    private int itemEngagedIndex = 0;

    private Vector3 lastJoystickPos;

    private AudioSource footstepSource;
    private float waitForWalkSoundTimer;
    private int footstepSoundIndex;

    private Vector3 initialPos;

    private const float climbTime = 0.9f;
    private Coroutine climbingCo;

    /// <summary>Where the player is trying to walk, or zero when standing still.</summary>
    public Vector3 WalkDirection
    {
        get
        {
            bool isSteering = Input.GetKey(KeyCode.Mouse0) || IsKeyboardMoveHeld();
            return isSteering && !noInput ? joystickDirection.normalized : Vector3.zero;
        }
    }

    private void Awake()
    {
        MoveSpeedMulti = 1f;
        noInput = true;

        //Startup look rotation
        lookDirection = new Vector3(0, 0, -1);

        initialPos = transform.position;
    }

    private void Start()
    {
        if(MainMenuManager.Instance != null)
        {
            Destroy(playerHookJoint);
            Destroy(playerRB);
            Destroy(this);
        }
        else
        {
            GameManager.OnReviveEvent += OnRevive;
            engagementTime *= Gear.GrabTime;
            walkSpeed *= Gear.WalkSpeed;
        }

        footstepSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (climbingCo != null)
            return;

        playerAnimator.SetBool("IsWalking", IsWalking() && !noInput);
        playerAnimator.speed = IsWalking() ? (walkSpeed * MoveSpeedMulti) / 2f : 1f;

        if (noInput)
            return;

        if (!engagingItem && engagedItem == null)
            ScanForObjects();

        if(IsCarrying)
        {   
            // Keyboard: Space drops what the player is carrying (the same as a tap on touch screens).
            if(Input.GetKeyDown(KeyCode.Space))
            {
                DisengageWithItem();
            }
            else if(Input.GetKey(KeyCode.Mouse0))
            {
                lastJoystickPos = joystickDirection;
            }
            else if(Input.GetKeyUp(KeyCode.Mouse0))
            {
                if (lastJoystickPos == Vector3.zero)
                    DisengageWithItem();
            }
        }
    }

    private void FixedUpdate()
    {
        rBodyVelocity = playerRB.velocity.magnitude;

        if (noInput || climbingCo != null)
            return;

        PlayerRotation();

        if (Input.GetKey(KeyCode.Mouse0) || IsKeyboardMoveHeld())
            PlayerMovement();

        if (Input.GetKeyDown(KeyCode.Mouse0))
            waitForWalkSoundTimer = 1f;
    } 

    private void PlayerMovement()
    {
        if(engagingItemCo != null && !IsCarrying)
        {
            StopCoroutine(engagingItemCo);
            GameManager.Instance.OnInteractionPopup(false);
            engagingItem = false;
            engagingItemCo = null;
        }

        if(engagingBonusTimeCo != null && !IsCarrying)
        {
            StopCoroutine(engagingBonusTimeCo);
            GameManager.Instance.OnInteractionPopup(false);
            engagingItem = false;
        }

        joystickDirection = new Vector3(-SimpleInput.GetAxis("Horizontal"), 0, -SimpleInput.GetAxis("Vertical")); //new Vector3(-ReturnHorizontalValue(), 0, -ReturnVerticalValue());

        // Keyboard (WASD / arrow keys) for the browser build. Uses the same axis
        // mapping as the on-screen joystick, so "up" moves the player up the screen.
        Vector3 keyboardDirection = KeyboardDirection();
        if (keyboardDirection != Vector3.zero)
            joystickDirection = keyboardDirection.normalized;

        //Movement
        if(joystickDirection.magnitude > 0.2f)
        {
            OnWalkSound();

            playerRB.velocity = joystickDirection * 40f;

            if (playerRB.velocity.magnitude > walkSpeed * MoveSpeedMulti)
                playerRB.velocity = Vector3.ClampMagnitude(playerRB.velocity, walkSpeed * MoveSpeedMulti);
        }
    }

    private void PlayerRotation()
    {
        if (carryState == 2)
        {
            lookDirection = engagedItem.transform.position - transform.position;
            lookDirection.y = 0f;
        }
        else if (carryState == 1)
        {
            if (joystickDirection != Vector3.zero)
                lookDirection = joystickDirection;

            engagedItemRigidbody.MovePosition(transform.position + transform.forward * 0.4f + Vector3.up * 0.9f);
            engagedItemRigidbody.MoveRotation(transform.rotation);
        }
        else
        {
            if (joystickDirection != Vector3.zero)
                lookDirection = joystickDirection;
        }

        transform.forward = lookDirection;
    }

    private void ScanForObjects()
    {
        var rayLength = 0.75f;
        var offset = new Vector3(0f, 0.5f, 0f);

        var hits = Physics.BoxCastAll(transform.position + offset, new Vector3(0.5f, 1f, 0f), transform.forward, transform.rotation, rayLength);

        ValuableObject best = BestLoot(hits);

        if (best != null && !IsCoffeeNearer(hits, best))
        {
            GameManager.Instance.OnInteractionPopup(true, engagementTime, best.transform.position);
            engagingItemCo = StartCoroutine(EnageWithItemCo(best));
            engagingItem = true;
            return;
        }

        for (int i = 0; i < hits.Length; ++i)
        {
            if (hits[i].collider.gameObject.tag == ConstantStrings.BonusTimeTag)
            {
                GameManager.Instance.OnInteractionPopup(true, engagementTime, hits[i].transform.position);
                engagingBonusTimeCo = StartCoroutine(EngageWithTimeBonus(hits[i].transform.GetComponent<BonusTimerObj>()));
                engagingItem = true;
                return;
            }
        }
    }

    private bool IsCoffeeNearer(RaycastHit[] hits, ValuableObject loot)
    {
        float reach = Vector3.Distance(loot.GetComponent<Collider>().ClosestPointOnBounds(transform.position), transform.position);

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.tag == ConstantStrings.BonusTimeTag
                && Vector3.Distance(hit.collider.ClosestPointOnBounds(transform.position), transform.position) < reach)
                return true;
        }

        return false;
    }

    /// <summary>
    /// What the hand goes for: first what the job asks for, then what stands on top of
    /// something else, then what is nearest. So a laptop comes before the table under it.
    /// </summary>
    private ValuableObject BestLoot(RaycastHit[] hits)
    {
        ValuableObject best = null;
        float bestScore = float.MinValue;

        foreach (RaycastHit hit in hits)
        {
            if (hit.collider.gameObject.tag != ConstantStrings.ItemEngageableTag)
                continue;

            ValuableObject loot = hit.transform.GetComponent<ValuableObject>();
            Vector3 apart = hit.collider.ClosestPointOnBounds(transform.position) - transform.position;
            float height = hit.collider.bounds.min.y - transform.position.y;
            apart.y = 0f;

            float score = -apart.magnitude;

            if (loot.Type == ValuableObject.ValuableType.Carryable)
                score += height * 2f;

            if (ObjectivesManager.Instance.IsWanted(loot.ItemIndex))
                score += 10f;

            if (score > bestScore)
            {
                best = loot;
                bestScore = score;
            }
        }

        return best == null ? null : TopOf(best);
    }

    // The edge of a table is in reach before the laptop in the middle of it.
    private static ValuableObject TopOf(ValuableObject loot)
    {
        if (ObjectivesManager.Instance.IsWanted(loot.ItemIndex))
            return loot;

        Bounds under = loot.GetComponent<Collider>().bounds;

        foreach (Collider near in Physics.OverlapBox(under.center + Vector3.up * under.extents.y, new Vector3(under.extents.x, 0.2f, under.extents.z)))
        {
            Bounds top = near.bounds;

            if (near.gameObject.tag != ConstantStrings.ItemEngageableTag || near.gameObject == loot.gameObject)
                continue;

            ValuableObject onTop = near.GetComponent<ValuableObject>();

            if (onTop.Type == ValuableObject.ValuableType.Carryable
                && top.min.y > under.center.y && top.center.x > under.min.x && top.center.x < under.max.x
                && top.center.z > under.min.z && top.center.z < under.max.z)
                return onTop;
        }

        return loot;
    }

    #region Item Engagements

    private IEnumerator EngageWithTimeBonus(BonusTimerObj bonusTimerObj)
    {
        yield return new WaitForSeconds(engagementTime);
        bonusTimerObj.OnGetTimeBonus();
        engagingItem = false;
        yield return null;
    }

    private IEnumerator EnageWithItemCo(ValuableObject itemEngaged)
    {
        yield return new WaitForSeconds(engagementTime);

        engagedItem = itemEngaged;
        engagedItem.Engage();

        itemEngagedIndex = itemEngaged.ItemIndex;

        switch (itemEngaged.Type)
        {
            case ValuableObject.ValuableType.Pickable:
                EngageWithPickable();
                break;
            case ValuableObject.ValuableType.Carryable:
                GameManager.Instance.ToggleNoiseBar(true);
                EngageWithCarryable();
                GameManager.Instance.EngageWithCarryOrDrag();
                break;
            case ValuableObject.ValuableType.Draggable:
                GameManager.Instance.ToggleNoiseBar(true);
                EngageWithDraggable();
                GameManager.Instance.EngageWithCarryOrDrag();
                break;
            default:
                Debug.LogError("Unknown valuable type!");
                break;
        }

        if (DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 0)
            StartCoroutine(ShowSecondPhaseTutorial());

        yield return null;
    }

    private void EngageWithPickable()
    {
        playerAnimator.SetTrigger("GrabPickable");
        //DeliverItem();
        engagedItem.Deliver();

        MMVibrationManager.Haptic(HapticTypes.MediumImpact, true, false);

        DisengageWithItem();
    }

    private void EngageWithCarryable()
    {
        IsCarrying = true;

        engagedItemRigidbody = engagedItem.GetComponent<Rigidbody>();

        playerAnimator.SetBool("IsCarrying", true);

        playerCarryCollider.enabled = true;
        playerCarryCollider.center = engagedItem.BoxColliderCenter;
        playerCarryCollider.size = engagedItem.BoxColliderSize;

        carryState = 1;
    }

    private void EngageWithDraggable()
    {
        IsCarrying = true;

        HookItem();

        //engagedItemRigidbody = engagedItem.GetComponent<Rigidbody>();

        playerAnimator.SetBool("IsDragging", true);

        carryState = 2;
    }

    private void HookItem()
    {
        playerHookJoint.connectedBody = engagedItem.GetComponent<Rigidbody>();
        playerHookJoint.xMotion = ConfigurableJointMotion.Locked;
        playerHookJoint.yMotion = ConfigurableJointMotion.Locked;
        playerHookJoint.zMotion = ConfigurableJointMotion.Locked;
    }

    private void UnhookItem()
    {
        playerHookJoint.connectedBody = null;
        playerHookJoint.xMotion = ConfigurableJointMotion.Free;
        playerHookJoint.yMotion = ConfigurableJointMotion.Free;
        playerHookJoint.zMotion = ConfigurableJointMotion.Free;
    }

    #endregion

    public void DisengageWithItem()
    {
        if (engagedItem == null)
            return;

        playerCarryCollider.enabled = false;
        engagedItem.Disengage();

        UnhookItem();

        playerAnimator.SetBool("IsCarrying", false);
        playerAnimator.SetBool("IsDragging", false);
        playerAnimator.SetBool("IsWalking", false);

        carryState = 0;

        IsCarrying = false;

        if (engagedItem.Type != ValuableObject.ValuableType.Pickable)
        {
            GameManager.Instance.EngageWithCarryOrDrag();
            GameManager.Instance.ToggleNoiseBar(false);
        }

        engagedItem = null;
    }

    //public void DeliverItem()
    //{
    //    if (engagedItem == null)
    //        return;

    //    //engagedItem.Deliver();

    //    playerHookJoint.connectedBody = null;
    //    playerHookJoint.xMotion = ConfigurableJointMotion.Free;
    //    playerHookJoint.yMotion = ConfigurableJointMotion.Free;
    //    playerHookJoint.zMotion = ConfigurableJointMotion.Free;

    //    playerAnimator.SetBool("IsDragging", false);
    //    playerAnimator.SetBool("IsCarrying", false);

    //    carryState = 0;
    //    isCarrying = false;
    //    engagingItem = false;

    //    engagedItem = null;

    //    GameManager.Instance.TogglePlaceObjHint(false);
    //}

    //private void LootItemToVan()
    //{
    //    GameManager.Instance.UpdateLootedItems(itemEngagedIndex);
    //}

    #region Stairs

    /// <summary>Walks from one end of the stairs to the other, together with the item in hand.</summary>
    public void Climb(Vector3 from, Vector3 to)
    {
        if (climbingCo == null && !noInput)
            climbingCo = StartCoroutine(ClimbCo(from, to));
    }

    private IEnumerator ClimbCo(Vector3 from, Vector3 to)
    {
        Vector3 start = transform.position;
        Vector3 direction = to - from;
        direction.y = 0f;
        direction.Normalize();

        Rigidbody item = engagedItem != null ? engagedItem.GetComponent<Rigidbody>() : null;
        bool isDragging = carryState == 2;
        Vector3 itemOffset = direction * 0.4f + Vector3.up * 0.9f;
        Vector3 itemStart = item != null ? item.position : Vector3.zero;

        if (isDragging)
        {
            // A dragged item goes ahead, at the distance it already had.
            Vector3 toItem = itemStart - start;
            float height = toItem.y;
            toItem.y = 0f;
            itemOffset = direction * toItem.magnitude + Vector3.up * height;

            UnhookItem();
            item.isKinematic = true;
        }

        playerRB.velocity = Vector3.zero;
        playerRB.isKinematic = true;
        lookDirection = direction;
        transform.forward = direction;
        playerAnimator.SetBool("IsWalking", true);
        playerAnimator.speed = 1.6f;

        // The first bit lines the player up with the stairs.
        const float lineUp = 0.15f;

        for (float time = 0f; time < climbTime; time += Time.deltaTime)
        {
            float progress = time / climbTime;
            Vector3 position = progress < lineUp
                ? Vector3.Lerp(start, from, progress / lineUp)
                : Vector3.Lerp(from, to, (progress - lineUp) / (1f - lineUp));

            transform.position = position;

            if (item != null)
                item.transform.position = Vector3.Lerp(itemStart, position + itemOffset, progress / lineUp);

            yield return null;
        }

        transform.position = to;

        if (item != null)
            item.transform.position = to + itemOffset;

        Physics.SyncTransforms();
        playerRB.isKinematic = false;

        if (isDragging)
        {
            item.isKinematic = false;
            HookItem();
        }

        playerAnimator.speed = 1f;
        climbingCo = null;
    }

    private void StopClimbing()
    {
        if (climbingCo == null)
            return;

        StopCoroutine(climbingCo);
        climbingCo = null;
        playerRB.isKinematic = false;

        if (carryState == 2)
            engagedItem.GetComponent<Rigidbody>().isKinematic = false;
    }

    #endregion

    private static Vector3 KeyboardDirection()
    {
        return new Vector3(-Input.GetAxisRaw("Horizontal"), 0, -Input.GetAxisRaw("Vertical"));
    }

    public static bool IsKeyboardMoveHeld()
    {
        return KeyboardDirection() != Vector3.zero;
    }

    public bool IsWalking()
    {
        return rBodyVelocity > 0.2f;
    }

    private void OnWalkSound()
    {
        if (DataManager.Instance.CurrentGlobalData.SoundValue == 0)
            return;

        waitForWalkSoundTimer += IsWalking() ? (Time.fixedDeltaTime * walkSpeed * MoveSpeedMulti) / 1.3f : 0f;

        if (waitForWalkSoundTimer >= 1f)
        {
            footstepSoundIndex = Random.Range(0, footstepSounds.Length);
            footstepSource.PlayOneShot(footstepSounds[footstepSoundIndex]);
            waitForWalkSoundTimer = 0f;
        }
    }

    public void ToggleInput(bool hasInput)
    {
        noInput = !hasInput;

        if (engagingItemCo != null)
        {
            StopCoroutine(engagingItemCo);
            GameManager.Instance.OnInteractionPopup(false);
            engagingItem = false;
            engagingItemCo = null;
        }

        if (engagingBonusTimeCo != null)
        {
            StopCoroutine(engagingBonusTimeCo);
            GameManager.Instance.OnInteractionPopup(false);
            engagingItem = false;
        }

        joystickDirection = Vector3.zero;
        lookDirection = new Vector3(0, 0, -1);
    }

    private void OnRevive()
    {
        StopClimbing();
        DisengageWithItem();

        transform.position = initialPos;
        transform.forward = lookDirection;
    }

    private IEnumerator ShowSecondPhaseTutorial()
    {
        yield return new WaitForSeconds(0.5f);
      
        GameplayTutorialManager.Instance.OpenSecondPhase();

        yield return null;
    }
}
