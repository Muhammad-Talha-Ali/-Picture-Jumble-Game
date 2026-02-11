using UnityEngine;

public class BrickGridManager : MonoBehaviour
{
    public const int ROWS = 15;
    public const int COLS = 10;

    [Header("Grid Settings")]
    public GameObject brickPrefab;
    public Transform gridParent;

    public float xSpacing = 1.1f;
    public float ySpacing = 0.6f;
    public Vector2 startOffset = new Vector2(-5f, 3.5f);

    private int[][] challengeGrid;
    void Awake() { ClearGrid(); }
    void Start()
    {   
        if(MainMenuManager.isPlayingChallenge)
        BuildGridFromChallenge();
    }

    void BuildGridFromChallenge()
    {
       // ClearGrid();     //  always clean first
        LoadChallengeData();
        SpawnBricks();
    }

    public void ClearGrid()
    {
        for (int i = gridParent.childCount - 1; i >= 0; i--)
        {
            Destroy(gridParent.GetChild(i).gameObject);
        }
    }
    void OnDisable()
    {
        ClearGrid();
    }

    void LoadChallengeData()
    {
        challengeGrid = new int[ROWS][];

        challengeGrid[0] = PlayChallengeManager.r1;
        challengeGrid[1] = PlayChallengeManager.r2;
        challengeGrid[2] = PlayChallengeManager.r3;
        challengeGrid[3] = PlayChallengeManager.r4;
        challengeGrid[4] = PlayChallengeManager.r5;
        challengeGrid[5] = PlayChallengeManager.r6;
        challengeGrid[6] = PlayChallengeManager.r7;
        challengeGrid[7] = PlayChallengeManager.r8;
        challengeGrid[8] = PlayChallengeManager.r9;
        challengeGrid[9] = PlayChallengeManager.r10;
        challengeGrid[10] = PlayChallengeManager.r11;
        challengeGrid[11] = PlayChallengeManager.r12;
        challengeGrid[12] = PlayChallengeManager.r13;
        challengeGrid[13] = PlayChallengeManager.r14;
        challengeGrid[14] = PlayChallengeManager.r15;
    }
    public Level level;
    void SpawnBricks()
    {
        for (int r = 0; r < ROWS; r++)
        {
            for (int c = 0; c < COLS; c++)
            {
                if (challengeGrid[r][c] == 1)
                {
                    Vector3 pos = new Vector3(
                        startOffset.x + c * xSpacing,
                        startOffset.y - r * ySpacing,
                        0f
                    );

                 var go = Instantiate(brickPrefab, pos, Quaternion.identity, gridParent);
                    level.bricksList.Add(go.GetComponent<BrickScript>());
                    Debug.Log(pos);
                }
            }
        }
    }
}
