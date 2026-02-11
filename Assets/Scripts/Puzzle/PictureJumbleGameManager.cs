using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PictureJumbleGameManager : MonoBehaviour
{
    [SerializeField] List<GameObject> LevelsList = new List<GameObject>();

    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject restartPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;


    [Header("Buttons")]
    [SerializeField] Button pauseGameButton;
    [SerializeField] Button backButton;
    [SerializeField] Button restartBtn;

    [Header("Resume Panel Buttons")]
    [SerializeField] Button resumeGameButton;

    [Header("Restart Panel Buttons")]
    [SerializeField] Button restartGameButton;
    [SerializeField] Button restartPanelYesButton;
    [SerializeField] Button restartPanelNoButton;

    [Header("Option Panel Buttons")]
    [SerializeField] Button optionsBtn;
    [SerializeField] Button optionPanelOKBtn;
    [SerializeField] Button optionPanelBackBtn;
    [SerializeField] Button soundOnBtn;
    [SerializeField] Button soundOffBtn;
    [SerializeField] Button musicOffBtn;
    [SerializeField] Button musicOnBtn;

    [Header("Quit Panel Buttons")]
    [SerializeField] Button quitGameButton;
    [SerializeField] Button quitPanelYesButton;
    [SerializeField] Button quitPanelNoButton;

    bool soundBool;
    bool musicBool;

    [Header("text objects")]
    [SerializeField] TMP_Text bestValueTxt;
    [SerializeField] TMP_Text limitValueTxt;
    [SerializeField] TMP_Text scoreValueTxt;
    [SerializeField] TMP_Text levelNumberTxt;
    [SerializeField] TMP_Text currentMovesTxt;
    [SerializeField] TMP_Text bestMovesTxt;


    // timer related variables
    [SerializeField] TMP_Text timerValueTxt;

    private bool isTimerRunning;
    float counter;
    float alottedTime;

    [Header("Game Over Panel Related Objects")]
    [SerializeField] TMP_Text levelTxt;
    [SerializeField] TMP_Text winLoseTxt;
    [SerializeField] TMP_Text timeAllotedValueTxt;
    [SerializeField] TMP_Text timeFinishedValueTxt;
    [SerializeField] TMP_Text MovesValueTxt;
    [SerializeField] TMP_Text timeBonusValueTxt;
    [SerializeField] TMP_Text movesBonusValueTxt;
    [SerializeField] TMP_Text totalScoreValueTxt;

    [SerializeField] Button continueBtn;
    [SerializeField] Button restartBtnGameOver;

    string PictureJumbleScore = "PictureJumbleScore";

    int pictureJumbleGameLevel;

    public int movesCount;
    int movesLimit;

    void Start()
    {
        MethodsSubscriber();
        GetLevelInfo();
        MusicSoundSettings();

        scoreValueTxt.SetText(PlayerPrefs.GetInt(PictureJumbleScore).ToString());
    }

    void MethodsSubscriber()
    {
        pauseGameButton.onClick.AddListener(PauseGame);
        resumeGameButton.onClick.AddListener(ResumeGame);
        
        restartGameButton.onClick.AddListener(() => ShowHideRestartPanel(true));
        restartPanelYesButton.onClick.AddListener(RestartLevel);
        restartPanelNoButton.onClick.AddListener(() => ShowHideRestartPanel(false));

        backButton.onClick.AddListener(BackToHomeScene);
        continueBtn.onClick.AddListener(Continue);
        restartBtnGameOver.onClick.AddListener(RestartLevel);
        restartBtn.onClick.AddListener(RestartLevel);

        quitGameButton.onClick.AddListener(() => ShowHideQuitPanel(true));
        quitPanelNoButton.onClick.AddListener(() => ShowHideQuitPanel(false));
        quitPanelYesButton.onClick.AddListener(QuitGame);

        optionsBtn.onClick.AddListener(() => { MusicSoundSettings(); ShowHideOptionsPanel(true); });
        optionPanelOKBtn.onClick.AddListener(OptionsMethodOKBtn);
        optionPanelBackBtn.onClick.AddListener(OptionsMethodBackBtn);
    }

    private void GetLevelInfo()
    {
        pictureJumbleGameLevel = LevelSelector.pictureJumbleGameLevel;
        
        levelNumberTxt.SetText($"Level {pictureJumbleGameLevel}");

        LevelsList[pictureJumbleGameLevel-1].SetActive(true);

        switch (pictureJumbleGameLevel)
        {
            case 1:
                alottedTime = 90;
                movesLimit = 10;
                break;
            case 2:
                alottedTime = 105;
                movesLimit = 20;
                break;
            case 3:
                alottedTime = 120;
                movesLimit = 30;
                break;
            case 4:
                alottedTime = 180;
                movesLimit = 30;
                break;
            case 5:
                alottedTime = 210;
                movesLimit = 30;
                break;
            case 6:
                alottedTime = 240;
                movesLimit = 50;
                break;
            case 7:
                alottedTime = 330;
                movesLimit = 80;
                break;
            case 8:
                alottedTime = 360;
                movesLimit = 100;
                break;
            case 9:
                alottedTime = 420;
                movesLimit = 130;
                break;
            case 10:
                alottedTime = 480;
                movesLimit = 150;
                break;

        }

        StartTimer(alottedTime);
    }

    public void UpdateMoves()
    {
        Debug.Log("In UpdateMoves");
        movesCount++;
        currentMovesTxt.SetText(movesCount.ToString());
    }

    public void LevelCompletedSuccessfully()
    {
        StopTimer();
        GetGameResults(true);
    }





    void GetGameResults(bool gameWon)
    {
        gameOverPanel.SetActive(true);

        int timeBonus;
        int movesBonus;
        int totalScore;

        if (gameWon)
        {
            winLoseTxt.SetText("You Win!");
            levelTxt.SetText("Level " + LevelSelector.pictureJumbleGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            MovesValueTxt.SetText(movesCount.ToString());

            timeBonus = Convert.ToInt32(counter) * 100;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            movesBonus = 0;
            if (movesCount < 50)
            {
                movesBonus = (50 - movesCount) * 100;
            }

            movesBonusValueTxt.SetText(movesBonus.ToString());

            totalScore = timeBonus + movesBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            LevelSelector.pictureJumbleGameLevel += 1;

            if (LevelSelector.pictureJumbleGameLevel > 10)
            {
                continueBtn.gameObject.SetActive(false);
            }
        }
        else
        {
            winLoseTxt.SetText("You Lose!");
            levelTxt.SetText("Level " + LevelSelector.pictureJumbleGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            MovesValueTxt.SetText(movesCount.ToString());

            timeBonus = 0;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            movesBonus = 0;
            movesBonusValueTxt.SetText(movesBonus.ToString());

            totalScore = timeBonus + movesBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            continueBtn.gameObject.SetActive(false);
            restartBtnGameOver.gameObject.SetActive(true);
        }

        PlayerPrefs.SetInt(PictureJumbleScore, PlayerPrefs.GetInt(PictureJumbleScore) + totalScore);
    }



    #region TIMER FUNCTIONS
    public void StartTimer(float time)
    {
        StartCoroutine(CountdownTimer(time));
    }

    [ContextMenu("Stop timer")]
    public void StopTimer()
    {
        isTimerRunning = false;
        //roomTimerTxt.gameObject.SetActive(false);
    }

    public void ResetTimer()
    {
        //playerTimerUIController.ResetTimerImageFill();
        isTimerRunning = false;
    }
    //public void SetTimerDuration(float duration)
    //{
    //    turnTimerDuration = duration;
    //}

    public IEnumerator CountdownTimer(float time)
    {
        Debug.Log("Starting -> CountdownTimer");

        isTimerRunning = true;

        counter = time;

        float minutes;
        float seconds;


        while ((counter > 0) && isTimerRunning)
        {
            yield return new WaitForSeconds(1);


            minutes = Mathf.Floor(counter / 60);
            seconds = Mathf.RoundToInt(counter % 60);

            timerValueTxt.SetText(string.Format("{0:00} : {1:00}", minutes, seconds));

            counter--;

            //yield return null;
        }

        Debug.Log("time over");

        if (isTimerRunning)
        {
            GetGameResults(false);
        }


        ResetTimer();

        yield return null;

    }

    #endregion

    #region Options Panel Functions
    void ShowHideOptionsPanel(bool state)
    {
        optionsPanel.SetActive(state);
    }
    void MusicSoundSettings()
    {
        Debug.Log($"In sound settings, sound={PlayerPrefs.GetInt("Sound")},      music={PlayerPrefs.GetInt("Music")}");

        if (PlayerPrefs.GetInt("Sound") == 1)
        {
            soundBool = true;
            soundOnBtn.gameObject.SetActive(true);
            soundOffBtn.gameObject.SetActive(false);
        }
        else
        {
            soundBool = false;
            soundOnBtn.gameObject.SetActive(false);
            soundOffBtn.gameObject.SetActive(true);
        }
        
        if (PlayerPrefs.GetInt("Music") == 1)
        {
            musicBool = true;
            musicOnBtn.gameObject.SetActive(true);
            musicOffBtn.gameObject.SetActive(false);
        }
        else
        {
            musicBool = false;
            musicOnBtn.gameObject.SetActive(false);
            musicOffBtn.gameObject.SetActive(true);
        }
    }
    void OptionsMethodOKBtn()
    {
        Debug.Log($"Settings updated, sound={PlayerPrefs.GetInt("Sound")},      music={PlayerPrefs.GetInt("Music")}");
        if (soundBool)
        {
            PlayerPrefs.SetInt("Sound", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Sound", 0);
        }
        
        if (musicBool)
        {
            PlayerPrefs.SetInt("Music", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Music", 0);
        }
    }

    void OptionsMethodBackBtn()
    {
        //soundBool = !soundBool;
        //musicBool = !musicBool;

        //if (soundBool/*PlayerPrefs.GetInt("Sound") == 1*/)
        //{
        //    soundOnBtn.gameObject.SetActive(true);
        //    soundOffBtn.gameObject.SetActive(false);
        //}
        //else
        //{
        //    soundOnBtn.gameObject.SetActive(false);
        //    soundOffBtn.gameObject.SetActive(true);
        //}

        //if (musicBool/*PlayerPrefs.GetInt("Music") == 1*/)
        //{
        //    musicOnBtn.gameObject.SetActive(true);
        //    musicOffBtn.gameObject.SetActive(false);
        //}
        //else
        //{
        //    musicOnBtn.gameObject.SetActive(false);
        //    musicOffBtn.gameObject.SetActive(true);
        //}
    }

    public void SoundOnOff()
    {
        soundBool = !soundBool;
    }
    public void MusicOnOff()
    {
        musicBool = !musicBool;
    }
    #endregion

    #region Restart Panel Functions
    void ShowHideRestartPanel(bool state)
    {
        restartPanel.SetActive(state);
    }
    public void RestartLevel()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    #endregion

    #region Quit Panel Functions
    void ShowHideQuitPanel(bool state)
    {
        quitPanel.SetActive(state);
    }
    void QuitGame()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    #endregion

    public void BackToHomeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    public void PauseGame()
    {
        Time.timeScale = 0;
        pausePanel.SetActive(true);
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }
    public void Continue()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    
}
