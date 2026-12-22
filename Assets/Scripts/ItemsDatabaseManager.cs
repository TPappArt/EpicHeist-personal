using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsDatabaseManager : MonoBehaviour
{
    public static ItemsDatabaseManager Instance { get; private set; }

    [SerializeField] private ValuableItemInfo[] allItemsData;
    private Dictionary<int, ValuableItemInfo> itemDataDict = new Dictionary<int, ValuableItemInfo>();

    private void Awake()
    {
        Instance = this;

        //Populate dictionary
        for (int i = 0; i < allItemsData.Length; ++i)
        {
            int index = i;

            itemDataDict.Add(index, allItemsData[index]);
        }
    }

    public int ReturnItemWorth(int index)
    {
        return LootCatalog.Has(index) ? LootCatalog.Get(index).Worth : itemDataDict[index].ItemWorth;
    }

    public Sprite ReturnItemSpr(int index)
    {
        return LootCatalog.Has(index) ? LootCatalog.LoadIcon(index) : itemDataDict[index].ItemImageSprite;
    }
}
