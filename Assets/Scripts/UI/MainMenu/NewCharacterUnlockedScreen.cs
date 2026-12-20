using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NewCharacterUnlockedScreen : GenericPopupScript
{
    [System.Serializable]
    public class NewOutfitToUnlock
    {
        public string OutfitName;
        public Sprite OutfitSprite;
    }

    [SerializeField] private Image newCharacterImage;
    [SerializeField] private TextMeshProUGUI newCharacterText;
    [SerializeField] private NewOutfitToUnlock[] allOutfitsToUnlock;

    private int[] outfitToUnlock;

    //protected override void Start()
    //{
    //    base.Start();

    //}

    public void OnInitNewOutfit(int index)
    {
        newCharacterText.text = allOutfitsToUnlock[index].OutfitName;
        newCharacterImage.sprite = allOutfitsToUnlock[index].OutfitSprite;

        switch(index)
        {
            case 0:
                outfitToUnlock = PlayerOutfitsToUnlock.Outfit_01;
                break;
            case 1:
                outfitToUnlock = PlayerOutfitsToUnlock.Outfit_02;
                break;
            case 2:
                outfitToUnlock = PlayerOutfitsToUnlock.Outfit_03;
                break;
            case 3:
                outfitToUnlock = PlayerOutfitsToUnlock.Outfit_04;
                break;
        }

        for(int i = 0; i < outfitToUnlock.Length; ++i)
        {
            DataManager.Instance.UnlockCharacterLockedClothes(i, outfitToUnlock[i]);
            MainMenuManager.Instance.PlayerItemsManager.OnChangePlayerItem(0, i, outfitToUnlock[i]);
        }

        OpenWindow();
    }
}
