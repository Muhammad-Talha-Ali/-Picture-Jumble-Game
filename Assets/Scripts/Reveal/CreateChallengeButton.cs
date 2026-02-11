using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CreateChallengeButton : MonoBehaviour
{
    public int rowNum;
    public int brickNum;

    public Color selectedColor;
    public Color unselectedColor;

    public bool isSelected;

    public Image buttonImage;

    void Start()
    {
        isSelected = false;
        //buttonImage = GetComponent<Image>();
        buttonImage.color = unselectedColor;
    }

    public void ButtonClicked()
    {
        if (!isSelected)
        {
            isSelected = true;
            buttonImage.color = selectedColor;
        }
        else
        {
            isSelected = false;
            buttonImage.color = unselectedColor;
        }
    }
}
