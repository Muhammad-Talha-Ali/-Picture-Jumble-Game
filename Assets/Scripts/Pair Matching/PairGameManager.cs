using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Unity.Mathematics;
using System.Linq;

public class PairGameManager : MonoBehaviour
{
    [SerializeField] bool canSelect = false;

    [Space]
    [SerializeField] Transform puzzleField;
    [SerializeField] GridLayoutGroup puzzleFieldGrid;
    [SerializeField] GameObject puzzleButtonPrefab;

    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject restartPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;

    [Header("integers")]
    public int pairLevel;
    public int tileCount;

    private int pairsMatchedCount = 0;
    private int missCount = 0;
    private int missesAllowed;
    private AudioManager _audioMG;

    [Space]
    [Header("Images")]
    [SerializeField] Sprite bgImage;
    [SerializeField] Sprite skullTileImage;
    [SerializeField] Image suiteImage;
    public Sprite[] uIsuiteImages;
    public Sprite[] puzzleImages;

    public List<Sprite> gamePuzzles = new List<Sprite>();

    public List<Button> btns = new List<Button>();

    private bool firstGuess, secondGuess;
    
    private int countGuesses;
    private int countCorrectGuesses;
    private int gameGuesses;

    private int firstGuessIndex, secondGuessIndex;

    private string firstGuessPuzzle, secondGuessPuzzle;


    [Header("Buttons")]
    [SerializeField] Button pauseGameButton;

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
    [SerializeField] TMP_Text pairsMatchedTxt;
    [SerializeField] TMP_Text missesTxt;

    [SerializeField] Button restartBtn;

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
    [SerializeField] TMP_Text pairsValueTxt;
    [SerializeField] TMP_Text timeBonusValueTxt;
    [SerializeField] TMP_Text noMissBonusValueTxt;
    [SerializeField] TMP_Text totalScoreValueTxt;

    [SerializeField] Button continueBtn;
    [SerializeField] Button restartBtnGameOver;

    string PairGameScore = "PairGameScore";

    void Start()
    {
        GetPuzzleInfo();

        for (int i = 0; i < tileCount; i++)
        {
            GameObject button = Instantiate(puzzleButtonPrefab, puzzleField, false);
            button.name = "" + i;
            btns.Add(button.GetComponent<Button>());
            btns[i].image.sprite = bgImage;
        }


        AddListeners();
        MusicSoundSettings();
        AddGamePuzzles();
        Shuffle(gamePuzzles);
        StartCoroutine(ShowAllTiles());
        gameGuesses = gamePuzzles.Count / 2;
        _audioMG = GetComponent<AudioManager>();
        /*_audioMG.Play("Track1");
        _audioMG.audioSource.loop = true;*/
        suiteImage.sprite = uIsuiteImages[UnityEngine.Random.Range(0, uIsuiteImages.Length - 1)];

        scoreValueTxt.SetText(PlayerPrefs.GetInt(PairGameScore).ToString());
    }

