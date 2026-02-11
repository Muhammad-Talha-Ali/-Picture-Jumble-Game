using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CreateChallengeManager : MonoBehaviour
{
    public List<CreateChallengeRow> listOfRows;

    public Button shareBtn;

    public List<string[]> listOfStrings;

    [Header("Strings")]
    public string[] row1;
    public string[] row2;
    public string[] row3;
    public string[] row4;
    public string[] row5;
    public string[] row6;
    public string[] row7;
    public string[] row8;
    public string[] row9;
    public string[] row10;
    public string[] row11;
    public string[] row12;
    public string[] row13;
    public string[] row14;
    public string[] row15;

    // Start is called before the first frame update
    void Start()
    {
        shareBtn.onClick.AddListener(ShareChallenge);

        row1 = new string[10];
        row2 = new string[10];
        row3 = new string[10];
        row4 = new string[10];
        row5 = new string[10];
        row6 = new string[10];
        row7 = new string[10];
        row8 = new string[10];
        row9 = new string[10];
        row10 = new string[10];
        row11 = new string[10];
        row12 = new string[10];
        row13 = new string[10];
        row14 = new string[10];
        row15 = new string[10];

        //listOfStrings.Add(row1);
        //listOfStrings.Add(row2);
        //listOfStrings.Add(row3);
        //listOfStrings.Add(row4);
        //listOfStrings.Add(row5);
        //listOfStrings.Add(row6);
        //listOfStrings.Add(row7);
        //listOfStrings.Add(row8);
        //listOfStrings.Add(row9);
        //listOfStrings.Add(row10);
        //listOfStrings.Add(row11);
        //listOfStrings.Add(row12);
        //listOfStrings.Add(row13);
        //listOfStrings.Add(row14);
        //listOfStrings.Add(row15);
    }

    private void OnEnable()
    {
        foreach (var item in listOfRows)
        {
            item.buttonsList.ForEach(a => a.isSelected = false);
            item.buttonsList.ForEach(a => a.buttonImage.color = a.unselectedColor);
        }
    }


    public void ShareChallenge()
    {
        //foreach (var row in listOfRows)
        //{
        //    for (int i = 0; i < 10; i++)
        //    {
        //        if (row.buttonsList[i].isSelected)
        //        {
        //            row1 = row1 + "1";
        //        }
        //    }
        //}

        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[0].buttonsList[i].isSelected)
            {
                row1[i] = "1";
            }
            else
            {
                //row1 = row1 + "0";
                //listOfStrings[j][i] = "0";
                row1[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[1].buttonsList[i].isSelected)
            {
                row2[i] = "1";
            }
            else
            {
                row2[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[2].buttonsList[i].isSelected)
            {
                row3[i] = "1";
            }
            else
            {
                row3[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[3].buttonsList[i].isSelected)
            {
                row4[i] = "1";
            }
            else
            {
                row4[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[4].buttonsList[i].isSelected)
            {
                row5[i] = "1";
            }
            else
            {
                row5[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[5].buttonsList[i].isSelected)
            {
                row6[i] = "1";
            }
            else
            {
                row6[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[6].buttonsList[i].isSelected)
            {
                row7[i] = "1";
            }
            else
            {
                row7[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[7].buttonsList[i].isSelected)
            {
                row8[i] = "1";
            }
            else
            {
                row8[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[8].buttonsList[i].isSelected)
            {
                row9[i] = "1";
            }
            else
            {
                row9[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[9].buttonsList[i].isSelected)
            {
                row10[i] = "1";
            }
            else
            {
                row10[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[10].buttonsList[i].isSelected)
            {
                row11[i] = "1";
            }
            else
            {
                row11[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[11].buttonsList[i].isSelected)
            {
                row12[i] = "1";
            }
            else
            {
                row12[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[12].buttonsList[i].isSelected)
            {
                row13[i] = "1";
            }
            else
            {
                row13[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[13].buttonsList[i].isSelected)
            {
                row14[i] = "1";
            }
            else
            {
                row14[i] = "0";
            }
        }
        for (int i = 0; i < 10; i++)
        {
            if (listOfRows[14].buttonsList[i].isSelected)
            {
                row15[i] = "1";
            }
            else
            {
                row15[i] = "0";
            }
        }

        //Debug.Log("ROW1: " + row1[0] + row1[1] + row1[2] + row1[3] + row1[4] + row1[5] + row1[6] + row1[7] + row1[8] + row1[9]);
        //Debug.Log($"You Have Been CHALLENGED!! \r Copy and Paste these values in there respective fields to play the challenge:" +
        //    $"\nRow 1:\t {row1[0]},{row1[1]},{row1[2]},{row1[3]},{row1[4]},{row1[5]},{row1[6]},{row1[7]},{row1[8]},{row1[9]}" +
        //    $"\nRow 2:\t {row2[0]},{row2[1]},{row2[2]},{row2[3]},{row2[4]},{row2[5]},{row2[6]},{row2[7]},{row2[8]},{row2[9]}" +
        //    $"\nRow 3:\t {row3[0]},{row3[1]},{row3[2]},{row3[3]},{row3[4]},{row3[5]},{row3[6]},{row3[7]},{row3[8]},{row3[9]}" +
        //    $"\nRow 4:\t {row4[0]},{row4[1]},{row4[2]},{row4[3]},{row4[4]},{row4[5]},{row4[6]},{row4[7]},{row4[8]},{row4[9]}" +
        //    $"\nRow 5:\t {row5[0]},{row5[1]},{row5[2]},{row5[3]},{row5[4]},{row5[5]},{row5[6]},{row5[7]},{row5[8]},{row5[9]}" +
        //    $"\nRow 6:\t {row6[0]},{row6[1]},{row6[2]},{row6[3]},{row6[4]},{row6[5]},{row6[6]},{row6[7]},{row6[8]},{row6[9]}" +
        //    $"\nRow 7:\t {row7[0]},{row7[1]},{row7[2]},{row7[3]},{row7[4]},{row7[5]},{row7[6]},{row7[7]},{row7[8]},{row7[9]}" +
        //    $"\nRow 8:\t {row8[0]},{row8[1]},{row8[2]},{row8[3]},{row8[4]},{row8[5]},{row8[6]},{row8[7]},{row8[8]},{row8[9]}" +
        //    $"\nRow 9:\t {row9[0]},{row9[1]},{row9[2]},{row9[3]},{row9[4]},{row9[5]},{row9[6]},{row9[7]},{row9[8]},{row9[9]}" +
        //    $"\nRow 10:\t {row10[0]},{row10[1]},{row10[2]},{row10[3]},{row10[4]},{row10[5]},{row10[6]},{row10[7]},{row10[8]},{row10[9]}" +
        //    $"\nRow 11:\t {row11[0]},{row11[1]},{row11[2]},{row11[3]},{row11[4]},{row11[5]},{row11[6]},{row11[7]},{row11[8]},{row11[9]}" +
        //    $"\nRow 12:\t {row12[0]},{row12[1]},{row12[2]},{row12[3]},{row12[4]},{row12[5]},{row12[6]},{row12[7]},{row12[8]},{row12[9]}" +
        //    $"\nRow 13:\t {row13[0]},{row13[1]},{row13[2]},{row13[3]},{row13[4]},{row13[5]},{row13[6]},{row13[7]},{row13[8]},{row13[9]}" +
        //    $"\nRow 14:\t {row14[0]},{row14[1]},{row14[2]},{row14[3]},{row14[4]},{row14[5]},{row14[6]},{row14[7]},{row14[8]},{row14[9]}" +
        //    $"\nRow 15:\t {row15[0]},{row15[1]},{row15[2]},{row15[3]},{row15[4]},{row15[5]},{row15[6]},{row15[7]},{row15[8]},{row15[9]}");

        //new NativeShare().SetText("" + row1[0] + row1[1] + row1[2] + row1[3] + row1[4] + row1[5] + row1[6] + row1[7] + row1[8] + row1[9]).Share();

        //new NativeShare().SetText($"You Have Been CHALLENGED!! \r Copy and Paste these values in there respective fields to play the challenge:" +
        //    $"\nRow 1:\t {row1[0]},{row1[1]},{row1[2]},{row1[3]},{row1[4]},{row1[5]},{row1[6]},{row1[7]},{row1[8]},{row1[9]}" +
        //    $"\nRow 2:\t {row2[0]},{row2[1]},{row2[2]},{row2[3]},{row2[4]},{row2[5]},{row2[6]},{row2[7]},{row2[8]},{row2[9]}" +
        //    $"\nRow 3:\t {row3[0]},{row3[1]},{row3[2]},{row3[3]},{row3[4]},{row3[5]},{row3[6]},{row3[7]},{row3[8]},{row3[9]}" +
        //    $"\nRow 4:\t {row4[0]},{row4[1]},{row4[2]},{row4[3]},{row4[4]},{row4[5]},{row4[6]},{row4[7]},{row4[8]},{row4[9]}" +
        //    $"\nRow 5:\t {row5[0]},{row5[1]},{row5[2]},{row5[3]},{row5[4]},{row5[5]},{row5[6]},{row5[7]},{row5[8]},{row5[9]}" +
        //    $"\nRow 6:\t {row6[0]},{row6[1]},{row6[2]},{row6[3]},{row6[4]},{row6[5]},{row6[6]},{row6[7]},{row6[8]},{row6[9]}" +
        //    $"\nRow 7:\t {row7[0]},{row7[1]},{row7[2]},{row7[3]},{row7[4]},{row7[5]},{row7[6]},{row7[7]},{row7[8]},{row7[9]}" +
        //    $"\nRow 8:\t {row8[0]},{row8[1]},{row8[2]},{row8[3]},{row8[4]},{row8[5]},{row8[6]},{row8[7]},{row8[8]},{row8[9]}" +
        //    $"\nRow 9:\t {row9[0]},{row9[1]},{row9[2]},{row9[3]},{row9[4]},{row9[5]},{row9[6]},{row9[7]},{row9[8]},{row9[9]}" +
        //    $"\nRow 10:\t {row10[0]},{row10[1]},{row10[2]},{row10[3]},{row10[4]},{row10[5]},{row10[6]},{row10[7]},{row10[8]},{row10[9]}" +
        //    $"\nRow 11:\t {row11[0]},{row11[1]},{row11[2]},{row11[3]},{row11[4]},{row11[5]},{row11[6]},{row11[7]},{row11[8]},{row11[9]}" +
        //    $"\nRow 12:\t {row12[0]},{row12[1]},{row12[2]},{row12[3]},{row12[4]},{row12[5]},{row12[6]},{row12[7]},{row12[8]},{row12[9]}" +
        //    $"\nRow 13:\t {row13[0]},{row13[1]},{row13[2]},{row13[3]},{row13[4]},{row13[5]},{row13[6]},{row13[7]},{row13[8]},{row13[9]}" +
        //    $"\nRow 14:\t {row14[0]},{row14[1]},{row14[2]},{row14[3]},{row14[4]},{row14[5]},{row14[6]},{row14[7]},{row14[8]},{row14[9]}" +
        //    $"\nRow 15:\t {row15[0]},{row15[1]},{row15[2]},{row15[3]},{row15[4]},{row15[5]},{row15[6]},{row15[7]},{row15[8]},{row15[9]}").Share();

        Debug.Log($"You Have Been CHALLENGED!! \r Copy and Paste the following code in the game to play the challenge:" +
            $"\n{row1[0]}{row1[1]}{row1[2]}{row1[3]}{row1[4]}{row1[5]}{row1[6]}{row1[7]}{row1[8]}{row1[9]}," +
            $"{row2[0]}{row2[1]}{row2[2]}{row2[3]}{row2[4]}{row2[5]}{row2[6]}{row2[7]}{row2[8]}{row2[9]}," +
            $"{row3[0]}{row3[1]}{row3[2]}{row3[3]}{row3[4]}{row3[5]}{row3[6]}{row3[7]}{row3[8]}{row3[9]}," +
            $"{row4[0]}{row4[1]}{row4[2]}{row4[3]}{row4[4]}{row4[5]}{row4[6]}{row4[7]}{row4[8]}{row4[9]}," +
            $"{row5[0]}{row5[1]}{row5[2]}{row5[3]}{row5[4]}{row5[5]}{row5[6]}{row5[7]}{row5[8]}{row5[9]}," +
            $"{row6[0]}{row6[1]}{row6[2]}{row6[3]}{row6[4]}{row6[5]}{row6[6]}{row6[7]}{row6[8]}{row6[9]}," +
            $"{row7[0]}{row7[1]}{row7[2]}{row7[3]}{row7[4]}{row7[5]}{row7[6]}{row7[7]}{row7[8]}{row7[9]}," +
            $"{row8[0]}{row8[1]}{row8[2]}{row8[3]}{row8[4]}{row8[5]}{row8[6]}{row8[7]}{row8[8]}{row8[9]}," +
            $"{row9[0]}{row9[1]}{row9[2]}{row9[3]}{row9[4]}{row9[5]}{row9[6]}{row9[7]}{row9[8]}{row9[9]}," +
            $"{row10[0]}{row10[1]}{row10[2]}{row10[3]}{row10[4]}{row10[5]}{row10[6]}{row10[7]}{row10[8]}{row10[9]}," +
            $"{row11[0]}{row11[1]}{row11[2]}{row11[3]}{row11[4]}{row11[5]}{row11[6]}{row11[7]}{row11[8]}{row11[9]}," +
            $"{row12[0]}{row12[1]}{row12[2]}{row12[3]}{row12[4]}{row12[5]}{row12[6]}{row12[7]}{row12[8]}{row12[9]}," +
            $"{row13[0]}{row13[1]}{row13[2]}{row13[3]}{row13[4]}{row13[5]}{row13[6]}{row13[7]}{row13[8]}{row13[9]}," +
            $"{row14[0]}{row14[1]}{row14[2]}{row14[3]}{row14[4]}{row14[5]}{row14[6]}{row14[7]}{row14[8]}{row14[9]}," +
            $"{row15[0]}{row15[1]}{row15[2]}{row15[3]}{row15[4]}{row15[5]}{row15[6]}{row15[7]}{row15[8]}{row15[9]}");

        new NativeShare().SetText($"You Have Been CHALLENGED!! \r Copy and Paste the following code in the game to play the challenge:" +
            $"\n{row1[0]}{row1[1]}{row1[2]}{row1[3]}{row1[4]}{row1[5]}{row1[6]}{row1[7]}{row1[8]}{row1[9]}," +
            $"{row2[0]}{row2[1]}{row2[2]}{row2[3]}{row2[4]}{row2[5]}{row2[6]}{row2[7]}{row2[8]}{row2[9]}," +
            $"{row3[0]}{row3[1]}{row3[2]}{row3[3]}{row3[4]}{row3[5]}{row3[6]}{row3[7]}{row3[8]}{row3[9]}," +
            $"{row4[0]}{row4[1]}{row4[2]}{row4[3]}{row4[4]}{row4[5]}{row4[6]}{row4[7]}{row4[8]}{row4[9]}," +
            $"{row5[0]}{row5[1]}{row5[2]}{row5[3]}{row5[4]}{row5[5]}{row5[6]}{row5[7]}{row5[8]}{row5[9]}," +
            $"{row6[0]}{row6[1]}{row6[2]}{row6[3]}{row6[4]}{row6[5]}{row6[6]}{row6[7]}{row6[8]}{row6[9]}," +
            $"{row7[0]}{row7[1]}{row7[2]}{row7[3]}{row7[4]}{row7[5]}{row7[6]}{row7[7]}{row7[8]}{row7[9]}," +
            $"{row8[0]}{row8[1]}{row8[2]}{row8[3]}{row8[4]}{row8[5]}{row8[6]}{row8[7]}{row8[8]}{row8[9]}," +
            $"{row9[0]}{row9[1]}{row9[2]}{row9[3]}{row9[4]}{row9[5]}{row9[6]}{row9[7]}{row9[8]}{row9[9]}," +
            $"{row10[0]}{row10[1]}{row10[2]}{row10[3]}{row10[4]}{row10[5]}{row10[6]}{row10[7]}{row10[8]}{row10[9]}," +
            $"{row11[0]}{row11[1]}{row11[2]}{row11[3]}{row11[4]}{row11[5]}{row11[6]}{row11[7]}{row11[8]}{row11[9]}," +
            $"{row12[0]}{row12[1]}{row12[2]}{row12[3]}{row12[4]}{row12[5]}{row12[6]}{row12[7]}{row12[8]}{row12[9]}," +
            $"{row13[0]}{row13[1]}{row13[2]}{row13[3]}{row13[4]}{row13[5]}{row13[6]}{row13[7]}{row13[8]}{row13[9]}," +
            $"{row14[0]}{row14[1]}{row14[2]}{row14[3]}{row14[4]}{row14[5]}{row14[6]}{row14[7]}{row14[8]}{row14[9]}," +
            $"{row15[0]}{row15[1]}{row15[2]}{row15[3]}{row15[4]}{row15[5]}{row15[6]}{row15[7]}{row15[8]}{row15[9]}").Share();
    }
}
