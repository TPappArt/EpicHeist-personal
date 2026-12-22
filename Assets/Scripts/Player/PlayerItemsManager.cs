using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class PlayerItemsManager : MonoBehaviour
{
    [Serializable]
    private class HumanClothesClass
    {
        [SerializeField] private string clothTypeName;
        public GameObject[] allClothesObj;
    }

    [SerializeField] private HumanClothesClass[] allClothes;

    private void Awake()
    {
        for (int i = 0; i < allClothes.Length; ++i)
            AddFoundClothes(i);
    }

    // Adds the clothes found in levels: models of their own, or original meshes in new colours.
    private void AddFoundClothes(int category)
    {
        List<GameObject> clothes = new List<GameObject>(allClothes[category].allClothesObj);

        foreach (WardrobeCatalog.Piece piece in WardrobeCatalog.InCategory(category))
        {
            if (piece.HasOwnModel)
            {
                GameObject model = ModelLibrary.Clothing(piece.Icon, clothes[0].transform.parent);
                model.SetActive(false);
                clothes.Add(model);
                continue;
            }

            GameObject original = clothes[piece.BaseIndex];
            GameObject copy = Instantiate(original, original.transform.parent);
            copy.name = piece.Icon;
            copy.SetActive(false);

            Renderer copyRenderer = copy.GetComponent<Renderer>();
            Material[] materials = copyRenderer.sharedMaterials;

            for (int i = 0; i < materials.Length; ++i)
            {
                Color color;

                if (piece.Colors.TryGetValue(materials[i].name, out color))
                {
                    materials[i] = new Material(materials[i]);
                    materials[i].SetColor("_BaseColor", color);
                }
            }

            copyRenderer.sharedMaterials = materials;
            clothes.Add(copy);
        }

        allClothes[category].allClothesObj = clothes.ToArray();
    }

    private void Start()
    {
        for (int i = 0; i < allClothes.Length; ++i)
        {
            OnChangeClothes(i, DataManager.Instance.ReturnPlayerDataIndexOfItems(0, i));
        }
    }

    public void OnChangePlayerItem(int itemTypeIndex, int categoryType, int itemIndex)
    {
        switch(itemTypeIndex)
        {
            case 0:
                OnChangeClothes(categoryType, itemIndex);
                break;
            case 1:
                //Add other types if needed
                break;
        }
    }

    private void OnChangeClothes(int typeIndex, int itemIndex)
    {
        for (int i = 0; i < allClothes[typeIndex].allClothesObj.Length; ++i)
        {
            allClothes[typeIndex].allClothesObj[i].SetActive(false);
        }

        allClothes[typeIndex].allClothesObj[itemIndex].SetActive(true);

        DataManager.Instance.UpdatePlayerDataOfItems(0, typeIndex, itemIndex);
    }
}
