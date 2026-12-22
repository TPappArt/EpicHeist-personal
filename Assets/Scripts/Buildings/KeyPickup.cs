using UnityEngine;

/// <summary>The key to the cell.</summary>
public class KeyPickup : BonusTimerObj
{
    private Transform model;

    public static void Create(Vector3 position, Transform storey)
    {
        GameObject obj = new GameObject("Key");
        obj.transform.SetParent(storey, false);
        obj.transform.localPosition = position;
        obj.tag = ConstantStrings.BonusTimeTag;

        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, 0.5f, 0f);
        box.size = new Vector3(0.6f, 1f, 0.6f);

        KeyPickup key = obj.AddComponent<KeyPickup>();
        key.model = ModelLibrary.Prop("key", obj.transform).transform;
        key.model.localScale = Vector3.one * 1.8f;
    }

    private void Update()
    {
        model.localPosition = new Vector3(0f, 0.55f + Mathf.Sin(Time.time * 3f) * 0.08f, 0f);
        model.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    public override void OnGetTimeBonus()
    {
        Building.Current.PickUpKey();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.CoffeeSound);
        gameObject.SetActive(false);
    }
}
