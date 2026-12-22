using DG.Tweening;
using UnityEngine;

/// <summary>A locked door. Standing next to it tries the lock, the same way as picking up a coffee.</summary>
public class Door : BonusTimerObj
{
    public enum LockType { Safecracker, Key }

    private const float retryDelay = 4f;

    private LockType lockType;
    private Transform hinge;
    private bool isOpen;

    public static Door Create(string model, Vector3 position, LockType lockType, Transform storey)
    {
        GameObject obj = new GameObject("Door_" + model);
        obj.transform.SetParent(storey, false);
        obj.transform.localPosition = position;
        obj.tag = ConstantStrings.BonusTimeTag;

        float width = model == "vault_door" ? 1.8f : model == "cell_door" ? 1.1f : 1f;

        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, 0.75f, 0f);
        box.size = new Vector3(width, 1.5f, 0.25f);

        Transform hinge = new GameObject("Hinge").transform;
        hinge.SetParent(obj.transform, false);
        hinge.localPosition = new Vector3(-width / 2f, 0f, 0f);
        ModelLibrary.Prop(model, hinge).transform.localPosition = new Vector3(width / 2f, 0f, 0f);

        Door door = obj.AddComponent<Door>();
        door.lockType = lockType;
        door.hinge = hinge;
        return door;
    }

    public override void OnGetTimeBonus()
    {
        if (isOpen)
            return;

        if (lockType == LockType.Key && !Building.Current.HasKey)
        {
            Refuse("Locked. Find the key first.");
        }
        else if (lockType == LockType.Safecracker && !Crew.Has(Crew.Skill.Safecracker))
        {
            Refuse("Locked tight.\nThis needs a safecracker.");
        }
        else
        {
            if (lockType == LockType.Safecracker)
                GameManager.Instance.ShowToast(Crew.Name + " cracked the lock!");

            Open(false);
        }
    }

    private void Refuse(string message)
    {
        GameManager.Instance.ShowToast(message);

        // Stop answering for a moment, so other things nearby can be picked up.
        tag = "Untagged";
        Invoke("ListenAgain", retryDelay);
    }

    private void ListenAgain()
    {
        if (!isOpen)
            tag = ConstantStrings.BonusTimeTag;
    }

    public void Open(bool instantly)
    {
        isOpen = true;
        tag = "Untagged";
        GetComponent<Collider>().enabled = false;
        Vector3 turned = new Vector3(0f, -105f, 0f);

        if (instantly)
        {
            hinge.localEulerAngles = turned;
            return;
        }

        SoundManager.Instance.PlaySound(SoundManager.SoundType.DropOffSound);
        hinge.DOLocalRotate(turned, 1.1f).SetEase(Ease.InOutQuad);

        if (lockType == LockType.Key && Prisoner.Current != null)
            Prisoner.Current.Follow();
    }
}
