using UnityEngine;

/// <summary>
/// Stairs between two floors. Walking into them at either end takes the player, and
/// whatever is being carried or dragged, to the other end.
/// </summary>
public class Stairs : MonoBehaviour
{
    private const float length = 3f, width = 1.2f;

    // Far enough out that an item carried in front of the player does not get in the way.
    private const float reach = 1f;

    private bool goesUp;
    private Vector3 bottom, top;

    /// <summary>The stairs climb towards -z from the given spot on the floor.</summary>
    public static void Create(Vector3 position, Transform storey)
    {
        GameObject model = ModelLibrary.Prop("stairs", storey);
        model.transform.localPosition = position;

        // The steps themselves are out of bounds; the triggers do the climbing.
        BoxCollider body = model.AddComponent<BoxCollider>();
        body.center = new Vector3(0f, Building.StoreyHeight / 2f - 0.05f, -length / 2f - 0.05f);
        body.size = new Vector3(width, Building.StoreyHeight - 0.1f, length - 0.1f);

        Vector3 bottom = position + new Vector3(0f, 0f, 0.55f);
        Vector3 top = position + new Vector3(0f, Building.StoreyHeight, -length - 0.6f);

        AddEnd(model.transform, new Vector3(0f, 0.5f, -0.1f + reach / 2f), true, bottom, top);
        AddEnd(model.transform, new Vector3(0f, Building.StoreyHeight + 0.5f, -length + 0.2f - reach / 2f), false, bottom, top);

        // Keeps people upstairs from falling down the hole.
        BoxCollider edge = model.AddComponent<BoxCollider>();
        edge.center = new Vector3(0f, Building.StoreyHeight + 0.5f, -length + 0.15f);
        edge.size = new Vector3(width + 0.2f, 1f, 0.1f);
    }

    private static void AddEnd(Transform parent, Vector3 center, bool goesUp, Vector3 bottom, Vector3 top)
    {
        GameObject obj = new GameObject(goesUp ? "WayUp" : "WayDown");
        obj.transform.SetParent(parent, false);
        obj.transform.localPosition = center;

        BoxCollider box = obj.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(width - 0.2f, 1f, reach);

        Stairs stairs = obj.AddComponent<Stairs>();
        stairs.goesUp = goesUp;
        stairs.bottom = bottom;
        stairs.top = top;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag(ConstantStrings.PlayerTag))
            return;

        PlayerController player = GameManager.Instance.PlayerScript;
        float towardsStairs = player.WalkDirection.z * (goesUp ? -1f : 1f);

        if (towardsStairs < 0.5f)
            return;

        if (goesUp)
            player.Climb(bottom, top);
        else
            player.Climb(top, bottom);
    }
}
