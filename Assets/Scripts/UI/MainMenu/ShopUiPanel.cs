using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.U2D;

public class ShopUiPanel : MonoBehaviour
{
    [System.Serializable]
    private struct AllShopIcons
    {
        [SerializeField] private string categoryName;
        public SpriteAtlas AllShopCategoryIconsAtlas;
        public SpriteAtlas[] AllShopIconsAtlases;
    }

    [SerializeField] private Button closeButton;
    [SerializeField] private CanvasGroup windowCanvasGroup;
    [SerializeField] private AllShopIcons[] allShopIconsManagement;
    [SerializeField] private Button[] shopCategoryButtons;
    [SerializeField] private Image[] shopCategoryImages;
    [SerializeField] private Button[] itemButtons;
    [SerializeField] private Image[] itemImages;
    [SerializeField] private Sprite questionMarkSprite;
    [SerializeField] private Sprite selectedIconSprite;
    [SerializeField] private Sprite notSelectedIconSprite;

    private int shopSelectedIndex = 0;
    private Sprite[] itemSpritesFromAtlas;
    private int lastCategorySelectedIndex = 0;
    private int lastItemSelectedIndex = 0;

    private void Awake()
    {
        AddItemButtons();

        closeButton.onClick.AddListener(() => {
            ToggleWindow(false);
            SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
        });

        for (int i = 0; i < shopCategoryButtons.Length; ++i)
        {
            int index = i;
            shopCategoryButtons[i].onClick.AddListener(() => { 
                OnShopCategoryButton(index);
            });
        }

        for (int i = 0; i < itemButtons.Length; ++i)
        {
            int index = i;
            itemButtons[i].onClick.AddListener(() => {
                OnChangeItem(index);
            });
        }

        lastCategorySelectedIndex = -1;
        lastItemSelectedIndex = -1;
    }

    // The scene has 12 buttons. The clothes found in levels need more.
    private void AddItemButtons()
    {
        int first = itemButtons.Length;
        int total = Enumerable.Range(0, shopCategoryButtons.Length).Max(category => ItemCount(category));

        System.Array.Resize(ref itemButtons, Mathf.Max(first, total));
        System.Array.Resize(ref itemImages, itemButtons.Length);

        for (int i = first; i < itemButtons.Length; ++i)
        {
            itemButtons[i] = Instantiate(itemButtons[0], itemButtons[0].transform.parent);
            itemButtons[i].name = "ClothButton (" + i + ")";
            itemImages[i] = itemButtons[i].transform.GetChild(0).GetComponent<Image>();
        }
    }

    private int ItemCount(int category)
    {
        return allShopIconsManagement[0].AllShopIconsAtlases[category].spriteCount + WardrobeCatalog.InCategory(category).Count;
    }

    // The layout of the list is switched off in the scene, so the rows are placed here.
    private void ArrangeItemButtons(int count)
    {
        const int columns = 4;
        const float step = 92f, margin = 10f;

        RectTransform content = (RectTransform)itemButtons[0].transform.parent;
        RectTransform window = (RectTransform)content.parent;
        int rows = Mathf.CeilToInt(count / (float)columns);
        float height = Mathf.Max(window.rect.height, rows * step + 2f * margin);

        content.sizeDelta = new Vector2(content.sizeDelta.x, height);
        content.anchoredPosition = new Vector2(content.anchoredPosition.x, (window.rect.height - height) / 2f);

        for (int i = 0; i < itemButtons.Length; ++i)
        {
            RectTransform button = (RectTransform)itemButtons[i].transform;
            button.anchorMin = button.anchorMax = new Vector2(0.5f, 1f);
            button.pivot = new Vector2(0.5f, 0.5f);
            button.anchoredPosition = new Vector2(
                (i % columns - (columns - 1) / 2f) * step, -margin - (i / columns + 0.5f) * step);
        }
    }

    public void OpenShop(int shopIndex)
    {
        ToggleWindow(true);

        shopSelectedIndex = shopIndex;

        InitCategoryButtons();

        OnShopCategoryButton(0);
    }

    private void InitCategoryButtons()
    {
        itemSpritesFromAtlas = new Sprite[allShopIconsManagement[shopSelectedIndex].
            AllShopCategoryIconsAtlas.
            spriteCount];

        allShopIconsManagement[shopSelectedIndex].
            AllShopCategoryIconsAtlas.
            GetSprites(itemSpritesFromAtlas);

        itemSpritesFromAtlas = itemSpritesFromAtlas.OrderBy(sprite => sprite.name).ToArray();

        for (int i = 0; i < shopCategoryButtons.Length; ++i)
        {
            if (i >= itemSpritesFromAtlas.Length)
            {
                shopCategoryButtons[i].gameObject.SetActive(false);
            }
            else
            {
                shopCategoryButtons[i].gameObject.SetActive(true);
                shopCategoryImages[i].sprite = itemSpritesFromAtlas[i];
            }
        }
    }

