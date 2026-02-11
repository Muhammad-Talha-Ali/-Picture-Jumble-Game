using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;

public class RevealGameManager : MonoBehaviour
{
    [SerializeField] MyPowerUpManager powerUpManagerInstance;
    [SerializeField] BallManager ballManagerInstance;
    [SerializeField] PaddleScript paddleScriptInstance;
    [SerializeField] BlackTilesRowManager blackTilesRowManagerInstance;

    private AudioManager _audioMG;
    public int revealGameLevel;

    public int lives = 3;

    //[Header("Ball related")]
    //[SerializeField] BallScript ballScriptInstance;

    //public GameObject ballPrefab;

    //public List<GameObject> ballsList = new List<GameObject>();
    //public int ballCount = 1;

    [Header("BG images")]
    public SpriteRenderer bgImage;
    public List<Sprite> BgImages;

    [Header("Levels List")]
    [SerializeField] List<Level> levelsList = new List<Level>();

    [SerializeField] List<BrickScript> bricksList = new List<BrickScript>();
    public int bricksCount;
    public int score = 0;

    private int bricksDestroyedCount;



    public bool isSticky = false;
    private bool _isGameOver;
    private bool _isGameRunning;
    private bool _isKeyActive;

    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject restartPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;

    [Header("Carpet Bomb")]
    [SerializeField] GameObject carpetBombPrefab;
    [SerializeField] List<GameObject> carpetBombList = new List<GameObject>();
    [Space]
    //[SerializeField] Transform carpetTransform;
    [SerializeField] Transform bomb1Transform;
    [SerializeField] Transform bomb2Transform;
    [SerializeField] Transform bomb3Transform;
    [SerializeField] Transform bomb4Transform;
    [SerializeField] Transform bomb5Transform;
    [SerializeField] Transform bomb6Transform;
    [SerializeField] Transform bomb7Transform;
    [SerializeField] Transform bomb8Transform;
    [SerializeField] Transform bomb9Transform;

    [Header("Level Warp")]
    [SerializeField] GameObject levelWarpObject;
    public bool levelWarpObtained = false;

    [Space]
    [SerializeField] Button magicTileBtn;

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
    [SerializeField] TMP_Text livesTxt;
    [SerializeField] TMP_Text livesValueTxt;
    [SerializeField] TMP_Text scoresValueTxt;

    [SerializeField] Button restartBtn;

    [Header("Timer Related Objects")]
    [SerializeField] TMP_Text timerValueTxt;

    private bool isTimerRunning;
    float counter;
    float alottedTime;

    [Header("Game Over Panel Related Objects")]
    [SerializeField] TMP_Text levelTxt;
    [SerializeField] TMP_Text winLoseTxt;
    [SerializeField] TMP_Text timeAllotedValueTxt;
    [SerializeField] TMP_Text timeFinishedValueTxt;
    [SerializeField] TMP_Text blocksDestroyedValueTxt;
    [SerializeField] TMP_Text warpLevelTxt;
    [SerializeField] TMP_Text warpLevelValueTxt;
    [SerializeField] TMP_Text timeBonusValueTxt;
    [SerializeField] TMP_Text blockBonusValueTxt;
    [SerializeField] TMP_Text totalScoreValueTxt;

    [SerializeField] Button continueBtn;
    [SerializeField] Button restartBtnGameOver;

    string RevealGameScore = "RevealGameScore";





    public bool gameOver
    {
        get { return _isGameOver; }
        set { _isGameOver = value; }
    }

    public bool isGameRunning { get => _isGameRunning; set => _isGameRunning = value; }

    public bool isKeyActive
    {
        get { return _isKeyActive; }
        set { _isKeyActive = value; }
    }


    //public List<BallScript> _ballList
    //{
    //    get { return ballsList; }
    //    set { ballsList = value; }
    //}


    private void Awake()
    {
        _audioMG = GetComponent<AudioManager>();
    }

