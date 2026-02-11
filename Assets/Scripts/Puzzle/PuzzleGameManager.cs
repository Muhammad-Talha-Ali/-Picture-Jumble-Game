using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using DG.Tweening;

public class PuzzleGameManager : MonoBehaviour
{
    public bool isGamePaused;

    [SerializeField] private Transform gameTransform;
    [SerializeField] private Transform puzzlePiecePrefab;
    [SerializeField] private Material puzzlePieceMat;
    [SerializeField] private Sprite picture;
    [SerializeField] TMP_Text gameOverTxt;
    [SerializeField] Button restartbutton;

    [Header("BG images")]
    [SerializeField] RawImage rawPreviewImage;
    [SerializeField] Image previewImage;
    [SerializeField] Image whiteImage;
    public List<Sprite> BgImages;

    [SerializeField] private List<Transform> pieces;
    private int emptyLocation;

    [Header("OG")]
    [SerializeField] private int size;

    private bool shuffling = true;
    private bool gameFinished = false;
    private bool firstShuffleDone = false;
    private AudioManager audioManager;

    [Header("Chat GPT Code")]
    public int rows;
    public int cols;

    public bool ChatGPT;


    [Header("Panels")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject restartPanel;
    [SerializeField] GameObject optionsPanel;
    [SerializeField] GameObject quitPanel;

    [Header("Magic Tile")]
    [SerializeField] private bool mTileActivated;
    [SerializeField] private bool firstSelectedPuzzlePiece, secondSelectedPuzzlePiece;
    [SerializeField] Button magicTileButton;
    [SerializeField] TMP_Text magicTileTxt;
    [SerializeField] private int firstSelectedPuzzlePieceIndex, secondSelectedPuzzlePieceIndex;
    [SerializeField] Transform mTileFirstPuzzlePiece;
    [SerializeField] Transform mTileSecondPuzzlePiece;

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
        pieces = new List<Transform>();

        isGamePaused = false;

        audioManager = GetComponent<AudioManager>();
        /*audioManager.Play("Track1");
        audioManager.audioSource.loop = true;*/
        if (ChatGPT)
        {
            CreateGamePieces(0.01f, rows, cols); // Change the second and third parameter to the desired number of rows and columns
            GeneratePuzzlePieces(picture, rows, cols);
        }
        else
        {

            //  set back ground image
            if (!MainMenuManager.useCustomTexture)
            {
                int rand = Random.Range(0, BgImages.Count - 1);

                previewImage.gameObject.SetActive(true);
                previewImage.sprite = BgImages[rand];

                puzzlePieceMat.mainTexture = BgImages[rand].texture;
            }
            else
            {
                rawPreviewImage.gameObject.SetActive(true);
                rawPreviewImage.texture = MainMenuManager.customTexture;
                puzzlePieceMat.mainTexture = MainMenuManager.customTexture;
            }

            //size = 4;
            GetLevelInfo();
            //CreateGamePieces(0.01f);
            StartCoroutine(CreateGamePiecesCoroutine());
        }
        StartCoroutine(WaitShuffle(4.0f));
        MethodSubscriber();
    }





