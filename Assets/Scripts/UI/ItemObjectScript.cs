using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemObjectScript : MonoBehaviour
{
    public Button ItemButton;
    [SerializeField] private Image itemImage;
    [SerializeField] private Image itemFrameImage;
    [SerializeField] private TextMeshProUGUI priceWorthText;
    [SerializeField] private GameObject hotTextObj;
    public bool IsWithAd = false;
    public bool SoldWithAd = false;

    public void InitObjectVisuals(Sprite objectSprite, string priceString, Color baseColor, bool isAd)
    {
        itemImage.sprite = objectSprite;

        priceWorthText.color = baseColor;
        itemFrameImage.color = baseColor;

        if (!isAd)
        {
            priceWorthText.text = priceString;
            hotTextObj.SetActive(false);
        }
        else
        {
            priceWorthText.text = priceString;
            hotTextObj.SetActive(true);
        }

        IsWithAd = isAd;
    }
}
