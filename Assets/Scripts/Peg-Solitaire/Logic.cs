using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class Logic : MonoBehaviour
{

    /*
	 * 1 - exist, there is a pin 
	 * 0 - exist, there is not a pin
	 * -1 - not exist
	 */

    public int jumperGameLevel;

    [SerializeField] int[] pinTable = new int[50];

    //If pin can go in direction of
    [SerializeField] int[] up = new int[50]; //0
    [SerializeField] int[] down = new int[50]; //1
    [SerializeField] int[] left = new int[50]; //2
    [SerializeField] int[] right = new int[50]; //3


    public Sprite ON;
    public Sprite OFF;
    private AudioManager _audioMG;

    EventSystem eventSystem;
    [SerializeField] GameObject[] listOfPins = new GameObject[49];
    [SerializeField] List<GameObject> highlightPins = new List<GameObject>();
    public Text highScore;

    int pinChecked;
    int actualScore;

    //	mine
    private int jumpsCounter = 0;


    [Header("BG images")]
    public RawImage rawPreviewImage;
    public Image bgImage;
    public List<Sprite> BgImages;
    public List<GameObject> blackTiles;


    [Header("Panels")]
    //[SerializeField] GameObject pausePanel;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject restartPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;

    [Header("Buttons")]
    [SerializeField] Button pauseGameButton;
    [SerializeField] Button magicTileButton;

    [Space]
    [SerializeField] TMP_Text magicTileTxt;

    private bool mTileActivated;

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
    [SerializeField] TMP_Text levelNumberTxt;
    [SerializeField] TMP_Text scoreValueTxt;
    [SerializeField] TMP_Text jumpsTxt;
    //[SerializeField] TMP_Text missesTxt;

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
    [SerializeField] TMP_Text jumpsValueTxt;
    [SerializeField] TMP_Text timeBonusValueTxt;
    [SerializeField] TMP_Text movesBonusValueTxt;
    [SerializeField] TMP_Text totalScoreValueTxt;

    [SerializeField] Button continueBtn;
    [SerializeField] Button restartBtnGameOverPanel;

    string JumperGameScore = "JumperGameScore";

    void Start()
    {
        _audioMG = GetComponent<AudioManager>();
       /* _audioMG.Play("Track1"); _audioMG.audioSource.loop = true;*/
        actualScore = 32;
        if (!PlayerPrefs.HasKey("highScore"))
        {
            PlayerPrefs.SetInt("highScore", 32);
        }
        highScore.GetComponent<Text>().text = "Best: " + PlayerPrefs.GetInt("highScore").ToString() + "\n" + "Actual: " + actualScore.ToString();
        eventSystem = EventSystem.current;

        pinChecked = -1;

        //	for finding all the board pieces
        for (int i = 0; i < 49; i++)
        {

            if (GameObject.Find("" + i))
            {
                listOfPins[i] = GameObject.Find("" + i);
            }
        }

        GetGameLevelInfo();

        if (!MainMenuManager.useCustomTexture)
        {
            //  set back ground image
            int rand = Random.Range(0, 76);
            bgImage.gameObject.SetActive(true);
            bgImage.sprite = BgImages[rand];
            //bgImage.size = Vector2.one;
        }
        else
        {
            rawPreviewImage.gameObject.SetActive(true);
            rawPreviewImage.texture = MainMenuManager.customTexture;
        }


        scoreValueTxt.SetText(PlayerPrefs.GetInt(JumperGameScore).ToString());
        MethodSubscriber();
        continueBtn.onClick.AddListener(Continue);
        restartBtnGameOverPanel.onClick.AddListener(RestartLevel);
        restartBtn.onClick.AddListener(RestartLevel);

    } // < START

    void MethodSubscriber()
    {
        magicTileButton.onClick.AddListener(ActivateMagicTile);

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
    }

    void GetGameLevelInfo()
    {
        #region default use case
        /*
		//Placing pins in table
		for (int i = 0; i < 49; i++) {
			if (i == 0 || i == 1 || i == 5 || i == 6 ||
			    i == 7 || i == 8 || i == 12 || i == 13 ||
			    i == 35 || i == 36 || i == 40 || i == 41 ||
			    i == 42 || i == 43 || i == 47 || i == 48) {
				pinTable [i] = -1;
			} else {
				pinTable [i] = 1;
			}
		}
		pinTable [24] = 0;
		
        //listOfPins [25].SetActive (false);	//	already commented

        listOfPins[24].GetComponent<Image>().sprite = OFF;

        //Directions
        for (int i = 0; i < 49; i++) {
			
			//UP
			if (i == 2 || i == 3 || i == 4 || i == 9 || i == 10 || i == 11 || i == 14 || i == 15 || i == 19 || i == 20 || i == 21 || i == 22 || i == 26 || i == 27) {
				up [i] = 0;
			} else {
				up [i] = 1;
			}

			//DOWN
			if (i == 21 || i == 22 || i == 26 || i == 27 || i == 28 || i == 29 || i == 33 || i == 34 || i == 37 || i == 38 || i == 39 || i == 44 || i == 45 || i == 46) {
				down [i] = 0;
			} else {
				down [i] = 1;
			}

			//LEFT
			if (i == 2 || i == 3 || i == 9 || i == 10 || i == 14 || i == 15 || i == 21 || i == 22 || i == 28 || i == 29 || i == 37 || i == 38 || i == 44 || i == 45) {
				left [i] = 0;
			} else {
				left [i] = 1;
			}

			//RIGHT
			if (i == 3 || i == 4 || i == 10 || i == 11 || i == 19 || i == 20 || i == 26 || i == 27 || i == 33 || i == 34 || i == 38 || i == 39 || i == 45 || i == 46) {
				right [i] = 0;
			} else {
				right [i] = 1;
			}
			
		}
		*/
        #endregion

        //Debug.Log($"game level -> {jumperGameLevel}");
        //gameLevel = 2;
        //Debug.Log($"game level -> {jumperGameLevel}");
        jumperGameLevel = LevelSelector.jumperGameLevel;
        levelNumberTxt.SetText("Level " + jumperGameLevel.ToString());

        levelNumberTxt.SetText($"Level {jumperGameLevel}");

        var tmpColour = Color.white;

        switch (jumperGameLevel)
        {
            
            case 1:
                Debug.Log("In case 1");
                for (int i = 0; i < 49; i++)
                {
                    if (i == 17 || i == 24 || i == 25 || i == 31 || i == 32)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 10 || i == 16 || i == 18 || i == 23 || i == 26 || i == 30 || i == 33 || i == 38 || i == 39)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 30;
                break;

            case 2:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 17 || i == 18 || i == 24 || i == 25 || i == 30 || i == 31)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 10 || i == 11 || i == 16 || i == 19 || i == 23 || i == 26 || i == 29 || i == 32 || i == 37 || i == 38)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 40;
                break;

            case 3:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 16 || i == 17 || i == 19 || i == 25 || i == 30 || i == 32 || i == 33)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 9 || i == 10 || i == 12 || i == 15 || i == 18 || i == 20 || i == 23 || i == 24 || i == 26 || i == 29 || i == 31 || i == 34 || i == 37 || i == 39 || i == 40)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 50;
                break;

            case 4:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 16 || i == 17 || i == 19 || i == 23 || i == 26 || i == 31 || i == 32 || i == 33)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 9 || i == 10 || i == 12 || i == 15 || i == 18 || i == 20 || i == 22 || i == 24 || i == 25 || i == 27 || i == 30 || i == 34 || i == 38 || i == 39 || i == 40)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 60;
                break;

            case 5:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 16 - 7 || i == 17 - 7 || i == 18 - 7 || i == 19 - 7 || i == 24 - 7 || i == 25 - 7 || i == 31 - 7 || i == 32 - 7 || i == 40 - 7)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 3 || i == 9 || i == 10 || i == 11 || i == 12 || i == 15 || i == 20 || i == 23 || i == 26 || i == 30 || i == 33 || i == 38 || i == 39 || i == 41 || i == 47)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 70;
                break;

            case 6:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 16 || i == 18 || i == 19 || i == 23 || i == 24 || i == 26 || i == 31 || i == 32 || i == 38 || i == 39)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 8 || i == 9 || i == 10 || i == 11 || i == 12 || i == 13 || i == 15 || i == 17 || i == 20 || i == 22 || i == 25 || i == 27 || i == 30 || i == 33 || i == 37 || i == 40 || i == 45 || i == 46)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 80;
                break;

            case 7:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 15 || i == 16 || i == 18 || i == 24 || i == 29 || i == 30 || i == 32 || i == 33 || i == 37 || i == 39 || i == 40)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 8 || i == 9 || i == 10 || i == 11 /*|| i == 12 || i == 13*/ || i == 14 || i == 17 || i == 19 || i == 22 || i == 23 || i == 25 || i == 26 || i == 27 || i == 28 || i == 31 || i == 34 || i == 36 || i == 38 || i == 41 || i == 44 || i == 46 || i == 47)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 90;
                break;

            case 8:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 15 || i == 17 || i == 22 || i == 24 || i == 25 || i == 26 || i == 30 || i == 31 || i == 32 || i == 36 || i == 37 || i == 39)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 8 /*|| i == 9*/ || i == 10 /*|| i == 11 || i == 12 || i == 13*/ || i == 14 || i == 16 || i == 18 || i == 19 || i == 21 || i == 23 || i == 27 || i == 29 || i == 33 || i == 35 || i == 38 || i == 40 || i == 43 || i == 44 || i == 46/* || i == 44 || i == 46 || i == 47*/)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 100;
                break;

            case 9:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 10 || i == 11 || i == 15 || i == 16 || i == 18 || i == 19 || i == 22 || i == 24 || i == 26 || i == 30 || i == 32 || i == 37 || i == 38)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 8 /*|| i == 9*/ || i == 10 /*|| i == 11 || i == 12 || i == 13*/ || i == 14 || i == 16 || i == 18 || i == 19 || i == 21 || i == 23 || i == 27 || i == 29 || i == 33 || i == 35 || i == 38 || i == 40 || i == 43 || i == 44 || i == 46/* || i == 44 || i == 46 || i == 47*/)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 120;
                break;

            case 10:
                for (int i = 0; i < 49; i++)
                {
                    if (i == 0 || i == 3 || i == 4 || i == 5 || i == 7 || i == 8 || i == 9 || i == 11 || i == 12 || i == 15 || i == 17 || i == 18 || i == 23 || i == 28 || i == 29 || i == 31 || i == 32 || i == 33 || i == 35 || i == 40)
                    {
                        pinTable[i] = 1;
                        listOfPins[i].GetComponent<Image>().sprite = ON;
                    }
                    else
                    {
                        pinTable[i] = 0;
                        listOfPins[i].GetComponent<Image>().sprite = OFF;
                        tmpColour = listOfPins[i].GetComponent<Image>().color;
                        tmpColour.a = 0.0f;
                        listOfPins[i].GetComponent<Image>().color = tmpColour;
                    }

                    //if (i == 8 /*|| i == 9*/ || i == 10 /*|| i == 11 || i == 12 || i == 13*/ || i == 14 || i == 16 || i == 18 || i == 19 || i == 21 || i == 23 || i == 27 || i == 29 || i == 33 || i == 35 || i == 38 || i == 40 || i == 43 || i == 44 || i == 46/* || i == 44 || i == 46 || i == 47*/)
                    //{
                    //	pinTable[i] = 0;
                    //	listOfPins[i].GetComponent<Image>().sprite = OFF;
                    //}
                }
                alottedTime = 160;
                break;
        }

        //Directions
        for (int i = 0; i < 49; i++)
        {

            //UP
            if (i == 10 || i == 18)
            {
                up[i] = 1/*0*/;
            }
            else
            {
                up[i] = 1;
            }

            //DOWN
            if (i == 38 || i == 39)
            {
                down[i] = 1/*0*/;
            }
            else
            {
                down[i] = 1;
            }

            //LEFT
            if (i == 17 || i == 16 || i == 23 || i == 24 || i == 30 || i == 31)
            {
                left[i] = 1/*0*/;
            }
            else
            {
                left[i] = 1;
            }

            //RIGHT
            if (i == 18 || i == 25 || i == 26 || i == 32 || i == 33)
            {
                right[i] = 1/*0*/;
            }
            else
            {
                right[i] = 1;
            }

        }

        #region Test
        /*
		for (int i = 0; i < 49; i++)
		{
			if (i == 17 || i == 24 || i == 25 || i == 31 ||
				i == 32)
			{
				pinTable[i] = 1;
				listOfPins[i].GetComponent<Image>().sprite = ON;
			}
			else
			{
				pinTable[i] = -1;
				listOfPins[i].GetComponent<Image>().sprite = OFF;
			}

			if (i == 10 || i == 16 || i == 18 || i == 23 || i == 26 || i == 30 || i == 33 || i == 38 || i == 39)
			{
				pinTable[i] = 0;
				listOfPins[i].GetComponent<Image>().sprite = OFF;
			}
		}

		//Directions
		for (int i = 0; i < 49; i++)
		{

			//UP
			if (i == 10 || i == 18)
			{
				up[i] = 0;
			}
			else
			{
				up[i] = 1;
			}

			//DOWN
			if (i == 38 || i == 39)
			{
				down[i] = 0;
			}
			else
			{
				down[i] = 1;
			}

			//LEFT
			if (i == 17 || i == 16 || i == 23 || i == 24 || i == 30 || i == 31)
			{
				left[i] = 0;
			}
			else
			{
				left[i] = 1;
			}

			//RIGHT
			if (i == 18 || i == 25 || i == 26 || i == 32 || i == 33)
			{
				right[i] = 0;
			}
			else
			{
				right[i] = 1;
			}

		}
		*/
        #endregion

        StartTimer(alottedTime);
    }


    void Update()
    {
        if (PlayerPrefs.GetInt("highScore") >= actualScore)
        {
            PlayerPrefs.SetInt("highScore", actualScore);
        }
        highScore.GetComponent<Text>().text = "Best: " + PlayerPrefs.GetInt("highScore").ToString() + "\n" + "Actual: " + actualScore.ToString();

        if (Input.GetKey("escape"))
            Application.Quit();
        if (Input.GetMouseButtonDown(0))
        {
            

            if (EventSystem.current.currentSelectedGameObject == null)
            {

            }
            else
            {
                var tmpColour = Color.white;
                foreach (GameObject g in highlightPins)
                {
                    
                    tmpColour.a = 0.0f;
                    g.GetComponent<Image>().color = tmpColour;
                }
                highlightPins.Clear();

                if (EventSystem.current.currentSelectedGameObject.GetComponent<Image>().sprite == ON)
                {
                    _audioMG.Play("Pick1");
                    Debug.Log("Pin: " + pinChecked);
                    pinChecked = int.Parse(EventSystem.current.currentSelectedGameObject.name);
                    Debug.Log("Pin: " + pinChecked);
                    tmpColour = Color.blue;
                    tmpColour.a = 0.5f;

                    //Check possible moves to highlight
                    if (pinChecked - 2 >= 0)
                    {
                        if (pinTable[pinChecked - 2] == 0 && pinTable[pinChecked - 1] == 1)
                        {
                            //Left
                            listOfPins[pinChecked - 2].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked - 2].gameObject);
                        }
                    }

                    if (pinChecked + 2 <= pinTable.Length - 1)
                    {
                        if (pinTable[pinChecked + 2] == 0 && pinTable[pinChecked + 1] == 1)
                        {
                            //Right
                            listOfPins[pinChecked + 2].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked + 2].gameObject);
                        }
                    }

                    if (pinChecked - 14 >= 0)
                    {
                        if (pinTable[pinChecked - 14] == 0 && pinTable[pinChecked - 7] == 1)
                        {
                            //UP
                            listOfPins[pinChecked - 14].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked - 14].gameObject);
                        }
                    }

                    if (pinChecked + 14 <= pinTable.Length - 1)
                    {
                        if (pinTable[pinChecked + 14] == 0 && pinTable[pinChecked + 7] == 1)
                        {
                            //Down
                            listOfPins[pinChecked + 14].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked + 14].gameObject);
                        }
                    }

                    if (pinChecked - 12 >= 0)
                    {
                        if (pinTable[pinChecked - 12] == 0 && pinTable[pinChecked - 6] == 1)
                        {
                            //Up Left
                            listOfPins[pinChecked - 12].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked - 12].gameObject);
                        }
                    }

                    if (pinChecked + 12 <= pinTable.Length - 1)
                    {
                        if (pinTable[pinChecked + 12] == 0 && pinTable[pinChecked + 6] == 1)
                        {
                            //Down Left
                            listOfPins[pinChecked + 12].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked + 12].gameObject);
                        }
                    }

                    if (pinChecked + 16 <= pinTable.Length - 1)
                    {
                        if (pinTable[pinChecked + 16] == 0 && pinTable[pinChecked + 8] == 1)
                        {
                            //Down Right
                            listOfPins[pinChecked + 16].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked + 16].gameObject);
                        }
                    }

                    if (pinChecked - 16 >= 0)
                    {
                        if (pinTable[pinChecked - 16] == 0 && pinTable[pinChecked - 8] == 1)
                        {
                            //Up RIGHT
                            listOfPins[pinChecked - 16].gameObject.GetComponent<Image>().color = tmpColour;
                            highlightPins.Add(listOfPins[pinChecked - 16].gameObject);
                        }
                    }


                }
                else if (EventSystem.current.currentSelectedGameObject.GetComponent<Image>().sprite == OFF)
                {
                    int pinPlace = int.Parse(EventSystem.current.currentSelectedGameObject.name);
                    if (pinChecked != -1)
                    {
                        if (!mTileActivated)
                        {
                            if (pinChecked - 2 == pinPlace)
                            { //Lewo
                                movePin(pinChecked, 2);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 2 == pinPlace)
                            {
                                movePin(pinChecked, 3);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 14 == pinPlace)
                            {
                                movePin(pinChecked, 0);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 14 == pinPlace)
                            {
                                movePin(pinChecked, 1);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 12 == pinPlace)
                            {
                                movePin(pinChecked, 4);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 16 == pinPlace)
                            {
                                movePin(pinChecked, 5);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 12 == pinPlace)
                            {
                                movePin(pinChecked, 6);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 16 == pinPlace)
                            {
                                movePin(pinChecked, 7);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                        }
                        else
                        {
                            if (pinChecked - 3 == pinPlace)
                            { //Lewo
                                movePin(pinChecked, 2);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 3 == pinPlace)
                            {
                                movePin(pinChecked, 3);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 21 == pinPlace)
                            {
                                movePin(pinChecked, 0);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 21 == pinPlace)
                            {
                                movePin(pinChecked, 1);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 18 == pinPlace)
                            {
                                movePin(pinChecked, 4);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked - 24 == pinPlace)
                            {
                                movePin(pinChecked, 5);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 18 == pinPlace)
                            {
                                movePin(pinChecked, 6);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                            else if (pinChecked + 24 == pinPlace)
                            {
                                movePin(pinChecked, 7);
                                EventSystem.current.SetSelectedGameObject(null);
                            }
                        }
                    }

                }

            }
        }
    }



    public void movePin(int pinNumber, int direction) //0 - up, 1 - down, 2 - left, 3 - right, 4 - diagonal right up, 5 - diagonal left up, 6 - diagonal left down, 7 - diagonal right down
    {

        if (pinTable[pinNumber] == 1)
        { //If pin exist
            
            switch (direction)
            {
                case 0:
                    if (up[pinNumber] == 1)
                    {
                        //Can go up?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber - 7] == 1)
                            {

                                //Is there pin in the middle of ?

                                Debug.Log(pinTable[pinNumber - 14]);
                                if (pinTable[pinNumber - 14] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    //blackTiles[pinNumber].SetActive(false);

                                    pinTable[pinNumber - 14] = 1;
                                    listOfPins[pinNumber - 14].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 14].GetComponent<Image>().color = Color.white;
                                    blackTiles[pinNumber - 14].SetActive(true);

                                    pinTable[pinNumber - 7] = 0;
                                    listOfPins[pinNumber - 7].GetComponent<Image>().sprite = OFF;
                                    //listOfPins[pinNumber - 7].GetComponent<Image>().color = Color.black;
                                    listOfPins[pinNumber - 7].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber - 7].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");

                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber - 7] == 1 || pinTable[pinNumber - 14] == 1)
                            {
                                //Is there pin in the middle of ?

                                if (pinTable[pinNumber - 21] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;
                                    //blackTiles[pinNumber].SetActive(false);

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber - 7] == 1)
                                    {
                                        pinTable[pinNumber - 7] = 0;
                                        listOfPins[pinNumber - 7].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber - 7].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber - 7].GetComponent<Image>().color = tempColour;
                                        blackTiles[pinNumber - 7].SetActive(false);
                                    }
                                    if (pinTable[pinNumber - 14] == 1)
                                    {
                                        pinTable[pinNumber - 14] = 0;
                                        listOfPins[pinNumber - 14].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber - 14].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber - 14].GetComponent<Image>().color = tempColour;
                                        blackTiles[pinNumber - 14].SetActive(false);
                                    }
                                    pinTable[pinNumber - 21] = 1;
                                    listOfPins[pinNumber - 21].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 21].GetComponent<Image>().color = Color.white;
                                    blackTiles[pinNumber - 21].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }

                    }
                    break;

                case 1:
                    if (down[pinNumber] == 1)
                    {
                        //Can go down?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber + 7] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 14] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    //blackTiles[pinNumber].SetActive(false);

                                    pinTable[pinNumber + 14] = 1;
                                    listOfPins[pinNumber + 14].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 14].GetComponent<Image>().color = Color.white;
                                    blackTiles[pinNumber + 14].SetActive(true);

                                    pinTable[pinNumber + 7] = 0;
                                    listOfPins[pinNumber + 7].GetComponent<Image>().sprite = OFF;
                                    //listOfPins[pinNumber + 7].GetComponent<Image>().color = Color.black;
                                    listOfPins[pinNumber + 7].GetComponent<Image>().color = tempColour;
                                    blackTiles[pinNumber + 7].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }

                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber + 7] == 1 || pinTable[pinNumber + 14] == 1)
                            {
                                //Is there pin in the middle of ?

                                if (pinTable[pinNumber + 21] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber + 7] == 1)
                                    {
                                        pinTable[pinNumber + 7] = 0;
                                        listOfPins[pinNumber + 7].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber + 7].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber + 7].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 7].SetActive(false);
                                    }
                                    if (pinTable[pinNumber + 14] == 1)
                                    {
                                        pinTable[pinNumber + 14] = 0;
                                        listOfPins[pinNumber + 14].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber + 14].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber + 14].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 14].SetActive(false);
                                    }
                                    pinTable[pinNumber + 21] = 1;
                                    listOfPins[pinNumber + 21].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 21].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 21].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 2:
                    if (left[pinNumber] == 1)
                    {
                        //Can go left?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber - 1] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 2] == 0)
                                {
                                    //Is place where i want to go empty?
                                    Debug.Log("In left");
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber - 2] = 1;
                                    listOfPins[pinNumber - 2].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 2].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 2].SetActive(true);

                                    pinTable[pinNumber - 1] = 0;
                                    listOfPins[pinNumber - 1].GetComponent<Image>().sprite = OFF;
                                    //listOfPins[pinNumber - 1].GetComponent<Image>().color = Color.black;
                                    listOfPins[pinNumber - 1].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber - 1].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber - 1] == 1 || pinTable[pinNumber - 2] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 3] == 0)
                                {
                                    //Is place where i want to go empty?
                                    Debug.Log("In left");
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber - 1] == 1)
                                    {
                                        pinTable[pinNumber - 1] = 0;
                                        listOfPins[pinNumber - 1].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber - 1].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber - 1].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 1].SetActive(false);
                                    }
                                    if (pinTable[pinNumber - 2] == 1)
                                    {
                                        pinTable[pinNumber - 2] = 0;
                                        listOfPins[pinNumber - 2].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber - 2].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber - 2].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 2].SetActive(false);
                                    }
                                    pinTable[pinNumber - 3] = 1;
                                    listOfPins[pinNumber - 3].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 3].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 3].SetActive(true);


                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 3:
                    if (right[pinNumber] == 1)
                    {
                        //Can go right?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber + 1] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 2] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber + 2] = 1;
                                    listOfPins[pinNumber + 2].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 2].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 2].SetActive(true);

                                    pinTable[pinNumber + 1] = 0;
                                    listOfPins[pinNumber + 1].GetComponent<Image>().sprite = OFF;
                                    //listOfPins[pinNumber + 1].GetComponent<Image>().color = Color.black;
                                    listOfPins[pinNumber + 1].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber + 1].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber + 1] == 1 || pinTable[pinNumber + 2] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 3] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber + 1] == 1)
                                    {
                                        pinTable[pinNumber + 1] = 0;
                                        listOfPins[pinNumber + 1].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber + 1].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber + 1].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 1].SetActive(false);
                                    }
                                    if (pinTable[pinNumber + 2] == 1)
                                    {
                                        pinTable[pinNumber + 2] = 0;
                                        listOfPins[pinNumber + 2].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber + 2].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber + 2].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 2].SetActive(false);
                                    }
                                    pinTable[pinNumber + 3] = 1;
                                    listOfPins[pinNumber + 3].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 3].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 3].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 4:
                    if (right[pinNumber] == 1)
                    {
                        //Can go diagonal right up?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber - 6] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 12] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber - 12] = 1;
                                    listOfPins[pinNumber - 12].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 12].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 12].SetActive(true);

                                    pinTable[pinNumber - 6] = 0;
                                    listOfPins[pinNumber - 6].GetComponent<Image>().sprite = OFF;
                                    //listOfPins[pinNumber - 6].GetComponent<Image>().color = Color.black;
                                    listOfPins[pinNumber - 6].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber - 6].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber - 6] == 1 || pinTable[pinNumber - 12] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 18] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber - 6] == 1)
                                    {
                                        pinTable[pinNumber - 6] = 0;
                                        listOfPins[pinNumber - 6].GetComponent<Image>().sprite = OFF;
                                        //listOfPins[pinNumber - 6].GetComponent<Image>().color = Color.black;
                                        listOfPins[pinNumber - 6].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 6].SetActive(false);
                                    }
                                    if (pinTable[pinNumber - 12] == 1)
                                    {
                                        pinTable[pinNumber - 12] = 0;
                                        listOfPins[pinNumber - 12].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber - 12].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 12].SetActive(false);
                                    }
                                    pinTable[pinNumber - 18] = 1;
                                    listOfPins[pinNumber - 18].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 18].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 18].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 5:
                    if (right[pinNumber] == 1)
                    {
                        //Can go diagonal left up?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber - 8] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 16] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber - 16] = 1;
                                    listOfPins[pinNumber - 16].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 16].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 16].SetActive(true);

                                    pinTable[pinNumber - 8] = 0;
                                    listOfPins[pinNumber - 8].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber - 8].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber - 8].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber - 8] == 1 || pinTable[pinNumber - 16] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber - 24] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber - 8] == 1)
                                    {
                                        pinTable[pinNumber - 8] = 0;
                                        listOfPins[pinNumber - 8].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber - 8].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 8].SetActive(false);
                                    }
                                    if (pinTable[pinNumber - 16] == 1)
                                    {
                                        pinTable[pinNumber - 16] = 0;
                                        listOfPins[pinNumber - 16].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber - 16].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber - 16].SetActive(false);
                                    }
                                    pinTable[pinNumber - 24] = 1;
                                    listOfPins[pinNumber - 24].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber - 24].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber - 24].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 6:
                    if (right[pinNumber] == 1)
                    {
                        //Can go diagonal left down?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber + 6] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 12] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber + 12] = 1;
                                    listOfPins[pinNumber + 12].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 12].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 12].SetActive(true);

                                    pinTable[pinNumber + 6] = 0;
                                    listOfPins[pinNumber + 6].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber + 6].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber + 6].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber + 6] == 1 || pinTable[pinNumber + 12] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 18] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber + 6] == 1)
                                    {
                                        pinTable[pinNumber + 6] = 0;
                                        listOfPins[pinNumber + 6].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber + 6].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 6].SetActive(false);
                                    }
                                    if (pinTable[pinNumber + 12] == 1)
                                    {
                                        pinTable[pinNumber + 12] = 0;
                                        listOfPins[pinNumber + 12].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber + 12].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 12].SetActive(false);
                                    }
                                    pinTable[pinNumber + 18] = 1;
                                    listOfPins[pinNumber + 18].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 18].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 18].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

                case 7:
                    if (right[pinNumber] == 1)
                    {
                        //Can go diagonal right down?
                        if (!mTileActivated)
                        {
                            if (pinTable[pinNumber + 8] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 16] == 0)
                                {
                                    //Is place where i want to go empty?

                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    pinTable[pinNumber + 16] = 1;
                                    listOfPins[pinNumber + 16].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 16].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 16].SetActive(true);

                                    pinTable[pinNumber + 8] = 0;
                                    listOfPins[pinNumber + 8].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber + 8].GetComponent<Image>().color = tempColour;

                                    blackTiles[pinNumber + 8].SetActive(false);

                                    actualScore--;
                                    _audioMG.Play("Pick2");
                                }
                            }
                        }
                        else
                        {
                            if (pinTable[pinNumber + 8] == 1 || pinTable[pinNumber + 16] == 1)
                            {
                                //Is there pin in the middle of ?
                                if (pinTable[pinNumber + 24] == 0)
                                {
                                    //Is place where i want to go empty?
                                    pinTable[pinNumber] = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().sprite = OFF;
                                    listOfPins[pinNumber].GetComponent<Image>().color = Color.black;

                                    var tempColour = listOfPins[pinNumber].GetComponent<Image>().color;
                                    tempColour.a = 0;
                                    listOfPins[pinNumber].GetComponent<Image>().color = tempColour;

                                    if (pinTable[pinNumber + 8] == 1)
                                    {
                                        pinTable[pinNumber + 8] = 0;
                                        listOfPins[pinNumber + 8].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber + 8].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 8].SetActive(false);
                                    }
                                    if (pinTable[pinNumber + 16] == 1)
                                    {
                                        pinTable[pinNumber + 16] = 0;
                                        listOfPins[pinNumber + 16].GetComponent<Image>().sprite = OFF;
                                        listOfPins[pinNumber + 16].GetComponent<Image>().color = tempColour;

                                        blackTiles[pinNumber + 16].SetActive(false);
                                    }
                                    pinTable[pinNumber + 24] = 1;
                                    listOfPins[pinNumber + 24].GetComponent<Image>().sprite = ON;
                                    listOfPins[pinNumber + 24].GetComponent<Image>().color = Color.white;

                                    blackTiles[pinNumber + 24].SetActive(true);

                                    actualScore--;
                                    mTileActivated = false;
                                    magicTileTxt.gameObject.SetActive(false);
                                }
                            }
                        }
                    }
                    break;

            }
            jumpsCounter++;
            jumpsTxt.SetText(jumpsCounter.ToString());
            CheckIfTheGameIsFinished();
        }

    }

    void CheckIfTheGameIsFinished()
    {
        Debug.Log($"Jumps = {jumpsCounter}");
        Debug.Log("in CheckIfTheGameIsFinished()");
        int num = 0;
        for (int i = 0; i < 49; i++)
        {
            if (pinTable[i] == 1)
            {
                num++;
            }
        }

        if (num <= 1)
        {
            Debug.Log("Game won");
            StartCoroutine(LevelCompleteCoroutine());
        }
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
            levelTxt.SetText("Level " + LevelSelector.jumperGameLevel.ToString());
            //levelTxt.SetText("Level " + PlayerPrefs.GetInt(MainMenuManager.jumperGameLevel));
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            jumpsValueTxt.SetText(jumpsCounter.ToString());

            timeBonus = System.Convert.ToInt32(counter) * 100;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            movesBonus = (50 - jumpsCounter) * 100;
            if (movesBonus >= 0)
            {
                movesBonusValueTxt.SetText(movesBonus.ToString());
            }
            else
            {
                movesBonus = 0;
                movesBonusValueTxt.SetText(movesBonus.ToString());
            }

            totalScore = timeBonus + movesBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());


            if (!MainMenuManager.isQuickPlay)
            {
                if (LevelSelector.jumperGameLevel == PlayerPrefs.GetInt(MainMenuManager.jumperGameLevel))
                {
                    if (PlayerPrefs.GetInt(MainMenuManager.jumperGameLevel) < 10)
                    {
                        PlayerPrefs.SetInt(MainMenuManager.jumperGameLevel, PlayerPrefs.GetInt(MainMenuManager.jumperGameLevel) + 1);
                    }
                }

                LevelSelector.jumperGameLevel += 1;

                if (LevelSelector.jumperGameLevel > 10)
                {
                    continueBtn.gameObject.SetActive(false);
                }
            }
            else
            {
                continueBtn.gameObject.SetActive(false);
            }
        }
        else
        {
            winLoseTxt.SetText("You Lose!");
            levelTxt.SetText("Level " + LevelSelector.jumperGameLevel.ToString());
            timeAllotedValueTxt.SetText(alottedTime.ToString());
            timeFinishedValueTxt.SetText(counter.ToString());
            jumpsValueTxt.SetText(jumpsCounter.ToString());

            timeBonus = 0;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            movesBonus = 0;
            movesBonusValueTxt.SetText(movesBonus.ToString());

            totalScore = timeBonus + movesBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());

            continueBtn.gameObject.SetActive(false);
            restartBtnGameOverPanel.gameObject.SetActive(true);
        }

        PlayerPrefs.SetInt(JumperGameScore, PlayerPrefs.GetInt(JumperGameScore) + totalScore);
    }

    IEnumerator LevelCompleteCoroutine()
    {
        StopTimer();

        yield return new WaitForSeconds(1f);

        var tempColour = listOfPins[0].GetComponent<Image>().color;
        tempColour.a = 0;

        foreach (var pin in listOfPins)
        {
            pin.GetComponent<Image>().color = tempColour;
        }

        foreach (var image in blackTiles)
        {
            StartCoroutine(FadeOut(image.GetComponent<Image>()));
        }

        yield return new WaitForSeconds(5);

        GetGameResults(true);
    }

    void ActivateMagicTile()
    {
        mTileActivated = true;
        magicTileButton.gameObject.SetActive(false);
        magicTileTxt.gameObject.SetActive(true);
    }

    IEnumerator FadeOut(Image image)
    {
        Color tempColor = image.color;

        while (tempColor.a > 0f)
        {
            tempColor.a -= Time.deltaTime / 3f;
            image.color = tempColor;

            if (tempColor.a <= 0f)
            {
                tempColor.a = 0f;
            }

            yield return null;
        }

        image.color = tempColor;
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
            MusicSource.mute = false;
        }
        else
        {
            musicBool = false;
            musicOnBtn.gameObject.SetActive(false);
            musicOffBtn.gameObject.SetActive(true);
            MusicSource.mute = true;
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
            PlayerPrefs.SetInt("Music", 0); MusicSource.mute = true;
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
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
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



    public void BackToHomeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }

    void Continue()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(4);
    }

}
