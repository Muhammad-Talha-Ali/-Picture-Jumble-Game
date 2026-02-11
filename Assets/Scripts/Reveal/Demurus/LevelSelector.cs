using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelector : MonoBehaviour
{
    public static int gameLevel;
    public static int pictureJumbleGameLevel;
    public static int matchGameLevel;
    public static int revealGameLevel;
    public static int jumperGameLevel;

    public void LevelSelect(int levelIndex)
    {
        gameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
    public void PuzzleLevelSelect(int levelIndex)
    {
        pictureJumbleGameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
    public void MatchLevelSelect(int levelIndex)
    {
        matchGameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
    public void RevealLevelSelect(int levelIndex)
    {
        revealGameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
    public void JumperLevelSelect(int levelIndex)
    {
        jumperGameLevel = levelIndex;
        SceneManager.LoadScene(1);
    }
}
