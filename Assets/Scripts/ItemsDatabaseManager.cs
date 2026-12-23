using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsDatabaseManager : MonoBehaviour
{
    public static ItemsDatabaseManager Instance { get; private set; }

    [SerializeField] private ValuableItemInfo[] allItemsData;

    // The painting of the first job pays for the two upgrades of the tutorial. After that it
    // costs what a painting costs, or the first house would be the best job in town.
    private const int firstPainting = 31, paintingWorth = 320;
    private bool isTutorial;

    private Dictionary<int, ValuableItemInfo> itemDataDict = new Dictionary<int, ValuableItemInfo>();

    private void Awake()
    {
        Instance = this;
        isTutorial = DataManager.Instance.CurrentGlobalData.PlayedGameplayTutorial == 0;

        //Populate dictionary
        for (int i = 0; i < allItemsData.Length; ++i)
        {
            int index = i;

            itemDataDict.Add(index, allItemsData[index]);
        }
    }

    public int ReturnItemWorth(int index)
    {
        if (index == firstPainting && !isTutorial)
            return paintingWorth;

        return LootCatalog.Has(index) ? LootCatalog.Get(index).Worth : itemDataDict[index].ItemWorth;
    }

    public Sprite ReturnItemSpr(int index)
    {
        return LootCatalog.Has(index) ? LootCatalog.LoadIcon(index) : itemDataDict[index].ItemImageSprite;
    }
}
