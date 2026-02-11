using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MoveLeft : MonoBehaviour, IPointerDownHandler,IPointerUpHandler
{
    bool moveLeft = false;


    private void Update()
    {
        if (moveLeft)
        {
            Debug.Log("pressed");
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        moveLeft = true;
        Debug.Log("left " + moveLeft);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        moveLeft = false;
        Debug.Log("left " + moveLeft);
    }

}
