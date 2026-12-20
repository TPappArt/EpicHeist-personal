using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InteractionPopup : MonoBehaviour
{
	[SerializeField] private Image timerFillImage;

	private Coroutine playTimerCo;
	private float timerFillAmount;

	public void PlayTimerAnimation(float maxTime)
	{
		if (playTimerCo != null)
			StopCoroutine(playTimerCo);

		timerFillImage.fillAmount = 0f;
		playTimerCo = StartCoroutine(PlayTimerAnimationCo(maxTime));
	}

	private IEnumerator PlayTimerAnimationCo(float maxTime)
    {
		timerFillAmount = 0;

		while(timerFillAmount < 1.1f)
        {
			timerFillAmount += Time.deltaTime / maxTime;
			timerFillImage.fillAmount = timerFillAmount;
			yield return new WaitForEndOfFrame();
		}

		timerFillImage.fillAmount = 1f;
		gameObject.SetActive(false);

		yield return null;
    }
}