    private void Update()
    {
        // Check for completion.
        //if (!shuffling /*&& CheckCompletion()*/)
        //{
        //    shuffling = true;
        //    StartCoroutine(WaitShuffle(0.5f));
        //}

        if (Input.GetMouseButtonDown(0) && !shuffling && !gameFinished && !isGamePaused)
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit)
            {

                if (!mTileActivated)
                {
                    //  go through the list, the index tells us the position
                    for (int i = 0; i < pieces.Count; i++)
                    {
                        if (pieces[i] == hit.transform)
                        {
                            //  check each direction to see if valid move
                            //  we break out on success so we dont carry on and swap back again
                            if (ChatGPT)
                            {
                                if (SwapIfValid(i, -cols, colCheck: cols - 1, numRows: rows, numCols: cols)) { break; }
                                if (SwapIfValid(i, +cols, colCheck: cols, numRows: rows, numCols: cols)) { break; }
                                if (SwapIfValid(i, -1, colCheck: i % cols, numRows: rows, numCols: cols)) { break; }
                                if (SwapIfValid(i, +1, colCheck: cols + 1, numRows: rows, numCols: cols)) { break; }
                            }
                            else
                            {
                                if (SwapIfValid(i, -size, size)) { break; }
                                if (SwapIfValid(i, +size, size)) { break; }
                                if (SwapIfValid(i, -1, 0)) { break; }
                                if (SwapIfValid(i, +1, size - 1)) { break; }
                            }

                        }
                    }
                }
                else
                {
                    SwapPuzzlePieces(hit);
                }
            }

        }

    }

    void MethodSubscriber()
    {
        magicTileButton.onClick.AddListener(ActivateMagicTile);

        restartbutton.onClick.AddListener(RestartGame);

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

        //LevelsList[pictureJumbleGameLevel - 1].SetActive(true);

        switch (pictureJumbleGameLevel)
        {
            case 1:
                alottedTime = 90;
                movesLimit = 10;
                size = 2;
                break;
            case 2:
                alottedTime = 105;
                movesLimit = 20;
                size = 3;
                break;
            case 3:
                alottedTime = 120;
                movesLimit = 30;
                size = 4;
                break;
            case 4:
                alottedTime = 180;
                movesLimit = 30;
                size = 5;
                break;
            case 5:
                alottedTime = 210;
                movesLimit = 30;
                size = 6;
                break;
            case 6:
                alottedTime = 240;
                movesLimit = 50;
                size = 7;
                break;
            case 7:
                alottedTime = 330;
                movesLimit = 80;
                size = 8;
                break;
            case 8:
                alottedTime = 360;
                movesLimit = 100;
                size = 9;
                break;
            case 9:
                alottedTime = 420;
                movesLimit = 130;
                size = 10;
                break;
            case 10:
                alottedTime = 480;
                movesLimit = 150;
                size = 11;
                break;

        }

        StartTimer(alottedTime);
    }


    IEnumerator CreateGamePiecesCoroutine()
    {
        yield return new WaitForSeconds(2.5f);
        CreateGamePieces(0.01f);
    }
    void CreateGamePieces(float gapThickness)
    {
        ////  this is the width of each tile
        float width = 1 / (float)size;

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                //Debug.Break();
                Transform piece = Instantiate(puzzlePiecePrefab, gameTransform);
                pieces.Add(piece);
                //  pieces will be in a game board going from -1 to +1
                piece.localPosition = new Vector3(-1 + (2 * width * col) + width,
                                                  +1 - (2 * width * row) - width,
                                                  0);

                piece.localScale = ((2 * width) - gapThickness) * Vector3.one;
                piece.name = $"{(row * size) + col}";

                //  we want an empty space in the bottom right
                if ((row == size - 1) && (col == size - 1))
                {
                    emptyLocation = (size * size) - 1;
                    piece.gameObject.SetActive(false);
                    //StartCoroutine(DelayForLastTile(piece));
                }
                else
                {
                    //  we want to map the UV coordinates appropriately, they are 0->1
                    float gap = gapThickness / 2;
                    Mesh mesh = piece.GetComponent<MeshFilter>().mesh;
                    Vector2[] uv = new Vector2[4];

                    //  uv coor order: (0,1),(1,1),(0,0),(1,0)
                    uv[0] = new Vector2((width * col) + gap, 1 - ((width * (row + 1)) - gap));
                    uv[1] = new Vector2((width * (col + 1)) - gap, 1 - ((width * (row + 1)) - gap));
                    uv[2] = new Vector2((width * col) + gap, 1 - ((width * row) + gap));
                    uv[3] = new Vector2((width * (col + 1)) - gap, 1 - ((width * row) + gap));

                    //  assign our new UVs to the mesh
                    mesh.uv = uv;
                }
            }
        }


        previewImage.DOFade(0, 1f).OnComplete(() => previewImage.gameObject.SetActive(false));
        rawPreviewImage.DOFade(0, 1f).OnComplete(() => rawPreviewImage.gameObject.SetActive(false));
    }

    IEnumerator DelayForLastTile(Transform piece)
    {
        yield return new WaitForSeconds(3f);
        piece.gameObject.SetActive(false);
    }

    private IEnumerator MovePieces(int i, int offset, float speed) 
    {
        var piece1Start = pieces[i].localPosition;
        var OffsetStart = pieces[i + offset].localPosition;
        audioManager.Play("Move");
        while (pieces[i].localPosition != OffsetStart)
        {
            pieces[i].localPosition = Vector3.MoveTowards(pieces[i].localPosition, OffsetStart, Time.deltaTime * speed);
            pieces[i + offset].localPosition = Vector3.MoveTowards(pieces[i + offset].localPosition, piece1Start, Time.deltaTime * speed);
            yield return new WaitForEndOfFrame();
        }
        
    }



    //  colCheck is used to stop horizontal moves wrapping
    private bool SwapIfValid(int i, int offset, int colCheck)
    {
        if (((i % size) != colCheck) && ((i + offset) == emptyLocation))
        {
            //  swap them in game state
            (pieces[i], pieces[i + offset]) = (pieces[i + offset], pieces[i]);

            if(firstShuffleDone)
                StartCoroutine(MovePieces(i, offset, 3.25f));
            else
                (pieces[i].localPosition, pieces[i + offset].localPosition) = (pieces[i + offset].localPosition, pieces[i].localPosition);

            //  swap thier transforms




            //pieces[i].localPosition = pieces[i + offset].localPosition;
            //pieces[i + offset].localPosition = pieces[i].localPosition;

            //  update empty location
            emptyLocation = i;

            //  check completion here
            if (!shuffling)
            {
                UpdateMoves();

                CheckCompletion();

            }

            return true;
        }
        return false;
    }

    // We name the pieces in order so we can use this to check completion.
    private bool CheckCompletion()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].name != $"{i}")
            {
                return false;
            }
        }
        //if (!shuffling)
        //{

        //}
        //GameWon();

        LevelCompletedSuccessfully();

        return true;
    }

    void GameWon()
    {
        gameFinished = true;
        gameOverTxt.gameObject.SetActive(true);
    }

    private IEnumerator WaitShuffle(float duration)
    {
        yield return new WaitForSeconds(duration);
        //if (!gameFinished)
        //{
        if (ChatGPT)
        {
            Shuffle2();
        }
        else
        {
            Shuffle1();
        }
        shuffling = false;

        //}
        //else
        //{
        //  win condition
        //gameOverTxt.gameObject.SetActive(true);
        //}

    }

    // Brute force shuffling.
    private void Shuffle1()
    {
        int count = 0;
        int last = 0;
        while (count < (size * size * size))
        {
            // Pick a random location.
            int rnd = Random.Range(0, size * size);
            // Only thing we forbid is undoing the last move.
            if (rnd == last) { continue; }
            last = emptyLocation;
            // Try surrounding spaces looking for valid move.
            if (SwapIfValid(rnd, -size, size))
            {
                count++;
            }
            else if (SwapIfValid(rnd, +size, size))
            {
                count++;
            }
            else if (SwapIfValid(rnd, -1, 0))
            {
                count++;
            }
            else if (SwapIfValid(rnd, +1, size - 1))
            {
                count++;
            }
        }
        firstShuffleDone = true;

    }

    #region Chat GPT
    private void GeneratePuzzlePieces(Sprite sourceImage, int numRows, int numCols)
    {
        // Get the width and height of each puzzle piece.
        int pieceWidth = sourceImage.texture.width / numCols;
        int pieceHeight = sourceImage.texture.height / numRows;

        // Generate puzzle pieces.
        for (int i = 0; i < numRows; i++)
        {
            for (int j = 0; j < numCols; j++)
            {
                // Create a new texture for the puzzle piece.
                Texture2D pieceTexture = new Texture2D(pieceWidth, pieceHeight, TextureFormat.RGBA32, false);

                // Set the pixels of the puzzle piece.
                Color[] pixels = sourceImage.texture.GetPixels(j * pieceWidth, (numRows - i - 1) * pieceHeight, pieceWidth, pieceHeight);
                pieceTexture.SetPixels(pixels);
                pieceTexture.Apply();

                // Create a new puzzle piece game object.
                GameObject pieceObject = new GameObject("" + (i * numCols + j));
                pieceObject.transform.SetParent(gameTransform);

                // Set the puzzle piece's sprite renderer.
                SpriteRenderer spriteRenderer = pieceObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = Sprite.Create(pieceTexture, new Rect(0, 0, pieceWidth, pieceHeight), Vector2.zero);

                // Set the puzzle piece's box collider.
                BoxCollider2D boxCollider = pieceObject.AddComponent<BoxCollider2D>();
                boxCollider.size = new Vector2(pieceWidth, pieceHeight);

                // Set the puzzle piece's initial position.
                float x = ((float)j / (float)(numCols - 1)) * 2f - 1f;
                float y = ((float)i / (float)(numRows - 1)) * 2f - 1f;
                pieceObject.transform.position = new Vector3(x, y, 0f);

                // Add the puzzle piece to the pieces list.
                pieces.Add(pieceObject.transform);
            }
        }
    }

    void CreateGamePieces(float gapThickness, int numRows, int numCols)
    {
        #region 1

        // Calculate the width of each tile
        float width = 1 / (float)Mathf.Max(numRows, numCols);

        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numCols; col++)
            {
                Transform piece = Instantiate(puzzlePiecePrefab, gameTransform);
                pieces.Add(piece);
                // pieces will be in a game board going from -1 to +1
                piece.localPosition = new Vector3(-1 + (2 * width * col) + width,
                                                  +1 - (2 * width * row) - width,
                                                  0);

                piece.localScale = ((2 * width) - gapThickness) * Vector3.one;
                piece.name = $"{(row * numCols) + col}";

                // we want an empty space in the bottom right
                if ((row == numRows - 1) && (col == numCols - 1))
                {
                    emptyLocation = (numRows * numCols) - 1;
                    piece.gameObject.SetActive(false);
                }
                else
                {
                    // we want to map the UV coordinates appropriately, they are 0->1
                    float gap = gapThickness / 2;
                    Mesh mesh = piece.GetComponent<MeshFilter>().mesh;
                    Vector2[] uv = new Vector2[4];

                    // uv coor order: (0,1),(1,1),(0,0),(1,0)
                    uv[0] = new Vector2((width * col) + gap, 1 - ((width * (row + 1)) - gap));
                    uv[1] = new Vector2((width * (col + 1)) - gap, 1 - ((width * (row + 1)) - gap));
                    uv[2] = new Vector2((width * col) + gap, 1 - ((width * row) + gap));
                    uv[3] = new Vector2((width * (col + 1)) - gap, 1 - ((width * row) + gap));

                    // assign our new UVs to the mesh
                    mesh.uv = uv;
                }
            }
        }

        #endregion

        #region 2
        /*
        // Load the puzzle image
        Texture2D texture = Resources.Load<Texture2D>("puzzleImage");
        // Calculate the width and height of each tile based on the size of the image and the number of rows and columns
        float width = (float)texture.width / (float)numCols;
        float height = (float)texture.height / (float)numRows;

        for (int row = 0; row < numRows; row++)
        {
            for (int col = 0; col < numCols; col++)
            {
                //Transform piece = Instantiate(puzzlePiecePrefab, gameTransform);
                //pieces.Add(piece);

                // Create a new sprite for the puzzle piece
                Sprite sprite = Sprite.Create(texture, new Rect(col * width, row * height, width, height), new Vector2(0.5f, 0.5f));
                GameObject pieceObject = new GameObject();
                // Add the sprite renderer and set the sprite
                SpriteRenderer spriteRenderer = pieceObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sprite = sprite;
                // Set the position and scale of the piece
                pieceObject.transform.position = new Vector3((col + 0.5f - numCols / 2f) * width, (-row - 0.5f + numRows / 2f) * height, 0);
                pieceObject.transform.localScale = new Vector3(width, height, 1);
                // Set the name of the piece
                pieceObject.name = $"Piece ({row}, {col})";
                // Add the piece to the list of pieces
                pieces.Add(pieceObject.transform);
            }
        }
        */
        #endregion
    }

    //  ChatGPT Swap code
    private bool SwapIfValid(int i, int offset, int colCheck, int numRows, int numCols)
    {
        int row = i / numCols;
        int col = i % numCols;
        int rowOffset = offset / numCols;
        int colOffset = offset % numCols;

        int newRow = row + rowOffset;
        int newCol = col + colOffset;

        // Check if the new position is out of bounds
        if (newRow < 0 || newRow >= numRows || newCol < 0 || newCol >= numCols)
        {
            return false;
        }

        // Calculate the new index
        int newIndex = newRow * numCols + newCol;

        // Check if the new position is empty
        if (newIndex == emptyLocation)
        {
            // Swap the pieces in the game state
            (pieces[i], pieces[newIndex]) = (pieces[newIndex], pieces[i]);

            // Swap their transforms
            (pieces[i].localPosition, pieces[newIndex].localPosition) = (pieces[newIndex].localPosition, pieces[i].localPosition);

            // Update the empty location
            emptyLocation = i;

            // Check completion here
            if (!shuffling)
            {
                CheckCompletion();
            }

            return true;
        }

        return false;
    }

    //  ChatGPT Swap code
    //private bool SwapIfValid(int i, int offset, int colCheck, int rowCount, int colCount)
    //{
    //    int index = i + offset;
    //    int currentRow = i / colCount;
    //    int currentCol = i % colCount;
    //    int newRow = index / colCount;
    //    int newCol = index % colCount;

    //    if (newCol != colCheck && index >= 0 && index < rowCount * colCount && Mathf.Abs(currentRow - newRow) + Mathf.Abs(currentCol - newCol) == 1)
    //    {
    //        // swap them in game state
    //        (pieces[i], pieces[index]) = (pieces[index], pieces[i]);

    //        // swap their transforms
    //        (pieces[i].localPosition, pieces[index].localPosition) = (pieces[index].localPosition, pieces[i].localPosition);

    //        // update empty location
    //        emptyLocation = i;

    //        // check completion here
    //        if (!shuffling)
    //        {
    //            CheckCompletion();
    //        }

    //        return true;
    //    }

    //    return false;
    //}


    //  ChatGPT shuffle code
    private void Shuffle2()
    {
        int count = 0;
        int last = 0;
        while (count < (rows * cols * rows))
        {
            // Pick a random location.
            int rnd = Random.Range(0, rows * cols);
            // Only thing we forbid is undoing the last move.
            if (rnd == last) { continue; }
            last = emptyLocation;
            // Try surrounding spaces looking for valid move.
            if (SwapIfValid(rnd, -cols, colCheck: emptyLocation % cols, numRows: rows, numCols: cols))
            {
                count++;
            }
            else if (SwapIfValid(rnd, +cols, colCheck: emptyLocation % cols, numRows: rows, numCols: cols))
            {
                count++;
            }
            else if (SwapIfValid(rnd, -1, colCheck: (emptyLocation + cols - 1) % cols, numRows: rows, numCols: cols))
            {
                count++;
            }
            else if (SwapIfValid(rnd, +1, colCheck: (emptyLocation + 1) % cols, numRows: rows, numCols: cols))
            {
                count++;
            }
        }
    }

    #endregion


    void ActivateMagicTile()
    {
        mTileActivated = true;
        magicTileButton.gameObject.SetActive(false);
        magicTileTxt.gameObject.SetActive(true);
    }

    void SwapPuzzlePieces(RaycastHit2D hit)
    {
        //StartCoroutine(PickAPuzzlePieceCoroutine());
        if (!firstSelectedPuzzlePiece)
        {
            firstSelectedPuzzlePiece = true;

            mTileFirstPuzzlePiece = hit.transform;

            firstSelectedPuzzlePieceIndex = pieces.FindIndex(x => x.Equals(hit.transform));
            Debug.Log($"index 1: {firstSelectedPuzzlePieceIndex}");
        }
        else if (!secondSelectedPuzzlePiece)
        {
            secondSelectedPuzzlePiece = true;

            mTileSecondPuzzlePiece = hit.transform;

            secondSelectedPuzzlePieceIndex = pieces.FindIndex(x => x.Equals(hit.transform));
            Debug.Log($"index 2: {secondSelectedPuzzlePieceIndex}");

            //  swaping transforms
            var tempTransform = mTileFirstPuzzlePiece.position;
            mTileFirstPuzzlePiece.position = mTileSecondPuzzlePiece.position;
            mTileSecondPuzzlePiece.position = tempTransform;

            //  swaping index in list
            var tempIndex = pieces[firstSelectedPuzzlePieceIndex];
            pieces[firstSelectedPuzzlePieceIndex] = pieces[secondSelectedPuzzlePieceIndex];
            pieces[secondSelectedPuzzlePieceIndex] = tempIndex;

            //magicTileButton.gameObject.SetActive(true);
            magicTileTxt.gameObject.SetActive(false);
            firstSelectedPuzzlePiece = false;
            secondSelectedPuzzlePiece = false;
            mTileActivated = false;
        }
    }

    IEnumerator PickAPuzzlePieceCoroutine()
    {
        Transform piece = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.transform;

        if (!firstSelectedPuzzlePiece)
        {
            firstSelectedPuzzlePiece = true;

            mTileFirstPuzzlePiece = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.transform;
        }

        yield return null;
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
        StartCoroutine(LevelCompleteCoroutine());
    }

    IEnumerator LevelCompleteCoroutine()
    {
        if (!MainMenuManager.useCustomTexture)
        {
            previewImage.gameObject.SetActive(true);
            previewImage.DOFade(1, 1);
        }
        else
        {
            rawPreviewImage.gameObject.SetActive(true);
            rawPreviewImage.DOFade(1, 1);
        }
        yield return new WaitForSeconds(1.2f);
        whiteImage.DOFade(1, 0.7f);
        yield return new WaitForSeconds(0.7f);
        whiteImage.DOFade(0, 0.7f);
        yield return new WaitForSeconds(0.7f);
        whiteImage.DOFade(1, 0.7f);
        yield return new WaitForSeconds(0.7f);
        whiteImage.DOFade(0, 0.7f);
        yield return new WaitForSeconds(0.7f);
        whiteImage.DOFade(1, 0.7f);
        yield return new WaitForSeconds(0.7f);
        whiteImage.DOFade(0, 0.7f);
        yield return new WaitForSeconds(1.5f);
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

            timeBonus = System.Convert.ToInt32(counter) * 100;
            timeBonusValueTxt.SetText(timeBonus.ToString());

            movesBonus = 0;
            if (movesCount < 50)
            {
                movesBonus = (50 - movesCount) * 100;
            }

            movesBonusValueTxt.SetText(movesBonus.ToString());

            totalScore = timeBonus + movesBonus;
            totalScoreValueTxt.SetText(totalScore.ToString());


            if (!MainMenuManager.isQuickPlay)
            {
                if (LevelSelector.pictureJumbleGameLevel == PlayerPrefs.GetInt(MainMenuManager.pictureJumbleGameLevel))
                {
                    if (PlayerPrefs.GetInt(MainMenuManager.pictureJumbleGameLevel) < 10)
                    {
                        PlayerPrefs.SetInt(MainMenuManager.pictureJumbleGameLevel, PlayerPrefs.GetInt(MainMenuManager.pictureJumbleGameLevel) + 1);
                    }
                }

                LevelSelector.pictureJumbleGameLevel += 1;

                if (LevelSelector.pictureJumbleGameLevel > 10)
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

            counter--;

            timerValueTxt.SetText(string.Format("{0:00} : {1:00}", minutes, seconds));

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
    public AudioSource MusicSource;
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


    public void PauseGame()
    {
        Time.timeScale = 0;
        pausePanel.SetActive(true);
        isGamePaused = true;
        rawPreviewImage.gameObject.SetActive(false);
        previewImage.gameObject.SetActive(false);
        whiteImage.gameObject.SetActive(false);
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
        isGamePaused = false;
        whiteImage.gameObject.SetActive(true);

        if (MainMenuManager.useCustomTexture)
        {
            rawPreviewImage.gameObject.SetActive(true);
        }
        else
        {
            previewImage.gameObject.SetActive(true);
        }
    }
    public void Continue()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
    void RestartGame()
    {
        shuffling = true;
        StartCoroutine(WaitShuffle(0.5f));
        gameFinished = false;
        gameOverTxt.gameObject.SetActive(false);
    }

    public void BackToHomeScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(0);
    }
}
