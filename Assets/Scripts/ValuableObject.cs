using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using DG.Tweening;

public class ValuableObject : MonoBehaviour
{
    public enum ValuableType{Pickable, Carryable, Draggable}
    public enum Size {S = 3, M = 7, L = 10, XL = 12}

    public ValuableType Type;
    public int ItemIndex;
    [SerializeField] private Size draggableSize = default;
    [SerializeField] private int relativeWorth = 10;

    private Rigidbody rBody;
    private BoxCollider boxCollider;
    [HideInInspector] public Vector3 BoxColliderCenter;
    [HideInInspector] public Vector3 BoxColliderSize;

    private float playerSpeed;
    private float massOnDisengage;
    private float noiseFrequency;

    private float rBodyVelocity;
    private int vanUpLevel;

    /// <summary>For loot made in code. Call it while the object is still switched off.</summary>
    public void Setup(int itemIndex, ValuableType type, Size size, int worth)
    {
        ItemIndex = itemIndex;
        Type = type;
        draggableSize = size;
        relativeWorth = worth;
    }

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
        BoxColliderCenter = boxCollider.center;
        BoxColliderSize = boxCollider.size;

        if (Type != ValuableType.Pickable)
        {
            rBody = GetComponent<Rigidbody>();

            switch (draggableSize)
            {
                case Size.S:
                    massOnDisengage = 3f;
                    noiseFrequency = 0.43f;
                    playerSpeed = 0.65f;
                    break;
                case Size.M:
                    massOnDisengage = 7f;
                    noiseFrequency = 0.36f;
                    playerSpeed = 0.55f;
                    break;
                case Size.L:
                    massOnDisengage = 10f;
                    noiseFrequency = 0.3f;
                    playerSpeed = 0.45f;
                    break;
                case Size.XL:
                    massOnDisengage = 12f;
                    noiseFrequency = 0.23f;
                    playerSpeed = 0.35f;
                    break;
                default:
                    break;
            }

            rBody.mass = massOnDisengage;
        }
    }

    private void Start()
    {
        vanUpLevel = DataManager.Instance.RequestVanLevelUpgradeIndex();
        float playerAddSpeedFromUpp = (DataManager.Instance.RequestCharacterLevelUpgradeIndex() + 1) / 20f;

        if (Type != ValuableType.Pickable)
        {
            switch (draggableSize)
            {
                case Size.S:
                    playerSpeed = 0.65f + playerAddSpeedFromUpp;
                    break;
                case Size.M:
                    playerSpeed = 0.55f + playerAddSpeedFromUpp;
                    break;
                case Size.L:
                    playerSpeed = 0.45f + playerAddSpeedFromUpp;
                    break;
                case Size.XL:
                    playerSpeed = 0.35f + playerAddSpeedFromUpp;
                    break;
                default:
                    break;
            }

            playerSpeed = Mathf.Clamp(playerSpeed, 0f, 0.8f);
        }
    }

    private void Update()
    {
        if (Type == ValuableType.Pickable)
            return;

        rBodyVelocity = rBody.velocity.magnitude;

        if(rBodyVelocity > 0.3f)
        {
            GameManager.Instance.UpdateNoiseMeeter(noiseFrequency);
            //Debug.LogError(gameObject.name + " : " + rBodyVelocity);
        }
    }

    public void Engage()
    {
        GameManager.Instance.UpdatePlayerSpeed(playerSpeed);

        switch (Type)
        {
            case ValuableType.Pickable:
                break;
            case ValuableType.Carryable:
                boxCollider.isTrigger = true;
                rBody.isKinematic = true;
                break;
            case ValuableType.Draggable:
                rBody.mass = 1f;
                break;
        }    
    }

    public void Disengage()
    {
        GameManager.Instance.UpdatePlayerSpeed(1f);

        switch (Type)
        {
            case ValuableType.Pickable:
                break;
            case ValuableType.Carryable:
                boxCollider.isTrigger = false;
                rBody.isKinematic = false;
                break;
            case ValuableType.Draggable:
                rBody.mass = massOnDisengage;
                break;
        }
    }

    public void Deliver()
    {
        GameManager.Instance.UpdatePlayerSpeed(1f);

        gameObject.tag = "Untagged";

        if(Type == ValuableType.Pickable)
        {
            int itemWorthValue = LootPrices.Price(relativeWorth, vanUpLevel);
            GameManager.Instance.UpdateCurrency(itemWorthValue);
            GameManager.Instance.UpdateObjectiveAndObjCount(0, ItemIndex);
        }
        else
        {
            GameManager.Instance.UpdateLootedItems(ItemIndex);
            GameManager.Instance.UpdateObjectiveAndObjCount(1, ItemIndex);
            rBody.isKinematic = true;
        }

        transform.DOScale(0.0f, 0.5f).SetEase(Ease.InBack, 3f)
            .OnComplete(() => gameObject.SetActive(false));

        SoundManager.Instance.PlaySound(SoundManager.SoundType.DropOffSound);
    }
}