    void GetPuzzleInfo()
    {
        //PlayerPrefs.SetInt("PairLevel", 2);

        //pairLevel = PlayerPrefs.GetInt("PairLevel");
        pairLevel = LevelSelector.matchGameLevel;
        levelNumberTxt.SetText($"Level {pairLevel}");
        tileCount = 0;

        switch (pairLevel)
        {
            case 1:
                tileCount = 6;
                puzzleFieldGrid.cellSize = new Vector2(300, 300);
                puzzleFieldGrid.constraintCount = 2;
                missesAllowed = 1;
                alottedTime = 30;
                break;
            case 2:
                tileCount = 9;
                puzzleFieldGrid.cellSize = new Vector2(300, 300);
                puzzleFieldGrid.constraintCount = 3;
                missesAllowed = 1;
                alottedTime = 60;
                break;
            case 3:
                tileCount = 8;
                puzzleFieldGrid.cellSize = new Vector2(300, 300);
                puzzleFieldGrid.constraintCount = 2;
                missesAllowed = 1;
                alottedTime = 70;
                break;
            case 4:
                tileCount = 12;
                puzzleFieldGrid.cellSize = new Vector2(300, 300);
                puzzleFieldGrid.constraintCount = 3;
                missesAllowed = 2;
                alottedTime = 80;
                break;
            case 5:
                tileCount = 16;
                puzzleFieldGrid.cellSize = new Vector2(200, 200);
                puzzleFieldGrid.constraintCount = 4;
                missesAllowed = 3;
                alottedTime = 90;
                break;
            case 6:
                tileCount = 10;
                puzzleFieldGrid.cellSize = new Vector2(200, 200);
                puzzleFieldGrid.constraintCount = 2;
                missesAllowed = 1;
                alottedTime = 100;
                break;
            case 7:
                tileCount = 15;
                puzzleFieldGrid.cellSize = new Vector2(200, 200);
                puzzleFieldGrid.constraintCount = 3;
                missesAllowed = 2;
                alottedTime = 120;
                break;
            case 8:
                tileCount = 20;
                puzzleFieldGrid.cellSize = new Vector2(200, 200);
                puzzleFieldGrid.constraintCount = 4;
                missesAllowed = 5;
                alottedTime = 130;
                break;
            case 9:
                tileCount = 25;
                puzzleFieldGrid.cellSize = new Vector2(200, 200);
                puzzleFieldGrid.constraintCount = 5;
                missesAllowed = 5;
                alottedTime = 140;
                break;
            case 10:
                tileCount = 36;
                puzzleFieldGrid.cellSize = new Vector2(150, 150);
                puzzleFieldGrid.constraintCount = 6;
                missesAllowed = 3;
                alottedTime = 150;
                break;
        }

        missesTxt.SetText("0/" + missesAllowed.ToString());

    }

    void AddListeners()
    {
        foreach (Button button in btns)
        {
            button.onClick.AddListener(() => PickAPuzzle());
        }

        pauseGameButton.onClick.AddListener(PauseGame);
        resumeGameButton.onClick.AddListener(ResumeGame);

        restartGameButton.onClick.AddListener(() => ShowHideRestartPanel(true));
        restartPanelYesButton.onClick.AddListener(RestartLevel);
        restartPanelNoButton.onClick.AddListener(() => ShowHideRestartPanel(false));

        quitGameButton.onClick.AddListener(() => ShowHideQuitPanel(true));
        quitPanelNoButton.onClick.AddListener(() => ShowHideQuitPanel(false));
        quitPanelYesButton.onClick.AddListener(QuitGame);

        optionsBtn.onClick.AddListener(() => { MusicSoundSettings(); ShowHideOptionsPanel(true); });
        optionPanelOKBtn.onClick.AddListener(OptionsMethodOKBtn);
        optionPanelBackBtn.onClick.AddListener(OptionsMethodBackBtn);

        //pauseGameButton.onClick.AddListener(PauseGame);
        continueBtn.onClick.AddListener(Continue);
        restartBtnGameOver.onClick.AddListener(RestartLevel);
        restartBtn.onClick.AddListener(RestartLevel);
    }

    void AddGamePuzzles()
    {
        int looper = btns.Count;
        int index = 0;
        int pzlImg = 0;
        int[] tempStorage = new int[looper/2];

        
        for (int i = 0; i < looper; i++)
        {

            if (i < looper / 2)
            {
                do
                {
                    pzlImg = UnityEngine.Random.Range(0, puzzleImages.Length - 1);
                }
                while (tempStorage.Contains(pzlImg));

                tempStorage[i] = pzlImg;
            }
            

            if (index == looper / 2)
            {
                index = 0;
            }

            

            gamePuzzles.Add(puzzleImages[tempStorage[index]]);

            index++;
        }

    }
    
    void PickAPuzzle()
    {
        if (canSelect)
        {
            StartCoroutine(PickAPuzzleCoroutine()); 
        }
    }

    IEnumerator PickAPuzzleCoroutine()
    {
        canSelect = false;
        string name = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name;
        _audioMG.Play("Flip");

        if (!firstGuess)
        {
            firstGuess = true;

            firstGuessIndex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);

            if (gamePuzzles[firstGuessIndex].name.Equals("skull"))
            {
                btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, 180, 0), 1f, RotateMode.LocalAxisAdd);

                yield return new WaitForSeconds(0.3f);

