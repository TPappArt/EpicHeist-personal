using System.Collections.Generic;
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
    private TextMeshProUGUI favours;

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

        RectTransform box = ui.Panel(group, middle, new Vector2(0f, 10f), new Vector2(400f, 560f));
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

        favours = ui.Text(box, new Vector2(0.5f, 0f), new Vector2(0f, 104f), new Vector2(360f, 62f), 17f, Color.white);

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

    // What he does in return for the side jobs, or a nudge towards the first one.
    private static string DescribeFavours()
    {
        List<string> done = new List<string>();

        if (Crew.CameraRest > 0f)
            done.Add("cameras rest " + Crew.CameraRest + " s");

        if (Crew.ExtraSilence > 0f)
            done.Add("raptor walk");

        if (Crew.ExtraEscapeTime > 0f)
            done.Add("cops " + Crew.ExtraEscapeTime + " s later");

        return done.Count > 0
            ? "<color=#FFD21F>Favours:</color> " + string.Join(", ", done.ToArray())
            : "\"Do me a favour some time. Look for the stars on the map.\"";
    }

    private void Refresh()
    {
        favours.text = DescribeFavours();

        foreach (Row row in rows)
        {
            bool known = Crew.Has(row.Upgrade.Skill);
            row.Button.interactable = !known && DataManager.Instance.ReturnCurrencyData() >= row.Upgrade.Price;
            MenuUi.SetLabel(row.Button, known ? "Learned" : row.Upgrade.Price.ToString());
        }
    }
}
