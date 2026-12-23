using UnityEngine;

/// <summary>Dresses copies of the game's characters up as somebody else.</summary>
public static class Costume
{
    private static readonly string[] clothesPrefixes = { "hat_", "glasses_", "face_", "suit_", "pants_", "shoes_" };

    // Middle of the head bone on the player, in the pose the cap was modelled on.
    private static readonly Vector3 headBone = new Vector3(-0.005f, 1.39f, -0.019f);

    /// <summary>Turns a sleepwalker into a night guard, a gangster or a worker, with something on the head.</summary>
    public static void MakeGuard(Transform guard, GuardLook look)
    {
        if (look == GuardLook.Old)
            return;

        Color32 clothes = look == GuardLook.Uniform ? new Color32(44, 62, 102, 255)
            : look == GuardLook.Gang ? new Color32(66, 38, 66, 255) : new Color32(240, 128, 44, 255);
        string headgear = look == GuardLook.Uniform ? "guard_cap" : look == GuardLook.Gang ? "gang_hat" : "hard_hat";

        Material uniform = ModelLibrary.Paint(clothes);
        Material belt = ModelLibrary.Paint(new Color32(38, 42, 51, 255));

        Recolor(guard.Find("SandmanRobe"), uniform, belt);
        Recolor(guard.Find("SandmanShoes"), belt, belt);

        Transform hat = guard.Find("Sandman_Hat");

        if (hat != null)
            hat.gameObject.SetActive(false);

        Transform head = ModelLibrary.FindDeep(guard, "mixamorig:Head");

        if (head == null)
            return;

        // The head bone lies on its back: its z axis points to the top of the head.
        Quaternion upright = Quaternion.Euler(90f, 0f, 0f);
        const float size = 1.12f;

        Transform cap = ModelLibrary.Prop(headgear, head).transform;
        cap.localRotation = upright;
        cap.localScale = Vector3.one * size;
        cap.localPosition = upright * -headBone * size;
    }

    private static void Recolor(Transform part, Material first, Material other)
    {
        if (part == null)
            return;

        Renderer renderer = part.GetComponent<Renderer>();
        Material[] materials = renderer.sharedMaterials;

        for (int i = 0; i < materials.Length; ++i)
            materials[i] = i == 0 ? first : other;

        renderer.sharedMaterials = materials;
    }

    /// <summary>Makes a copy of the player's body, dressed in the orange prison suit.</summary>
    public static Transform CreatePrisoner(Transform playerBody, Transform parent)
    {
        Transform body = Object.Instantiate(playerBody.gameObject, parent).transform;
        body.name = "Prisoner_GFX";

        foreach (Transform part in body)
        {
            string name = part.name.ToLowerInvariant();

            if (System.Array.Exists(clothesPrefixes, prefix => name.StartsWith(prefix)))
                part.gameObject.SetActive(part.name == "Suit_05" || part.name == "Pants_05" || part.name == "Shoes_02");
            else if (part.name == "Beard1")
                part.gameObject.SetActive(true);
        }

        return body;
    }
}
