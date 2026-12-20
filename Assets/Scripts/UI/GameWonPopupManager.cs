using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameWonPopupManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup itemsListCanvasGroup;
    [SerializeField] private RectTransform itemListViewport;
    [SerializeField] private TextMeshProUGUI itemListTitleText;
    [SerializeField] private Button onSellItemsButton;
    [SerializeField] private Button onSellItemsWithAdButton;
    [SerializeField] private TextMeshProUGUI currencyCountOnSellText;
    [SerializeField] private TextMeshProUGUI currencyCountOnSellWithAdText;
    [SerializeField] private Color adColor;
    [SerializeField] private ItemObjectScript[] allItemObjects;

    public List<int> AllLootedItemsIndex = new List<int>();
    private CanvasGroup canvasGroup;
    private int currencyCountOnSell = 0;
    private int currencyCountOnSellWithAd = 0;
    private int lootedItemsCounter;

    private const string currencyIconString = ConstantStrings.MoneyIconString + " ";
    private const string adIconString = ConstantStrings.AdIconString + " ";

    private int listRowsCount = 0;
    private int objectCounterForRows = 0;

    private int vanUpLevel;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        for(int i = 0; i < allItemObjects.Length; ++i)
        {
            int index = i;

            allItemObjects[index].ItemButton.onClick.AddListener(() => {

                SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
                OnSellItem(index);

            });
        }

        onSellItemsButton.onClick.AddListener(() => {

            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            OnSellButton();

        });

        onSellItemsWithAdButton.onClick.AddListener(() => {

            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
            OnSellWithAdButton();

        });
    }

    private void Start()
    {
        vanUpLevel = DataManager.Instance.RequestVanLevelUpgradeIndex();
    }

    public void OnInitLootedItems(bool gameWon)
    {
        lootedItemsCounter = 0;

        for (int i = 0; i < allItemObjects.Length; ++i)
        {
            if(i >= AllLootedItemsIndex.Count)
            {
                allItemObjects[i].gameObject.SetActive(false);
                continue;
            }
            else
            {
                allItemObjects[i].gameObject.SetActive(true);
            }

            int relativeWorth = ItemsDatabaseManager.Instance.ReturnItemWorth(AllLootedItemsIndex[i]);
            int itemWorthValue = relativeWorth + (relativeWorth / 2 + 7) * vanUpLevel;

            if (ReturnItemIndexWithAd() == -1 || !gameWon)
            {
                string itemPriceString = currencyIconString + itemWorthValue.ToString();

                allItemObjects[i].InitObjectVisuals(
                ItemsDatabaseManager.Instance.ReturnItemSpr(AllLootedItemsIndex[i]),
                itemPriceString,
                Color.white,
                false);
            }
            else
            {
                string itemPriceString = adIconString + (itemWorthValue * 3).ToString();

                allItemObjects[i].InitObjectVisuals(
                ItemsDatabaseManager.Instance.ReturnItemSpr(AllLootedItemsIndex[i]),
                itemPriceString,
                adColor,
                true);
            }

            ++lootedItemsCounter;
            currencyCountOnSell += itemWorthValue;
        }

        UpdateSellingOffers(0);

        OnResizeList(true);

        if(gameWon)
        {
            canvasGroup.alpha = 1;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;

            itemListTitleText.text = ConstantStrings.SellLootString;
            itemListTitleText.color = adColor;

            for (int i = 0; i < allItemObjects.Length; ++i)
            {
                int index = i;
                allItemObjects[index].ItemButton.interactable = true;
            }
        }
        else
        {
            itemListTitleText.text = ConstantStrings.ItemsLostString;
            itemListTitleText.color = Color.red;

            for (int i = 0; i < allItemObjects.Length; ++i)
            {
                int index = i;
                allItemObjects[index].ItemButton.interactable = false;
            }
        }
    }

    private void OnResizeList(bool isInit)
    {
        objectCounterForRows = 0;
        listRowsCount = 0;

        for (int i = 0; i < lootedItemsCounter; ++i)
        {
            ++objectCounterForRows;

            if (objectCounterForRows == 1)
            {
                ++listRowsCount;
            }

            if (objectCounterForRows == 3)
            {
                objectCounterForRows = 0;
            }
        }

        listRowsCount -= 3;

        if (listRowsCount < 0)
            return;

        itemListViewport.sizeDelta = new Vector2(itemListViewport.sizeDelta.x, 400f + (150f * listRowsCount));

        if(isInit)
            itemListViewport.anchoredPosition = new Vector2(itemListViewport.anchoredPosition.x, -73f * listRowsCount);
    }

    private void OnSellItem(int index)
    {
        int itemWorthValue = 0;
        int relativeWorth = ItemsDatabaseManager.Instance.ReturnItemWorth(AllLootedItemsIndex[index]);

        if (!allItemObjects[index].IsWithAd)
        {
            allItemObjects[index].gameObject.SetActive(false);

            if (allItemObjects[index].SoldWithAd)
            {
                itemWorthValue = (relativeWorth + (relativeWorth / 2 + 7) * vanUpLevel) * 3;
                Debug.LogError("Sold with ad");
            }
            else
            {
                itemWorthValue = (relativeWorth + (relativeWorth / 2 + 7) * vanUpLevel);
            }

            UpdateSellingOffers(-itemWorthValue);
            GameManager.Instance.UpdateCurrency(itemWorthValue, false);
            
            --lootedItemsCounter;

            OnResizeList(false);

            if (lootedItemsCounter <= 0)
                GameManager.Instance.GoToMainMenu();
        }
        else
        {
            //When we sell with ad, after the ad, we want to make the item as it was normal and add the hot item value to sell all currency
            itemWorthValue = (relativeWorth + (relativeWorth / 2 + 7) * vanUpLevel) * 3;

            UpdateSellingOffers(itemWorthValue);

            //itemWorthValue /= 3;

            allItemObjects[index].SoldWithAd = true;

            string itemPriceString = currencyIconString + itemWorthValue.ToString();

            allItemObjects[index].InitObjectVisuals(
               ItemsDatabaseManager.Instance.ReturnItemSpr(AllLootedItemsIndex[index]),
               itemPriceString,
               Color.white,
               false);
        }
    }

    private void UpdateSellingOffers(int value)
    {
        currencyCountOnSell += value;
        currencyCountOnSellWithAd = currencyCountOnSell + ((currencyCountOnSell * 20) / 100); // %20 percent ad

        currencyCountOnSellText.text = currencyIconString + currencyCountOnSell.ToString();
        currencyCountOnSellWithAdText.text = currencyIconString + currencyCountOnSellWithAd.ToString();
    }

    private void OnSellButton()
    {
        DataManager.Instance.UpdateCurrency(currencyCountOnSell);
        GameManager.Instance.GoToMainMenu();
    }

    private void OnSellWithAdButton()
    {
        DataManager.Instance.UpdateCurrency(currencyCountOnSellWithAd);
        GameManager.Instance.GoToMainMenu();
    }

    private int ReturnItemIndexWithAd()
    {
        if(lootedItemsCounter <= 4)
        {
            if (lootedItemsCounter >= 3)
                return lootedItemsCounter;
        }
        else
        {
            if (lootedItemsCounter == 7)
                return lootedItemsCounter;

            if(lootedItemsCounter > 8)
            {
                if (lootedItemsCounter % 3 == 0)
                {
                    return lootedItemsCounter;
                }
            }
        }

        return -1;
    }
}
