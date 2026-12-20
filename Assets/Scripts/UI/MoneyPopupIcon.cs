using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MoneyPopupIcon : MonoBehaviour, IPooledObject
{
    [SerializeField] private DOTweenAnimation scaleAnim;

    private Sequence spreadSeq;
    private Vector3 randomPosValue;
    private Vector3 positionOnFinish;

    private System.Action storedMoneyIconEvent;

    private void Start()
    {
        positionOnFinish = GameManager.Instance.ReturnMoneyIndicatorPos();
        storedMoneyIconEvent += GameManager.Instance.PlayMoneyIconAnim;
    }

    public void OnObjectSpawn()
    {
        randomPosValue.x = Random.Range(-Screen.width/10f, Screen.width / 10f);
        randomPosValue.y = Random.Range(0, Screen.height / 10f);

        //Debug.LogError(randomPosValue);

        scaleAnim.DOPlay();

        spreadSeq?.Kill();
        spreadSeq = DOTween.Sequence();
        spreadSeq.SetUpdate(true);
        spreadSeq.SetRelative(true);
        spreadSeq.SetDelay(0f);
        spreadSeq.Append(transform.DOMove(randomPosValue, 0.1f)).OnComplete(() => { FinishAnim(); });
    }

    private void FinishAnim()
    {
        spreadSeq?.Kill();
        spreadSeq = DOTween.Sequence();
        spreadSeq.SetUpdate(true);
        spreadSeq.SetRelative(false);
        spreadSeq.SetDelay(0.5f);
        spreadSeq.Append(transform.DOMove(positionOnFinish, 0.7f)).OnComplete(() => {
            gameObject.SetActive(false);
            SoundManager.Instance.PlaySound(SoundManager.SoundType.MoneyCount);
            scaleAnim.DORewind();
            storedMoneyIconEvent.Invoke();
        });
    }
}