                btns[firstGuessIndex].image.sprite = skullTileImage;

                yield return new WaitForSeconds(0.7f);

                btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);

                yield return new WaitForSeconds(0.3f);

                btns[firstGuessIndex].image.sprite = bgImage;

                foreach (Button btn in btns)
                {
                    btn.image.color = new Color(255, 255, 255, 255);
                    btn.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
                    //btn.GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
                    btn.image.sprite = bgImage;
                    btn.interactable = true;
                    countCorrectGuesses = 0;
                    pairsMatchedCount = 0;
                    pairsMatchedTxt.SetText("0");
                    firstGuess = false;
                }
                yield break;
            }

            firstGuessPuzzle = gamePuzzles[firstGuessIndex].name;

            btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, 180, 0), 1f, RotateMode.LocalAxisAdd);

            yield return new WaitForSeconds(0.3f);

            btns[firstGuessIndex].image.sprite = gamePuzzles[firstGuessIndex];
        }
        else if (!secondGuess)
        {
            secondGuess = true;

            secondGuessIndex = int.Parse(UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.name);

            if (gamePuzzles[secondGuessIndex].name.Equals("skull"))
            {
                btns[secondGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, 180, 0), 1f, RotateMode.LocalAxisAdd);

                yield return new WaitForSeconds(0.3f);

                btns[secondGuessIndex].image.sprite = skullTileImage;

                yield return new WaitForSeconds(0.7f);

                btns[secondGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
                btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);

                yield return new WaitForSeconds(0.3f);

                btns[secondGuessIndex].image.sprite = bgImage;

                foreach (Button btn in btns)
                {
                    btn.image.color = new Color(255, 255, 255, 255);
                    btn.GetComponent<CanvasGroup>().DOFade(1, 0.5f);
                    //btn.GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
                    btn.image.sprite = bgImage;
                    btn.interactable = true;
                    countCorrectGuesses = 0;
                    pairsMatchedCount = 0;
                    pairsMatchedTxt.SetText("0");
                    firstGuess = false;
                    secondGuess = false;
                }
                yield break;
            }

            secondGuessPuzzle = gamePuzzles[secondGuessIndex].name;

            btns[secondGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, 180, 0), 1f, RotateMode.LocalAxisAdd);

            yield return new WaitForSeconds(0.3f);

            btns[secondGuessIndex].image.sprite = gamePuzzles[secondGuessIndex];

            countGuesses++;

            StartCoroutine(CheckIfThePuzzlesMatch());
        }

        canSelect = true;
    }
    IEnumerator CheckIfThePuzzlesMatch()
    {
        yield return new WaitForSeconds(1f);

        if (firstGuessPuzzle == secondGuessPuzzle)
        {
            pairsMatchedCount++;
            pairsMatchedTxt.SetText(pairsMatchedCount.ToString());
            _audioMG.Play("Right");
            btns[firstGuessIndex].GetComponent<CanvasGroup>().DOFade(0, 0.5f);
            btns[secondGuessIndex].GetComponent<CanvasGroup>().DOFade(0, 0.5f);

            yield return new WaitForSeconds(0.5f);

            btns[firstGuessIndex].interactable = false;
            btns[secondGuessIndex].interactable = false;

            btns[firstGuessIndex].image.color = new Color(0, 0, 0, 0);
            btns[secondGuessIndex].image.color = new Color(0, 0, 0, 0);

            btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
            btns[secondGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
            

            CheckIfTheGameIsFinished();
        }
        else
        {
            Debug.Log("here");
            missCount++;
            missesTxt.SetText(missCount.ToString() + "/" + missesAllowed.ToString());
            _audioMG.Play("Wrong");


            btns[firstGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
            btns[secondGuessIndex].GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
            
            yield return new WaitForSeconds(0.3f);

            btns[firstGuessIndex].image.sprite = bgImage;
            btns[secondGuessIndex].image.sprite = bgImage;
        }

        yield return new WaitForSeconds(0.5f);

        if (missCount >= missesAllowed)
        {
            //  Game Over
            Debug.Log("Game Over");

            StopTimer();
            GetGameResults(false);

            yield break;
        }

        firstGuess = secondGuess = false;
    }

    void GetGameResults(bool gameWon)
    {
        gameOverPanel.SetActive(true);
        
        int timeBonus;
        int noMissBonus;
        int totalScore;
        
        if (gameWon)
        {
            winLoseTxt.SetText("You Win!");
            levelTxt.SetText("Level " + LevelSelector.matchGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            pairsValueTxt.SetText(pairsMatchedCount.ToString());
            _audioMG.Play("Win");

            timeBonus = Convert.ToInt32(counter) * 100;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            noMissBonus = 0;
            if (missCount < 1)
            {
                noMissBonus = 5000;
            }

            noMissBonusValueTxt.SetText(noMissBonus.ToString());

            totalScore = timeBonus + noMissBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            LevelSelector.matchGameLevel += 1;
            
            if (LevelSelector.matchGameLevel > 10)
            {
                continueBtn.gameObject.SetActive(false);
            }
        }
        else
        {
            winLoseTxt.SetText("You Lose!");
            levelTxt.SetText("Level " + LevelSelector.matchGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            pairsValueTxt.SetText(pairsMatchedCount.ToString());

            _audioMG.Play("Lose");

            timeBonus = 0;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            noMissBonus = 0;
            noMissBonusValueTxt.SetText(noMissBonus.ToString());

            totalScore = timeBonus + noMissBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            continueBtn.gameObject.SetActive(false);
            restartBtnGameOver.gameObject.SetActive(true);
        }

        PlayerPrefs.SetInt(PairGameScore, PlayerPrefs.GetInt(PairGameScore) + totalScore);
    }

    void CheckIfTheGameIsFinished()
    {
        countCorrectGuesses++;

        if (countCorrectGuesses == gameGuesses)
        {
            Debug.Log("Game is Finished");
            Debug.Log($"It took you {countGuesses} guesses to finish the game");

            StopTimer();
            GetGameResults(true);

        }
    }

    void Shuffle(List<Sprite> list)
    {
        if (btns.Count % 2 != 0)
        {
            Debug.Log("odd");
            //  change picture of last btn image and add a bool to reset all matched pairs if selected
            gamePuzzles[btns.Count - 1] = skullTileImage;
            btns[btns.Count - 1].GetComponent<PuzzleButton>().isSkullTile = true;
        }
        else
        {
            Debug.Log("even");
        }

        for (int i = 0; i < list.Count; i++)
        {
            Sprite temp = list[i];
            int randomIndex = UnityEngine.Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    IEnumerator ShowAllTiles()
    {
        foreach (Button btn in btns)
        {
            btn.GetComponent<RectTransform>().DORotate(new Vector3(0, 180, 0), 1f, RotateMode.LocalAxisAdd);
        }

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < gamePuzzles.Count; i++)
        {
            btns[i].image.sprite = gamePuzzles[i];
        }

        if (pairLevel < 6)
        {
            yield return new WaitForSeconds(5f);
        }
        else
        {
            yield return new WaitForSeconds(10f);
        }

        foreach (Button btn in btns)
        {
            btn.GetComponent<RectTransform>().DORotate(new Vector3(0, -180, 0), 1f, RotateMode.LocalAxisAdd);
        }

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < gamePuzzles.Count; i++)
        {
            btns[i].image.sprite = bgImage;
        }

        canSelect = true;

        StartTimer(alottedTime);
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
            musicOffBtn.gameObject.SetActive(false); MusicSource.mute = false;
        }
        else
        {
            musicBool = false;
            musicOnBtn.gameObject.SetActive(false);
            musicOffBtn.gameObject.SetActive(true); MusicSource.mute = true;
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
            PlayerPrefs.SetInt("Music", 1); MusicSource.mute = false;
        }
        else
        {
            PlayerPrefs.SetInt("Music", 0);  MusicSource.mute = true;
        }
    }
    public AudioSource MusicSource;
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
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


    void Continue()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(2);
    }


    #region Extra Functions
    [ContextMenu("Show All Tile Faces")]
    public void ShowAllTileFaces()
    {
        for (int i = 0; i < btns.Count; i++)
        {
            btns[i].image.sprite = gamePuzzles[i];
        }
    }

    public void BackToHomeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    #endregion
}
