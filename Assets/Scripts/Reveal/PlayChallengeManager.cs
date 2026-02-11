using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using System.Linq;

public class PlayChallengeManager : MonoBehaviour
{
    [SerializeField] Button playChallengeBtn;

    [SerializeField] GameObject validationObject;

    [Space]
    [SerializeField] TMP_InputField challengeDataInputField;

    [Space]
    public string row1String;
    public string row2String;
    public string row3String;
    public string row4String;
    public string row5String;
    public string row6String;
    public string row7String;
    public string row8String;
    public string row9String;
    public string row10String;
    public string row11String;
    public string row12String;
    public string row13String;
    public string row14String;
    public string row15String;

    [Space]
    public string challengeString;

    [Space]
    public string[] subStrings;

    [Space]
    public static int[] r1;
    public static int[] r2;
    public static int[] r3;
    public static int[] r4;
    public static int[] r5;
    public static int[] r6;
    public static int[] r7;
    public static int[] r8;
    public static int[] r9;
    public static int[] r10;
    public static int[] r11;
    public static int[] r12;
    public static int[] r13;
    public static int[] r14;
    public static int[] r15;


    //  OLD APPROACH
    [Space]
    [Header("Input Fields")]
    [SerializeField] TMP_InputField row1InputField;
    [SerializeField] TMP_InputField row2InputField;
    [SerializeField] TMP_InputField row3InputField;
    [SerializeField] TMP_InputField row4InputField;
    [SerializeField] TMP_InputField row5InputField;
    [SerializeField] TMP_InputField row6InputField;
    [SerializeField] TMP_InputField row7InputField;
    [SerializeField] TMP_InputField row8InputField;
    [SerializeField] TMP_InputField row9InputField;
    [SerializeField] TMP_InputField row10InputField;
    [SerializeField] TMP_InputField row11InputField;
    [SerializeField] TMP_InputField row12InputField;
    [SerializeField] TMP_InputField row13InputField;
    [SerializeField] TMP_InputField row14InputField;
    [SerializeField] TMP_InputField row15InputField;

    [SerializeField] List<TMP_InputField> listOfAllInputFields;

    public static int[] row1Values;
    public static int[] row2Values;
    public static int[] row3Values;
    public static int[] row4Values;
    public static int[] row5Values;
    public static int[] row6Values;
    public static int[] row7Values;
    public static int[] row8Values;
    public static int[] row9Values;
    public static int[] row10Values;
    public static int[] row11Values;
    public static int[] row12Values;
    public static int[] row13Values;
    public static int[] row14Values;
    public static int[] row15Values;


    void Start()
    {
        playChallengeBtn.onClick.AddListener(PlayChallenge);
    }

    void PlayChallenge()
    {
        if (CheckForValidation())
        {

        }
        else
        {
            StartCoroutine(ShowValidationText());
            return;
        }

        MainMenuManager.isPlayingChallenge = true;


        #region OLD APPROACH

        //if (CheckForFormat())
        //{

        //}
        //else
        //{
        //    StartCoroutine(ShowValidationText());
        //    return;
        //}

        //row1String = row1InputField.text;
        //row2String = row2InputField.text;
        //row3String = row3InputField.text;
        //row4String = row4InputField.text;
        //row5String = row5InputField.text;
        //row6String = row6InputField.text;
        //row7String = row7InputField.text;
        //row8String = row8InputField.text;
        //row9String = row9InputField.text;
        //row10String = row10InputField.text;
        //row11String = row11InputField.text;
        //row12String = row12InputField.text;
        //row13String = row13InputField.text;
        //row14String = row14InputField.text;
        //row15String = row15InputField.text;

        //Debug.Log("Input field 1: " + row1String);

        //int[] myInts = Array.ConvertAll(row1StringArr, int.Parse);
        //row1Values = Array.ConvertAll(row1String.Split(','), int.Parse);
        //row2Values = Array.ConvertAll(row2String.Split(','), int.Parse);
        //row3Values = Array.ConvertAll(row3String.Split(','), int.Parse);
        //row4Values = Array.ConvertAll(row4String.Split(','), int.Parse);
        //row5Values = Array.ConvertAll(row5String.Split(','), int.Parse);
        //row6Values = Array.ConvertAll(row6String.Split(','), int.Parse);
        //row7Values = Array.ConvertAll(row7String.Split(','), int.Parse);
        //row8Values = Array.ConvertAll(row8String.Split(','), int.Parse);
        //row9Values = Array.ConvertAll(row9String.Split(','), int.Parse);
        //row10Values = Array.ConvertAll(row10String.Split(','), int.Parse);
        //row11Values = Array.ConvertAll(row11String.Split(','), int.Parse);
        //row12Values = Array.ConvertAll(row12String.Split(','), int.Parse);
        //row13Values = Array.ConvertAll(row13String.Split(','), int.Parse);
        //row14Values = Array.ConvertAll(row14String.Split(','), int.Parse);
        //row15Values = Array.ConvertAll(row15String.Split(','), int.Parse);

        //Debug.Log($"ints: {row1Values[0]}{row1Values[1]}{row1Values[2]}{row1Values[3]}{row1Values[4]}{row1Values[5]}{row1Values[6]}{row1Values[7]}{row1Values[8]}{row1Values[9]}");

        #endregion

        //  <<<<<--------   new approach    -------->>>>>

        #region NEW APPROACH

        challengeString = challengeDataInputField.text;

        subStrings = challengeString.Split(',');

        row1String = subStrings[0];
        row2String = subStrings[1];
        row3String = subStrings[2];
        row4String = subStrings[3];
        row5String = subStrings[4];
        row6String = subStrings[5];
        row7String = subStrings[6];
        row8String = subStrings[7];
        row9String = subStrings[8];
        row10String = subStrings[9];
        row11String = subStrings[10];
        row12String = subStrings[11];
        row13String = subStrings[12];
        row14String = subStrings[13];
        row15String = subStrings[14];

        r1 = row1String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r2 = row2String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r3 = row3String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r4 = row4String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r5 = row5String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r6 = row6String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r7 = row7String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r8 = row8String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r9 = row9String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r10 = row10String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r11 = row11String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r12 = row12String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r13 = row13String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r14 = row14String.Select(c => Convert.ToInt32(c.ToString())).ToArray();
        r15 = row15String.Select(c => Convert.ToInt32(c.ToString())).ToArray();

        #endregion


        SceneManager.LoadScene(5);
    }

    bool CheckForFormat()
    {
        foreach (var item in listOfAllInputFields)
        {
            if (item.text.Length < 19)
            {
                return false;
            }
        }
        return true;
    }

    IEnumerator ShowValidationText()
    {
        validationObject.SetActive(true);

        yield return new WaitForSeconds(3);

        validationObject.SetActive(false);
    }


    public void ClearAllInputFields()
    {
        foreach (var field in listOfAllInputFields)
        {
            field.text = "";
        }

        validationObject.SetActive(false);
    }







    ///////////////////////////////////////////////////
    ///





    bool CheckForValidation()
    {
        if (challengeDataInputField.text.Length <= 0)
        {
            return false;
        }

        if (challengeDataInputField.text.Length > 164)
        {
            return false;
        }

        if(challengeDataInputField.text.Length == 164)
            return true;

        return false;
    }

    public void ClearInputField()
    {
        challengeDataInputField.text = "";
        validationObject.SetActive(false);
    }
}
