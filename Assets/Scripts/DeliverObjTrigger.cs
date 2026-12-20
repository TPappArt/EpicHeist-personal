using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeliverObjTrigger : MonoBehaviour
{
    private void Awake()
    {
		GameManager.OnTakeOffEvent += DisableTrigger;
	}

    private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag(ConstantStrings.ItemEngageableTag))
		{
			GameManager.Instance.PlayerScript.DisengageWithItem();

			other.GetComponent<ValuableObject>().Deliver();
		}
	}

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag(ConstantStrings.PlayerTag))
        {
            if (GameManager.Instance.CanLeaveWithCar())
                GameManager.Instance.IsOnGetawayTrigger = true;
        }
    }

    private void OnTriggerExit(Collider other)
	{
		if (other.CompareTag(ConstantStrings.PlayerTag))
		{
			if (GameManager.Instance.CanLeaveWithCar())
				GameManager.Instance.OnStopGetaway();
		}
	}

	private void DisableTrigger()
    {
		gameObject.SetActive(false);
    }
}