    private void OnShopCategoryButton(int index)
    {
        //if (lastCategorySelectedIndex == index)
        //    return;

        RemoveSelectedCategoryAndItemButton();

        shopCategoryButtons[index].GetComponent<Image>().sprite = selectedIconSprite;

        lastCategorySelectedIndex = index;

        InitItemButtons(index);

        LoadSelectedItem();

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private void InitItemButtons(int categoryIndex)
    {
        //shopCategoryIndexSelected = categoryIndex;

        itemSpritesFromAtlas = new Sprite[allShopIconsManagement[shopSelectedIndex].
            AllShopIconsAtlases[categoryIndex].
            spriteCount];

        allShopIconsManagement[shopSelectedIndex].
            AllShopIconsAtlases[categoryIndex].
            GetSprites(itemSpritesFromAtlas);

        itemSpritesFromAtlas = itemSpritesFromAtlas.OrderBy(sprite => sprite.name).ToArray();

        // Clothes found in levels come after the original ones.
        if (shopSelectedIndex == 0)
        {
            itemSpritesFromAtlas = itemSpritesFromAtlas
                .Concat(WardrobeCatalog.InCategory(categoryIndex).Select(piece => WardrobeCatalog.LoadIcon(piece)))
                .ToArray();
        }

        ArrangeItemButtons(itemSpritesFromAtlas.Length);

        for (int i = 0; i < itemImages.Length; ++i)
        {
            // A question mark means there is something to find, so drop the slots with nothing in them.
            itemButtons[i].gameObject.SetActive(shopSelectedIndex != 0 || i < itemSpritesFromAtlas.Length);

            if (i > itemSpritesFromAtlas.Length - 1)
            {
                itemImages[i].sprite = questionMarkSprite;
                itemButtons[i].interactable = false;
            }
            else
            {
                if(shopSelectedIndex == 0)
                {
                    //itemImages[i].sprite = itemSpritesFromAtlas[i];
                    //itemButtons[i].interactable = true;

                    if (DataManager.Instance.ReturnCharacterLockedStateClothes(categoryIndex, i) == 1)
                    {
                        itemImages[i].sprite = itemSpritesFromAtlas[i];
                        itemButtons[i].interactable = true;
                    }
                    else
                    {
                        itemImages[i].sprite = questionMarkSprite;
                        itemButtons[i].interactable = false;
                    }
                }
                //else
                //{
                //    if(DataManager.Instance.ReturnGunLockState(i) == 1)
                //    {
                //        itemImages[i].sprite = itemSpritesFromAtlas[i];
                //        itemButtons[i].interactable = true;
                //    }
                //    else
                //    {
                //        itemImages[i].sprite = questionMarkSprite;
                //        itemButtons[i].interactable = false;
                //    }
                //}
            }
        }
    }

    private void LoadSelectedItem()
    {
        lastItemSelectedIndex = DataManager.Instance.ReturnPlayerDataIndexOfItems(shopSelectedIndex, lastCategorySelectedIndex);
        itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = selectedIconSprite;
    }

    private void OnChangeItem(int index)
    {
        if (lastItemSelectedIndex == index)
            return;

        //Remove selected button from the last item
        if (lastItemSelectedIndex > -1)
            itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;

        itemButtons[index].GetComponent<Image>().sprite = selectedIconSprite;
        lastItemSelectedIndex = index;

        MainMenuManager.Instance.PlayerItemsManager.OnChangePlayerItem(shopSelectedIndex, lastCategorySelectedIndex, index);

        SoundManager.Instance.PlaySound(SoundManager.SoundType.ClickSound);
    }

    private void RemoveSelectedCategoryAndItemButton()
    {
        //Remove selected button from the item from other category
        if (lastItemSelectedIndex > -1)
        {
            itemButtons[lastItemSelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;
            lastItemSelectedIndex = -1;
        }

        //Remove selected button from other category
        if (lastCategorySelectedIndex > -1)
        {
            shopCategoryButtons[lastCategorySelectedIndex].GetComponent<Image>().sprite = notSelectedIconSprite;
            lastCategorySelectedIndex = -1;
        }
    }

    private void ToggleWindow(bool active)
    {
        windowCanvasGroup.alpha = active ? 1f : 0f;
        windowCanvasGroup.blocksRaycasts = active;
        windowCanvasGroup.interactable = active;

        MainMenuManager.Instance.OnChangeClothesCamera(active);
    }
}
