using UnityEngine;

/// <summary>
/// A piece of clothing hidden in a level. The player picks it up by standing next to it,
/// the same way as a coffee, and it is unlocked and put on straight away.
/// </summary>
public class ClothesFind : BonusTimerObj
{
    private WardrobeCatalog.Piece piece;
    private Transform icon;

    public static ClothesFind Create(WardrobeCatalog.Piece piece, Vector3 position, int floor)
    {
        GameObject obj = new GameObject("ClothesFind_" + piece.Icon);
        obj.tag = ConstantStrings.BonusTimeTag;
        obj.transform.position = position;

        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.center = new Vector3(0f, 0.5f, 0f);
        box.size = new Vector3(0.6f, 1f, 0.6f);

        GameObject iconObj = new GameObject("Icon");
        iconObj.transform.SetParent(obj.transform, false);
        iconObj.transform.localScale = Vector3.one * 0.75f;
        iconObj.AddComponent<SpriteRenderer>().sprite = WardrobeCatalog.LoadIcon(piece);

        if (Building.Current != null)
            Building.Current.AddToFloor(floor, iconObj.GetComponent<SpriteRenderer>());

        ClothesFind find = obj.AddComponent<ClothesFind>();
        find.piece = piece;
        find.icon = iconObj.transform;
        return find;
    }

    private void Update()
    {
        Camera cam = GameManager.Instance.RequestMainCamera();
        icon.localPosition = new Vector3(0f, 0.75f + Mathf.Sin(Time.time * 3f) * 0.08f, 0f);
        icon.rotation = cam.transform.rotation;
    }

    public override void OnGetTimeBonus()
    {
        DataManager.Instance.UnlockCharacterLockedClothes(piece.Category, piece.Index);
        GameManager.Instance.PlayerScript.GetComponent<PlayerItemsManager>()
            .OnChangePlayerItem(0, piece.Category, piece.Index);
        DataManager.Instance.SaveGlobalData();

        GameManager.Instance.ShowToast("New clothes!\n" + piece.Name);
        SoundManager.Instance.PlaySound(SoundManager.SoundType.CoffeeSound);
        gameObject.SetActive(false);
    }
}
