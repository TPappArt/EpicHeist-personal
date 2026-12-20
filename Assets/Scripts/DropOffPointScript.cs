using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class DropOffPointScript : MonoBehaviour
{
    [SerializeField] private DOTweenAnimation onCarryOrDragAnim;
    [SerializeField] private DOTweenAnimation onStaticAnim;

    private bool animate;

    private void Start()
    {
        GameManager.OnEngageWithCarryOrDrag += ToggleAnim;
    }

    private void ToggleAnim()
    {
        animate = !animate;

        if(animate)
        {
            onStaticAnim.DORewind();
            onCarryOrDragAnim.DOPlay();
        }
        else
        {
            onStaticAnim.DOPlay();
            onCarryOrDragAnim.DORewind();
        }
    }
}
