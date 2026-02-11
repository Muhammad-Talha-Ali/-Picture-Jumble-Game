using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.IO;

public enum GameType
{
    Puzzle,
    Match,
    Reveal,
    Jumper
}

public enum PictureType
{
    Default,
    Camera,
    Gallery
}

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] LevelSelector levelSelectorInstance;

    public GameType gameType;
    int gameTypeIndex = 0;
    int gameLevelIndex = 1;
    int maxGameLevelIndex;
    int pictureTypeIndex = 0;

    public static bool isQuickPlay;
    public static bool isPlayingChallenge;

    [Space]
    [SerializeField] List<Sprite> gameTypeSpritesList;
    [SerializeField] Image gamePreviewImage;

    [Header("Buttons")]
    [SerializeField] Button quickPlayBtn;
    [SerializeField] Button exhibitionBtn;
    [SerializeField] Button challengeBtn;
    [SerializeField] Button galleryBtn;
    [SerializeField] Button optionsBtn;
    [SerializeField] Button recordsBtn;
    [SerializeField] Button helpBtn;
    [SerializeField] Button aboutBtn;
    [SerializeField] Button exitBtn;
    [SerializeField] Button okBtn;

    [Header("Screens")]
    [SerializeField] GameObject mainMenuScreen;
    [SerializeField] GameObject exhibitionScreen;

    [Header("Game Type Objects")]
    [SerializeField] Button previousGameTypeBtn;
    [SerializeField] Button nextGameTypeBtn;
    [SerializeField] TMP_Text gameTypeTxt;

    [Header("Game Level Objects")]
    [SerializeField] Button previousGameLevelBtn;
    [SerializeField] Button nextGameLevelBtn;
    [SerializeField] TMP_Text gameLevelTxt;

    [Header("Picture Type Objects")]
    [SerializeField] Button previousPictureTypeBtn;
    [SerializeField] Button nextPictureTypeBtn;
    [SerializeField] TMP_Text pictureTypeTxt;
    [SerializeField] Button openCameraBtn;
    [SerializeField] Button openGalleryBtn;


    [Space]
    [Header("Records panel objects")]
    [SerializeField] TMP_Text pictureJumbleScoreTxt;
    [SerializeField] TMP_Text pairMatchScoreTxt;
    [SerializeField] TMP_Text revealScoreTxt;
    [SerializeField] TMP_Text jumperScoreTxt;

    [Space]
    [Header("Bricks Hits Testing")]
    [SerializeField] TMP_Text blue;
    [SerializeField] TMP_Text darkBlue;
    [SerializeField] TMP_Text brown;
    [SerializeField] TMP_Text darkGreen;
    [SerializeField] TMP_Text green;
    [SerializeField] TMP_Text orange;
    [SerializeField] TMP_Text purple;
    [SerializeField] TMP_Text red;
    [SerializeField] TMP_Text yellow;
    [SerializeField] TMP_Text black;

    public static bool useCustomTexture = false;
    public static Texture customTexture;
    [SerializeField] Toggle customTexToggle;
    public Image testImg;
    public RawImage testRawImg;


    public static string revealGameLevel = "RevealGameLevel";
    public static string pictureJumbleGameLevel = "PictureJumbleGameLevel";
    public static string jumperGameLevel = "JumperGameLevel";
    public static string pairMatchGameLevel = "PairMatchGameLevel";



    int blueHits = 1;
    int darkBlueHits = 1;
    int brownHits = 1;
    int darkGreenHits = 1;
    int greenHits = 1;
    int orangeHits = 1;
    int purpleHits = 1;
    int redHits = 1;
    int yellowHits = 1;
    int blackHits = 1;

    private GameType[] gameTypes =
    {
        GameType.Puzzle,
        GameType.Match,
        GameType.Reveal,
        GameType.Jumper
    };

    private PictureType[] pictureTypes =
    {
        PictureType.Default,
        PictureType.Camera,
        PictureType.Gallery
    };

    void Start()
    {
        Debug.Log($"gameTypeIndex: {gameTypeIndex},     gameLevelIndex: {gameLevelIndex}");

        gameType = GameType.Puzzle;

        isQuickPlay = false;
        isPlayingChallenge = false;

        MethodSubscriber();

        //  runs only first time to set sound and music settings
        if (PlayerPrefs.GetInt("FirstTime") == 0)
        {
            PlayerPrefs.SetInt("Sound", 1);
            PlayerPrefs.SetInt("Music", 1);
            
            PlayerPrefs.SetInt(revealGameLevel, 1);
            PlayerPrefs.SetInt(pictureJumbleGameLevel, 1);
            PlayerPrefs.SetInt(jumperGameLevel, 1);
            PlayerPrefs.SetInt(pairMatchGameLevel, 1);

            PlayerPrefs.SetInt("FirstTime", 1);
        }

        GetRecordsData();

        SetBrickPlayerPrefs();
    }
    void SetBrickPlayerPrefs()
    {
        PlayerPrefs.SetInt("BlueBrickHits", 1);
        PlayerPrefs.SetInt("DarkBlueBrickHits", 1);
        PlayerPrefs.SetInt("BrownBrickHits", 1);
        PlayerPrefs.SetInt("DarkGreenBrickHits", 1);
        PlayerPrefs.SetInt("GreenBrickHits", 1);
        PlayerPrefs.SetInt("OrangeBrickHits", 1);
        PlayerPrefs.SetInt("PurpleBrickHits", 1);
        PlayerPrefs.SetInt("RedBrickHits", 1);
        PlayerPrefs.SetInt("YellowBrickHits", 1);
        PlayerPrefs.SetInt("BlackBrickHits", 1);
        PlayerPrefs.Save();
    }
    void MethodSubscriber()
    {
        quickPlayBtn.onClick.AddListener(QuickPlay);
        exhibitionBtn.onClick.AddListener(Exhibition);
        challengeBtn.onClick.AddListener(Challenge);
        galleryBtn.onClick.AddListener(Gallery);
        optionsBtn.onClick.AddListener(Options);
        recordsBtn.onClick.AddListener(Records);
        helpBtn.onClick.AddListener(Help);
        aboutBtn.onClick.AddListener(About);
        exitBtn.onClick.AddListener(ExitGame);

        previousGameTypeBtn.onClick.AddListener(PreviousGameType);
        nextGameTypeBtn.onClick.AddListener(NextGameType);

        previousGameLevelBtn.onClick.AddListener(PreviousGameLevel);
        nextGameLevelBtn.onClick.AddListener(NextGameLevel);

        previousPictureTypeBtn.onClick.AddListener(PreviousPictureType);
        nextPictureTypeBtn.onClick.AddListener(NextPictureType);
        openGalleryBtn.onClick.AddListener(Gallery);
        openCameraBtn.onClick.AddListener(OpenCamera);

        okBtn.onClick.AddListener(AdvanceToGameScene);
    }

    void GetRecordsData()
    {
        pictureJumbleScoreTxt.SetText(PlayerPrefs.GetInt("PictureJumbleScore").ToString());
        pairMatchScoreTxt.SetText(PlayerPrefs.GetInt("PairGameScore").ToString());
        revealScoreTxt.SetText(PlayerPrefs.GetInt("RevealGameScore").ToString());
        jumperScoreTxt.SetText(PlayerPrefs.GetInt("JumperGameScore").ToString());
    }
    void QuickPlay()
    {
        isQuickPlay = true;
        int rand = Random.Range(1, 5);

        switch (rand)
        {
            case 1:
                gameType = GameType.Puzzle;
                break;
            case 2:
                gameType = GameType.Match;
                break;
            case 3:
                gameType = GameType.Reveal;
                break;
            case 4:
                gameType = GameType.Jumper;
                break;
        }

        Debug.Log($"game type => {gameType}");

        int randomLevel = Random.Range(1, 11);

        Debug.Log($"game level => {randomLevel}");

        switch (gameType)
        {
            case GameType.Puzzle:
                LevelSelector.pictureJumbleGameLevel = randomLevel;
                SceneManager.LoadScene(1);
                break;
            case GameType.Match:
                LevelSelector.matchGameLevel = randomLevel;
                SceneManager.LoadScene(2);
                break;
            case GameType.Reveal:
                LevelSelector.revealGameLevel = randomLevel;
                SceneManager.LoadScene(3);
                break;
            case GameType.Jumper:
                LevelSelector.jumperGameLevel = randomLevel;
                SceneManager.LoadScene(4);
                break;
        }
    }
    void Exhibition()
    {
        mainMenuScreen.SetActive(false);
        exhibitionScreen.SetActive(true);
        //pictureTypeIndex = 0;
        useCustomTexture = false;
    }
    void Challenge()
    {

    }
    void Gallery()
    {
        PickImage(512);
    }
    private void PickImage(int maxSize)
    {
        NativeGallery.Permission permission = NativeGallery.GetImageFromGallery((path) =>
        {
            Debug.Log("Image path: " + path);
            if (path != null)
            {
                // Create Texture from selected image
                Texture2D texture = NativeGallery.LoadImageAtPath(path, maxSize);
                if (texture == null)
                {
                    Debug.Log("Couldn't load texture from " + path);
                    return;
                }

                //// Assign texture to a temporary quad and destroy it after 5 seconds
                //GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                //quad.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 2.5f;
                //quad.transform.forward = Camera.main.transform.forward;
                //quad.transform.localScale = new Vector3(1f, texture.height / (float)texture.width, 1f);

                //Material material = quad.GetComponent<Renderer>().material;
                //if (!material.shader.isSupported) // happens when Standard shader is not included in the build
                //    material.shader = Shader.Find("Legacy Shaders/Diffuse");

                //material.mainTexture = texture;

                //Destroy(quad, 5f);

                //// If a procedural texture is not destroyed manually, 
                //// it will only be freed after a scene change
                //Destroy(texture, 5f);

                customTexture = texture;

                //testRawImg.texture = texture;
                //testImg.sprite = material.mainTexture;
            }
        });

        useCustomTexture = true;
        Debug.Log("Permission result: " + permission);
    }
    void OpenCamera()
    {
        TakePicture(512);
    }
    private void TakePicture(int maxSize)
    {
        Debug.Log("Open camera");
        NativeCamera.Permission permission = NativeCamera.TakePicture((path) =>
        {
            Debug.Log("Image path: " + path);
            if (path != null)
            {
                // Create a Texture2D from the captured image
                Texture2D texture = NativeCamera.LoadImageAtPath(path, maxSize);
                if (texture == null)
                {
                    Debug.Log("Couldn't load texture from " + path);
                    return;
                }

                //// Assign texture to a temporary quad and destroy it after 5 seconds
                //GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
                //quad.transform.position = Camera.main.transform.position + Camera.main.transform.forward * 2.5f;
                //quad.transform.forward = Camera.main.transform.forward;
                //quad.transform.localScale = new Vector3(1f, texture.height / (float)texture.width, 1f);

                //Material material = quad.GetComponent<Renderer>().material;
                //if (!material.shader.isSupported) // happens when Standard shader is not included in the build
                //    material.shader = Shader.Find("Legacy Shaders/Diffuse");

                //material.mainTexture = texture;

                //Destroy(quad, 5f);

                //// If a procedural texture is not destroyed manually, 
                //// it will only be freed after a scene change
                //Destroy(texture, 5f);

                customTexture = texture;
            }
        }, maxSize);

        useCustomTexture = true;
        Debug.Log("Permission result: " + permission);
    }
    public void UseCustomTexture()
    {
        useCustomTexture = customTexToggle.isOn;
        Debug.Log("Use Custom Tex: " + useCustomTexture);
    }
    void Options()
    {

    }
    void Records()
    {

    }
    void Help()
    {

    }
    void About()
    {

    }
    void ExitGame()
    {
        Application.Quit();
    }


    void PreviousGameType()
    {
        gameTypeIndex--;
        if (gameTypeIndex < 0)
        {
            gameTypeIndex = 3;
        }
        gameType = gameTypes[gameTypeIndex];
        gameTypeTxt.SetText(gameTypes[gameTypeIndex].ToString());
        gamePreviewImage.sprite = gameTypeSpritesList[gameTypeIndex];

        gameLevelIndex = 1;
        gameLevelTxt.SetText(gameLevelIndex.ToString());

    }
    void NextGameType()
    {
        gameTypeIndex++;
        if (gameTypeIndex > 3)
        {
            gameTypeIndex = 0;
        }
        gameType = gameTypes[gameTypeIndex];
        gameTypeTxt.SetText(gameTypes[gameTypeIndex].ToString());
        gamePreviewImage.sprite = gameTypeSpritesList[gameTypeIndex];

        gameLevelIndex = 1;
        gameLevelTxt.SetText(gameLevelIndex.ToString());
    }

    void PreviousGameLevel()
    {
        //gameLevelIndex--;
        //if (gameLevelIndex < 1)
        //{
        //    gameLevelIndex = 10;
        //}
        //gameLevelTxt.SetText(gameLevelIndex.ToString());
        
        switch (gameType)
        {
            case GameType.Puzzle:
                int maxGameLevelIndex = PlayerPrefs.GetInt(pictureJumbleGameLevel);
                gameLevelIndex--;
                if (gameLevelIndex <= 0)
                {
                    gameLevelIndex = maxGameLevelIndex;
                }
                break;

            case GameType.Match:
                maxGameLevelIndex = PlayerPrefs.GetInt(pairMatchGameLevel);
                gameLevelIndex--;
                if (gameLevelIndex < 1)
                {
                    gameLevelIndex = maxGameLevelIndex;
                }
                break;
            
            case GameType.Reveal:
                maxGameLevelIndex = PlayerPrefs.GetInt(revealGameLevel);
                gameLevelIndex--;
                if (gameLevelIndex < 1)
                {
                    gameLevelIndex = maxGameLevelIndex;
                }
                break;

            case GameType.Jumper:
                maxGameLevelIndex = PlayerPrefs.GetInt(jumperGameLevel);
                gameLevelIndex--;
                if (gameLevelIndex < 1)
                {
                    gameLevelIndex = maxGameLevelIndex;
                }
                break;
        }
        
        gameLevelTxt.SetText(gameLevelIndex.ToString());
    }
    void NextGameLevel()
    {
        //gameLevelIndex++;
        //if (gameLevelIndex > 10)
        //{
        //    gameLevelIndex = 1;
        //}
        //gameLevelTxt.SetText(gameLevelIndex.ToString());

        switch (gameType)
        {
            case GameType.Puzzle:
                int maxGameLevelIndex = PlayerPrefs.GetInt(pictureJumbleGameLevel);
                gameLevelIndex++;
                if (gameLevelIndex > maxGameLevelIndex)
                {
                    gameLevelIndex = 1;
                }
                break;

            case GameType.Match:
                maxGameLevelIndex = PlayerPrefs.GetInt(pairMatchGameLevel);
                gameLevelIndex++;
                if (gameLevelIndex > maxGameLevelIndex)
                {
                    gameLevelIndex = 1;
                }
                break;

            case GameType.Reveal:
                maxGameLevelIndex = PlayerPrefs.GetInt(revealGameLevel);
               // gameLevelIndex = 498; maxGameLevelIndex = 500;        //testing level 
                gameLevelIndex++;
                if (gameLevelIndex > maxGameLevelIndex)
                {
                    gameLevelIndex = 1;
                }
                break;

            case GameType.Jumper:
                maxGameLevelIndex = PlayerPrefs.GetInt(jumperGameLevel);
                gameLevelIndex++;
                if (gameLevelIndex > maxGameLevelIndex)
                {
                    gameLevelIndex = 1;
                }
                break;
        }

        gameLevelTxt.SetText(gameLevelIndex.ToString());
    }

    void PreviousPictureType()
    {
        pictureTypeIndex--;
        if (pictureTypeIndex < 0)
        {
            pictureTypeIndex = 2;
        }
        pictureTypeTxt.SetText(pictureTypes[pictureTypeIndex].ToString());

        if (pictureTypeIndex == 0)
        {
            openCameraBtn.gameObject.SetActive(false);
            openGalleryBtn.gameObject.SetActive(false);
            useCustomTexture = false;
        }
        if (pictureTypeIndex == 1)
        {
            openCameraBtn.gameObject.SetActive(true);
            openGalleryBtn.gameObject.SetActive(false);
        }
        if (pictureTypeIndex == 2)
        {
            openCameraBtn.gameObject.SetActive(false);
            openGalleryBtn.gameObject.SetActive(true);
        }
        Debug.Log("use custom tex: " + useCustomTexture);

    }
    void NextPictureType()
    {
        pictureTypeIndex++;
        if (pictureTypeIndex > 2)
        {
            pictureTypeIndex = 0;
        }
        pictureTypeTxt.SetText(pictureTypes[pictureTypeIndex].ToString());

        if (pictureTypeIndex == 0)
        {
            openCameraBtn.gameObject.SetActive(false);
            openGalleryBtn.gameObject.SetActive(false);
            useCustomTexture = false;
        }
        if (pictureTypeIndex == 1)
        {
            openCameraBtn.gameObject.SetActive(true);
            openGalleryBtn.gameObject.SetActive(false);
        }
        if (pictureTypeIndex == 2)
        {
            openCameraBtn.gameObject.SetActive(false);
            openGalleryBtn.gameObject.SetActive(true);
        }
        Debug.Log("use custom tex: " + useCustomTexture);
    }

    void AdvanceToGameScene()
    {
        switch (gameTypeIndex)
        {
            case 0:
                gameType = GameType.Puzzle;
                break;
            case 1:
                gameType = GameType.Match;
                break;
            case 2:
                gameType = GameType.Reveal;
                break;
            case 3:
                gameType = GameType.Jumper;
                break;
        }

        switch (gameType)
        {
            case GameType.Puzzle:
                LevelSelector.pictureJumbleGameLevel = gameLevelIndex;
                SceneManager.LoadScene(1);
                break;
            case GameType.Match:
                LevelSelector.matchGameLevel = gameLevelIndex;
                SceneManager.LoadScene(2);
                break;
            case GameType.Reveal:
                LevelSelector.revealGameLevel = /*201*/gameLevelIndex;
                SceneManager.LoadScene(3);
                break;
            case GameType.Jumper:
                LevelSelector.jumperGameLevel = gameLevelIndex;
                SceneManager.LoadScene(4);
                break;
        }
    }


    #region Bricks Hits
    public void BlueSubtractHits()
    {
        blueHits--;
        if (blueHits < 1)
        {
            blueHits = 5;
        }
        blue.SetText(blueHits.ToString());
    }
    public void BlueAddHits()
    {
        blueHits++;
        if (blueHits > 5)
        {
            blueHits = 1;
        }
        blue.SetText(blueHits.ToString());
    }
    public void DarkBlueSubtractHits()
    {
        darkBlueHits--;
        if (darkBlueHits < 1)
        {
            darkBlueHits = 5;
        }
        darkBlue.SetText(darkBlueHits.ToString());
    }
    public void DarkBlueAddHits()
    {
        darkBlueHits++;
        if (darkBlueHits > 5)
        {
            darkBlueHits = 1;
        }
        darkBlue.SetText(darkBlueHits.ToString());
    }
    public void BrownSubtractHits()
    {
        brownHits--;
        if (brownHits < 1)
        {
            brownHits = 5;
        }
        brown.SetText(brownHits.ToString());
    }
    public void BrownAddHits()
    {
        brownHits++;
        if (brownHits > 5)
        {
            brownHits = 1;
        }
        brown.SetText(brownHits.ToString());
    }
    public void DarkGreenSubtractHits()
    {
        darkGreenHits--;
        if (darkGreenHits < 1)
        {
            darkGreenHits = 5;
        }
        darkGreen.SetText(darkGreenHits.ToString());
    }
    public void DarkGreenAddHits()
    {
        darkGreenHits++;
        if (darkGreenHits > 5)
        {
            darkGreenHits = 1;
        }
        darkGreen.SetText(darkGreenHits.ToString());
    }
    public void GreenSubtractHits()
    {
        greenHits--;
        if (greenHits < 1)
        {
            greenHits = 5;
        }
        green.SetText(greenHits.ToString());
    }
    public void GreenAddHits()
    {
        greenHits++;
        if (greenHits > 5)
        {
            greenHits = 1;
        }
        green.SetText(greenHits.ToString());
    }
    public void OrangeSubtractHits()
    {
        orangeHits--;
        if (orangeHits < 1)
        {
            orangeHits = 5;
        }
        orange.SetText(orangeHits.ToString());
    }
    public void OrangeAddHits()
    {
        orangeHits++;
        if (orangeHits > 5)
        {
            orangeHits = 1;
        }
        orange.SetText(orangeHits.ToString());
    }
    public void PurpleSubtractHits()
    {
        purpleHits--;
        if (purpleHits < 1)
        {
            purpleHits = 5;
        }
        purple.SetText(purpleHits.ToString());
    }
    public void PurpleAddHits()
    {
        purpleHits++;
        if (purpleHits > 5)
        {
            purpleHits = 1;
        }
        purple.SetText(purpleHits.ToString());
    }
    public void RedSubtractHits()
    {
        redHits--;
        if (redHits < 1)
        {
            redHits = 5;
        }
        red.SetText(redHits.ToString());
    }
    public void RedAddHits()
    {
        redHits++;
        if (redHits > 5)
        {
            redHits = 1;
        }
        red.SetText(redHits.ToString());
    }
    public void YellowSubtractHits()
    {
        yellowHits--;
        if (yellowHits < 1)
        {
            yellowHits = 5;
        }
        yellow.SetText(yellowHits.ToString());
    }
    public void YellowAddHits()
    {
        yellowHits++;
        if (yellowHits > 5)
        {
            yellowHits = 1;
        }
        yellow.SetText(yellowHits.ToString());
    }
    public void BlackSubtractHits()
    {
        blackHits--;
        if (blackHits < 1)
        {
            blackHits = 5;
        }
        black.SetText(blackHits.ToString());
    }
    public void BlackAddHits()
    {
        blackHits++;
        if (blackHits > 5)
        {
            blackHits = 1;
        }
        black.SetText(blackHits.ToString());
    }

    //blue
    //darkBlue
    //brown
    //darkGreen
    //green
    //orange
    //purple
    //red
    //yellow
    //black

    public void SaveHitsDataButton()
    {
        PlayerPrefs.SetInt("BlueBrickHits", blueHits);
        PlayerPrefs.SetInt("DarkBlueBrickHits", darkBlueHits);
        PlayerPrefs.SetInt("BrownBrickHits", brownHits);
        PlayerPrefs.SetInt("DarkGreenBrickHits", darkGreenHits);
        PlayerPrefs.SetInt("GreenBrickHits", greenHits);
        PlayerPrefs.SetInt("OrangeBrickHits", orangeHits);
        PlayerPrefs.SetInt("PurpleBrickHits", purpleHits);
        PlayerPrefs.SetInt("RedBrickHits", redHits);
        PlayerPrefs.SetInt("YellowBrickHits", yellowHits);
        PlayerPrefs.SetInt("BlackBrickHits", blackHits);
        PlayerPrefs.Save();
    }
    public void LoadHitsDataButton()
    {   
        PlayerPrefs.GetInt("BlueBrickHits", blueHits);
        PlayerPrefs.GetInt("DarkBlueBrickHits", darkBlueHits);
        PlayerPrefs.GetInt("BrownBrickHits", brownHits);
        PlayerPrefs.GetInt("DarkGreenBrickHits", darkGreenHits);
        PlayerPrefs.GetInt("GreenBrickHits", greenHits);
        PlayerPrefs.GetInt("OrangeBrickHits", orangeHits);
        PlayerPrefs.GetInt("PurpleBrickHits", purpleHits);
        PlayerPrefs.GetInt("RedBrickHits", redHits);
        PlayerPrefs.GetInt("YellowBrickHits", yellowHits);
        PlayerPrefs.GetInt("BlackBrickHits", blackHits);
        PlayerPrefs.Save();
    }
    #endregion
}
