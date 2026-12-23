using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cousin Vinnie's shop in the hideout: gear that helps on jobs, things that make the garage
/// nicer, and clothes that were not found yet.
/// </summary>
public class ShopPanel
{
    private const int rowsPerPage = 5;

    private class Offer
    {
        public string Name;
        public string Text;
        public Sprite Icon;
        /// <summary>0 for things that are sold out.</summary>
        public int Price;
        public Action Take;
    }

    private class Row
    {
        public GameObject Root;
        public Image Icon;
        public TextMeshProUGUI Name, Text;
        public Button Button;
    }

    private static readonly string[] shelves = { "Gear", "Hideout", "Clothes" };

    private MainMenuManager menu;
    private Hideout hideout;
    private GameObject openButton, screen;
    private readonly Row[] rows = new Row[rowsPerPage];
    private readonly Button[] shelfButtons = new Button[shelves.Length];
    private Button moreButton, closeButton;
    private TextMeshProUGUI empty, money;
    private List<Offer> offers = new List<Offer>();
    private int shelf, page;

    public static ShopPanel Create(MainMenuManager menu, Hideout hideout, MenuUi ui)
    {
        ShopPanel panel = new ShopPanel { menu = menu, hideout = hideout };
        panel.openButton = ui.Button(ui.Group("ShopButton"), new Vector2(0.22f, 0.235f), new Vector2(0f, 56f),
            new Vector2(130f, 44f), "Shop", panel.Open).transform.parent.gameObject;
        panel.BuildScreen(ui);
        return panel;
    }

    #region Construction

    private void BuildScreen(MenuUi ui)
    {
        RectTransform group = ui.Group("ShopScreen");
        screen = group.gameObject;
        ui.Fill(group, new Color(0f, 0f, 0f, 0.55f));
        Vector2 top = new Vector2(0.5f, 1f), bottom = new Vector2(0.5f, 0f);

        RectTransform box = ui.Panel(group, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(458f, 700f));
        ui.Text(box, top, new Vector2(-40f, -36f), new Vector2(330f, 44f), 34f, MenuUi.Yellow).text = "Vinnie's Shop";
        money = ui.Text(box, new Vector2(1f, 1f), new Vector2(-80f, -36f), new Vector2(130f, 36f), 24f, Color.white);

        for (int i = 0; i < shelves.Length; ++i)
        {
            int number = i;
            shelfButtons[i] = ui.Button(box, top, new Vector2((i - 1) * 146f, -88f), new Vector2(136f, 42f), shelves[i], () => Show(number, 0));
        }

        for (int i = 0; i < rows.Length; ++i)
            rows[i] = BuildRow(ui, box, -164f - i * 92f);

        empty = ui.Text(box, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(380f, 100f), 24f, Color.white);
        empty.text = "Everything sold! Vinnie is crying. Happy tears.";

        moreButton = ui.Button(box, bottom, new Vector2(-90f, 40f), new Vector2(160f, 46f), "More", NextPage);
        closeButton = ui.Button(box, bottom, new Vector2(90f, 40f), new Vector2(160f, 46f), "Close", Close);
        screen.SetActive(false);
    }