    void Start()
    {
        livesValueTxt.SetText(lives.ToString());
        GetLevelInfo();
        scoreValueTxt.SetText(PlayerPrefs.GetInt(RevealGameScore).ToString());
        MethodSubscriber();

        powerUpManagerInstance.OnPuzzlePieceEvent += PuzzlePieceObtained;
        powerUpManagerInstance.OnKeyEvent += KeyObtained;

        //  set back ground image
        int rand = Random.Range(0, 76);
        bgImage.sprite = BgImages[rand];
        //bgImage.material.mainTexture = MainMenuManager.customTexture;
        bgImage.size = Vector2.one;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ballManagerInstance.LaunchBall();

            paddleScriptInstance.FireLaser();
        }
    }

    void GetLevelInfo()
    {
        revealGameLevel = LevelSelector.revealGameLevel;
        levelNumberTxt.SetText($"Level {revealGameLevel}");
        if (!MainMenuManager.isPlayingChallenge)
        {
            if (revealGameLevel < 11)
            {
                levelsList[revealGameLevel - 1].gameObject.SetActive(true);
                bricksCount = GameObject.FindGameObjectsWithTag(TagClass.Brick).Length;
            }
            else
            {
                levelsList[10].gameObject.SetActive(true);
                GameObject[] activeBricks = GameObject.FindGameObjectsWithTag(TagClass.Brick);
                //activeBricks = (GameObject[])activeBricks.Where(x => x.activeInHierarchy);
                var Bricks = activeBricks.Where(x => x.activeInHierarchy).ToList();
                bricksCount = Bricks.Count;
            }
        }

        switch (revealGameLevel)
        {
            case 1:
                alottedTime = 120;
                break;
            case 2:
                alottedTime = 180;
                break;
            case 3:
                alottedTime = 210;
                break;
            case 4:
                alottedTime = 240;
                break;
            case 5:
                alottedTime = 270;
                break;
            case 6:
                alottedTime = 300;
                break;
            case 7:
                alottedTime = 330;
                break;
            case 8:
                alottedTime = 360;
                break;
            case 9:
                alottedTime = 390;
                break;
            case 10:
                alottedTime = 420;
                break;
            default:
                alottedTime = 450;
                break;

        }
        if (revealGameLevel > 10)
        {
            GameObject[] activeBricks = GameObject.FindGameObjectsWithTag(TagClass.Brick);
            //activeBricks = (GameObject[])activeBricks.Where(x => x.activeInHierarchy);
            var Bricks = activeBricks.Where(x => x.activeInHierarchy).ToList();
            bricksCount = Bricks.Count;
        }
        StartTimer(alottedTime);
        _audioMG.Play(string.Concat("Track", Random.Range(1, 4)));
        _audioMG.audioSource.loop = true;
    }

    void MethodSubscriber()
    {
        magicTileBtn.onClick.AddListener(CallMagicTileMethod);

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

        continueBtn.onClick.AddListener(Continue);
        restartBtnGameOver.onClick.AddListener(RestartLevel);
        restartBtn.onClick.AddListener(RestartLevel);
    }

    public void LevelCompletedSuccessfully()
    {
        StopTimer();
        //GetGameResults(true);
        StartCoroutine(LevelCompleteCoroutine());
    }

    public void Hit(BrickScript brick)
    {
        score += brick.points;
        scoresValueTxt.SetText(score.ToString());
        // _audioMG.Play("StandardHit");
    }

    public void LivesChanger()
    {
        //  check if lives are remaining, if yes, continue, if no, GAME OVER!
        lives--;
        livesValueTxt.SetText(lives.ToString());
        //_audioMG.Play("Lose");
        if (lives < 2)
        {
            livesValueTxt.color = Color.red;
            livesTxt.color = Color.red;
        }
        if (lives <= 0)
        {
            Debug.Log("GAME OVER! NO MORE LIVES REMAINING...");

            StopTimer();
            GetGameResults(false);
            //ballScriptInstance.GameOver = true;
            gameOver = true;
        }
    }

    public void ActivateMagicTileButton()
    {
        magicTileBtn.interactable = true;
    }
    public void DeactivateMagicTileButton()
    {
        magicTileBtn.interactable = false;
    }

    void CallMagicTileMethod()
    {
        powerUpManagerInstance.MagicTilePowerUp();
    }

    public void AddLife()
    {
        lives += 1;
        livesValueTxt.SetText(lives.ToString());
    }



    public void Sticky()
    {
        isSticky = true;
    }

    public void ActivateCarpetBomb()
    {
        Debug.Log("Carpet Bomb Power Up");
        GameObject b1 = Instantiate(carpetBombPrefab, bomb1Transform.transform.position, bomb1Transform.transform.rotation);
        GameObject b2 = Instantiate(carpetBombPrefab, bomb2Transform.transform.position, bomb2Transform.transform.rotation);
        GameObject b3 = Instantiate(carpetBombPrefab, bomb3Transform.transform.position, bomb3Transform.transform.rotation);
        GameObject b4 = Instantiate(carpetBombPrefab, bomb4Transform.transform.position, bomb4Transform.transform.rotation);
        GameObject b5 = Instantiate(carpetBombPrefab, bomb5Transform.transform.position, bomb5Transform.transform.rotation);
        GameObject b6 = Instantiate(carpetBombPrefab, bomb6Transform.transform.position, bomb6Transform.transform.rotation);
        GameObject b7 = Instantiate(carpetBombPrefab, bomb7Transform.transform.position, bomb7Transform.transform.rotation);
        GameObject b8 = Instantiate(carpetBombPrefab, bomb8Transform.transform.position, bomb8Transform.transform.rotation);
        GameObject b9 = Instantiate(carpetBombPrefab, bomb9Transform.transform.position, bomb9Transform.transform.rotation);

        carpetBombList.Add(b1);
        carpetBombList.Add(b2);
        carpetBombList.Add(b3);
        carpetBombList.Add(b4);
        carpetBombList.Add(b5);
        carpetBombList.Add(b6);
        carpetBombList.Add(b7);
        carpetBombList.Add(b8);
        carpetBombList.Add(b9);
    }

    public void RemoveCBFromList(GameObject bomb)
    {
        carpetBombList.Remove(bomb);
    }

    public void DestroyAllBombsInAir()
    {
        if (carpetBombList.Count > 1)
        {
            foreach (var bombItem in carpetBombList)
            {
                Destroy(bombItem);
            }
            carpetBombList.Clear();
        }
    }

    public void ActivateRubberSheild()
    {
        Debug.Log("Rubber Sheild Power Up");
    }

    public void PuzzlePieceObtained()
    {
        Debug.Log("puzzle piece obtained");
    }

    public void KeyObtained()
    {
        Debug.Log("key obtained");
        isKeyActive = true;
    }

    public void StartLevelWarpCoroutine()
    {
        StartCoroutine(WarpToNextLevel());
    }

    IEnumerator WarpToNextLevel()
    {
        Debug.Log("Level Warp Power Up");
        levelWarpObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        levelWarpObject.SetActive(false);
    }

    public void TurnOffLevelWarp()
    {
        levelWarpObject.SetActive(false);
    }

    public void BrickDestroyed()
    {
        bricksDestroyedCount++;
    }

    IEnumerator LevelCompleteCoroutine()
    {
        yield return new WaitForSeconds(1);

        foreach (var row in blackTilesRowManagerInstance.blackTileRowsList)
        {
            row.FadeOut();
        }

        yield return new WaitForSeconds(5);

        GetGameResults(true);
    }
    void GetGameResults(bool gameWon)
    {
        gameOverPanel.SetActive(true);

        int timeBonus;
        int allBlocksDestroyedBonus;
        int totalScore;
        int levelWarpBonus = 0;

        if (gameWon)
        {
            winLoseTxt.SetText("You Win!");
            levelTxt.SetText("Level " + LevelSelector.revealGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            blocksDestroyedValueTxt.SetText(bricksDestroyedCount.ToString());

            timeBonus = System.Convert.ToInt32(counter) * 100;

            allBlocksDestroyedBonus = 0;
            if (bricksCount == bricksDestroyedCount)
            {
                allBlocksDestroyedBonus = 5000;
            }


            if (levelWarpObtained)
            {
                allBlocksDestroyedBonus = 0;
                timeBonus = 0;
                levelWarpBonus = 10000;
                warpLevelTxt.gameObject.SetActive(true);
                warpLevelValueTxt.gameObject.SetActive(true);
            }

            timeBonusValueTxt.SetText(timeBonus.ToString());
            blockBonusValueTxt.SetText(allBlocksDestroyedBonus.ToString());

            totalScore = timeBonus + allBlocksDestroyedBonus + levelWarpBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            LevelSelector.revealGameLevel += 1;

            //      <-----  commented due to infinite levels    ----->
            //if (LevelSelector.revealGameLevel > 10)
            //{
            //    continueBtn.gameObject.SetActive(false);
            //}
        }
        else
        {
            winLoseTxt.SetText("You Lose!");
            levelTxt.SetText("Level " + LevelSelector.revealGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            blocksDestroyedValueTxt.SetText(bricksDestroyedCount.ToString());

            timeBonus = 0;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            allBlocksDestroyedBonus = 0;
            blockBonusValueTxt.SetText(allBlocksDestroyedBonus.ToString());

            totalScore = timeBonus + allBlocksDestroyedBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            continueBtn.gameObject.SetActive(false);
            restartBtnGameOver.gameObject.SetActive(true);
            _audioMG.Play("GameOver");
        }

        PlayerPrefs.SetInt(RevealGameScore, PlayerPrefs.GetInt(RevealGameScore) + totalScore);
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
    }

    public void ResetTimer()
    {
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
        if(!MainMenuManager.isPlayingChallenge)
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(5);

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
        if (!MainMenuManager.isPlayingChallenge)
        UnityEngine.SceneManagement.SceneManager.LoadScene(3);
        if (MainMenuManager.isPlayingChallenge)
            UnityEngine.SceneManagement.SceneManager.LoadScene(0);

    }
    public void BackToHomeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
    public void left()
    {
        Debug.Log("Leftt");
    }

    [ContextMenu("Test Carpet Bomb")]
    public void TestCarpetBomb()
    {
        ActivateCarpetBomb();
    }
}
