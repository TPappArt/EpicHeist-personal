using System;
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
