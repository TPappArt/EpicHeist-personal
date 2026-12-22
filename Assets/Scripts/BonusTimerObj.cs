using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusTimerObj : MonoBehaviour
{
    [SerializeField] private float bonusTimeValue = 10f;

    public virtual void OnGetTimeBonus()
    {
        GameManager.Instance.OnBonusTime(bonusTimeValue);
        IntroLevelManager.Instance.OnCoffeHint();
        gameObject.SetActive(false);
    }
}
