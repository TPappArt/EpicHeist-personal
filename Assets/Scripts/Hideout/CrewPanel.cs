using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Where the freed prisoner is upgraded. Every upgrade teaches him one skill.</summary>
public class CrewPanel
{
    private class Row
    {
        public Crew.Upgrade Upgrade;
        public Button Button;
    }

    private MainMenuManager menu;
    private GameObject openButton;
    private GameObject screen;
    private Row[] rows;

    public static CrewPanel Create(MainMenuManager menu, MenuUi ui)
    {
        CrewPanel panel = new CrewPanel { menu = menu };
        panel.openButton = ui.Button(ui.Group("CrewButton"), new Vector2(0.22f, 0.235f), Vector2.zero,
            new Vector2(130f, 44f), Crew.Name, panel.Open).transform.parent.gameObject;
        panel.BuildScreen(ui);
        return panel;
    }

    private void BuildScreen(MenuUi ui)
    {
        RectTransform group = ui.Group("CrewScreen");
        screen = group.gameObject;
        ui.Fill(group, new Color(0f, 0f, 0f, 0.55f));
        Vector2 middle = new Vector2(0.5f, 0.5f), top = new Vector2(0.5f, 1f);

        RectTransform box = ui.Panel(group, middle, new Vector2(0f, 10f), new Vector2(400f, 500f));
        ui.Text(box, top, new Vector2(0f, -36f), new Vector2(360f, 44f), 34f, MenuUi.Yellow).text = Crew.Name + " Finnegan";
        ui.Text(box, top, new Vector2(0f, -72f), new Vector2(360f, 28f), 18f, Color.white).text = "\"You got me out. Now teach me a trick or two.\"";

        rows = new Row[Crew.Upgrades.Length];

        for (int i = 0; i < rows.Length; ++i)
        {
            Crew.Upgrade upgrade = Crew.Upgrades[i];
            float y = -138f - i * 112f;

            TextMeshProUGUI title = ui.Text(box, top, new Vector2(-62f, y + 26f), new Vector2(236f, 32f), 26f, MenuUi.Yellow);
            title.text = upgrade.Title;
            title.alignment = TextAlignmentOptions.Left;

            TextMeshProUGUI text = ui.Text(box, top, new Vector2(-62f, y - 20f), new Vector2(236f, 58f), 17f, Color.white);
            text.text = upgrade.Text;
            text.alignment = TextAlignmentOptions.TopLeft;

            Button button = ui.Button(box, top, new Vector2(125f, y), new Vector2(112f, 48f), upgrade.Price.ToString(), () => Buy(upgrade));
            rows[i] = new Row { Upgrade = upgrade, Button = button };
        }

        ui.Button(box, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(160f, 46f), "Close", Close);
        screen.SetActive(false);
    }

    public void ShowButton(bool visible)
    {
        openButton.SetActive(visible);
    }

    public void Open()
    {
        screen.transform.SetAsLastSibling();
        screen.SetActive(true);
        Refresh();
    }

    private void Close()
    {
        screen.SetActive(false);
    }

    private void Buy(Crew.Upgrade upgrade)
    {
        if (Crew.Has(upgrade.Skill) || !menu.TryPay(upgrade.Price))
            return;

        Crew.Teach(upgrade.Skill);
        DataManager.Instance.SaveGlobalData();
        SoundManager.Instance.PlaySound(SoundManager.SoundType.WinSound);
        Refresh();
    }

    private void Refresh()
    {
        foreach (Row row in rows)
        {
            bool known = Crew.Has(row.Upgrade.Skill);
            row.Button.interactable = !known && DataManager.Instance.ReturnCurrencyData() >= row.Upgrade.Price;
            MenuUi.SetLabel(row.Button, known ? "Learned" : row.Upgrade.Price.ToString());
        }
    }
}
