using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AllVansScript : MonoBehaviour
{
    [SerializeField] private GameObject[] allVans;

    private void Start()
    {
        UpdateVan();
    }

    public void UpdateVan()
    {
        foreach (GameObject van in allVans)
            van.SetActive(false);

        int vanLevel = DataManager.Instance.RequestVanLevelIndex();


        if(vanLevel < allVans.Length)
            allVans[DataManager.Instance.RequestVanLevelIndex()].SetActive(true);
        else
            allVans[allVans.Length - 1].SetActive(true);
    }
}