    private static Row BuildRow(MenuUi ui, Transform box, float y)
    {
        RectTransform root = new GameObject("Row", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(box, false);
        root.anchorMin = root.anchorMax = new Vector2(0.5f, 1f);
        root.sizeDelta = new Vector2(440f, 88f);
        root.anchoredPosition = new Vector2(0f, y);
        Vector2 left = new Vector2(0f, 0.5f), right = new Vector2(1f, 0.5f);

        Row row = new Row { Root = root.gameObject };
        row.Icon = new GameObject("Icon", typeof(RectTransform)).AddComponent<Image>();
        row.Icon.raycastTarget = false;
        row.Icon.preserveAspect = true;
        row.Icon.rectTransform.SetParent(root, false);
        row.Icon.rectTransform.anchorMin = row.Icon.rectTransform.anchorMax = left;
        row.Icon.rectTransform.anchoredPosition = new Vector2(42f, 0f);
        row.Icon.rectTransform.sizeDelta = new Vector2(72f, 72f);

        row.Name = ui.Text(root, left, new Vector2(202f, 20f), new Vector2(228f, 32f), 24f, MenuUi.Yellow);
        row.Name.alignment = TextAlignmentOptions.Left;
        row.Text = ui.Text(root, left, new Vector2(202f, -17f), new Vector2(228f, 44f), 17f, Color.white);
        row.Text.alignment = TextAlignmentOptions.TopLeft;
        row.Button = ui.Button(root, right, new Vector2(-58f, 0f), new Vector2(108f, 46f), "0", () => { });
        return row;
    }

    #endregion

    public void ShowButton(bool visible)
    {
        openButton.SetActive(visible);
    }

    private void Open()
    {
        screen.transform.SetAsLastSibling();
        screen.SetActive(true);
        Show(shelf, 0);
    }

    private void Close()
    {
        screen.SetActive(false);
    }

    private void NextPage()
    {
        Show(shelf, (page + 1) * rowsPerPage < offers.Count ? page + 1 : 0);
    }

    private void Show(int newShelf, int newPage)
    {
        shelf = newShelf;
        offers = shelf == 0 ? GearOffers() : shelf == 1 ? DecorOffers() : ClothesOffers();
        page = Mathf.Clamp(newPage, 0, Mathf.Max(0, (offers.Count - 1) / rowsPerPage));

        int cash = DataManager.Instance.ReturnCurrencyData();
        money.text = ConstantStrings.MoneyIconString + " " + cash;
        empty.gameObject.SetActive(offers.Count == 0);
        moreButton.gameObject.SetActive(offers.Count > rowsPerPage);
        ((RectTransform)closeButton.transform).anchoredPosition = new Vector2(offers.Count > rowsPerPage ? 90f : 0f, 40f);

        for (int i = 0; i < shelfButtons.Length; ++i)
            shelfButtons[i].interactable = i != shelf;

        for (int i = 0; i < rows.Length; ++i)
        {
            int number = page * rowsPerPage + i;
            rows[i].Root.SetActive(number < offers.Count);

            if (number < offers.Count)
                Fill(rows[i], offers[number], cash);
        }
    }

    private void Fill(Row row, Offer offer, int cash)
    {
        row.Icon.sprite = offer.Icon;
        row.Name.text = offer.Name;
        row.Text.text = offer.Text;
        row.Button.interactable = offer.Price > 0 && cash >= offer.Price;
        row.Button.onClick.RemoveAllListeners();
        row.Button.onClick.AddListener(() => Buy(offer));
        MenuUi.SetLabel(row.Button, offer.Price > 0 ? offer.Price.ToString() : "Yours");
    }

    private void Buy(Offer offer)
    {
        if (offer.Price == 0 || !menu.TryPay(offer.Price))
            return;

        offer.Take();
        DataManager.Instance.SaveGlobalData();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.WinSound);
        Show(shelf, page);
    }

    #region What is for sale

    private static Sprite Icon(string name)
    {
        Sprite icon = Resources.Load<Sprite>("ShopIcons/" + name);
        return icon != null ? icon : Resources.Load<Sprite>("LootIcons/" + name);
    }

    private static List<Offer> GearOffers()
    {
        List<Offer> list = new List<Offer>();

        for (int i = 0; i < Gear.All.Length; ++i)
        {
            int item = i;
            Gear.Item gear = Gear.All[i];
            int level = Gear.LevelOf(i);

            list.Add(new Offer
            {
                Name = gear.Name + (level > 0 ? " " + (Gear.IsComplete(i) ? level : level + 1) : ""),
                Text = gear.Text,
                Icon = Icon(gear.Icon),
                Price = Gear.IsComplete(i) ? 0 : gear.Prices[level],
                Take = () => Gear.Add(item)
            });
        }

        return list;
    }

    private List<Offer> DecorOffers()
    {
        List<Offer> list = new List<Offer>();

        for (int i = 0; i < Decor.All.Length; ++i)
        {
            int item = i;

            if (Decor.Has(i))
                continue;

            list.Add(new Offer
            {
                Name = Decor.All[i].Name,
                Text = Decor.All[i].Text,
                Icon = Icon(Decor.All[i].Model),
                Price = Decor.All[i].Price,
                Take = () =>
                {
                    Decor.Add(item);
                    hideout.PlaceDecor(item);
                }
            });
        }

        return list;
    }

    private List<Offer> ClothesOffers()
    {
        List<Offer> list = new List<Offer>();

        foreach (WardrobeCatalog.Piece found in WardrobeCatalog.All)
        {
            WardrobeCatalog.Piece piece = found;

            if (WardrobeCatalog.IsFound(piece))
                continue;

            list.Add(new Offer
            {
                Name = piece.Name,
                Text = "Or find it on a job.",
                Icon = WardrobeCatalog.LoadIcon(piece),
                Price = WardrobeCatalog.PriceOf(piece),
                Take = () =>
                {
                    DataManager.Instance.UnlockCharacterLockedClothes(piece.Category, piece.Index);
                    menu.PlayerItemsManager.OnChangePlayerItem(0, piece.Category, piece.Index);
                }
            });
        }

        list.Sort((a, b) => a.Price - b.Price);
        return list;
    }

    #endregion
}
