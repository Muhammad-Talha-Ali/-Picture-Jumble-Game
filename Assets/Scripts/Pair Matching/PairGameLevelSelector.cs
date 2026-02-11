using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PairGameLevelSelector : MonoBehaviour
{
    public static int gameLevel;

    public void LevelSelect(int levelIndex)
    {
        gameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
}
