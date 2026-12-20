using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MoneyPopupManage : MonoBehaviour
{
    [SerializeField] private RectTransform[] allMoneyIcons;
    [SerializeField] private TextMeshProUGUI moneyRecivedText;

    private const int maxMoneyIconsToSpawn = 8;
    private int moneyIconsSpawnedCount = 0;
    private Coroutine countingCo;
    private Vector3 screenPos;

    private void Start()
    {
        screenPos = GameManager.Instance.RequestMainCamera().ViewportToScreenPoint(new Vector3(0.5f, 0.59f, 0f));
    }

    public void StartCounting(int value)
    {
        if (countingCo != null)
        {
            StopCoroutine(countingCo);
        }

        countingCo = StartCoroutine(StartCountingCo());

        moneyIconsSpawnedCount = 0;

        moneyRecivedText.gameObject.SetActive(false);
        moneyRecivedText.gameObject.SetActive(true);
        moneyRecivedText.text = value.ToString();
    }

    private IEnumerator StartCountingCo()
    {
        while(moneyIconsSpawnedCount < maxMoneyIconsToSpawn)
        {
            ObjectPooler.Instance.SpawnFromPool(ObjectPooler.TagType.MoneyPopupIcon, screenPos, Quaternion.identity);
            ++moneyIconsSpawnedCount;
            yield return new WaitForSeconds(0.1f);
        }

        moneyIconsSpawnedCount = 0;
        yield return null;
    }
}
