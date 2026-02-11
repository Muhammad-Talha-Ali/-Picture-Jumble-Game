using UnityEngine;
using System.Collections.Generic;

public class ChallengeLevelBuilder : MonoBehaviour
{
    public GameObject rowPrefab;     // must contain Row component
    public GameObject brickPrefab;   // must contain BrickScript
    public Transform rowsParent;     // Level object

    public const int ROWS = 15;
    public const int COLS = 10;

    public float xSpacing = 1.1f;
    public float ySpacing = 0.6f;

    Level level;

    void Start()
    {
        if (!MainMenuManager.isPlayingChallenge)
            return;

        level = GetComponent<Level>();
        BuildChallengeLevel();
    }

    void BuildChallengeLevel()
    {
        // ClearExistingLevel();
        Debug.Log("Challenge level builder");
        level.rowList = new List<Row>();

        int[][] grid =
        {
            PlayChallengeManager.r1,
            PlayChallengeManager.r2,
            PlayChallengeManager.r3,
            PlayChallengeManager.r4,
            PlayChallengeManager.r5,
            PlayChallengeManager.r6,
            PlayChallengeManager.r7,
            PlayChallengeManager.r8,
            PlayChallengeManager.r9,
            PlayChallengeManager.r10,
            PlayChallengeManager.r11,
            PlayChallengeManager.r12,
            PlayChallengeManager.r13,
            PlayChallengeManager.r14,
            PlayChallengeManager.r15
        };

        for (int r = 0; r < ROWS; r++)
        {
            GameObject rowGO = Instantiate(rowPrefab, rowsParent);
            

            // Enable all MonoBehaviours
            foreach (MonoBehaviour mb in rowGO.GetComponentsInChildren<MonoBehaviour>(true))
            {
                mb.enabled = true;
                Debug.Log("MonoBehaviour enabled in brick");

            }

            // Enable all Renderers
            foreach (Renderer renderer in rowGO.GetComponentsInChildren<Renderer>(true))
            {
        Debug.Log("Renderer enabled in brick");
                renderer.enabled = true;
            }

            // Enable all Colliders
            foreach (Collider c in rowGO.GetComponentsInChildren<Collider>(true))
            {
        Debug.Log("Collider enabled in brick");
                c.enabled = true;
            }

            rowGO.name = $"Row_{r + 1}";

            Row row = rowGO.GetComponent<Row>();
            row.rowNumber = r;
            row.bricksList = new List<BrickScript>();

            level.rowList.Add(row);

            for (int c = 0; c < COLS; c++)
            {
                if (grid[r][c] == 1)
                {
                    Vector3 pos = new Vector3(
                        c * xSpacing,
                        -r * ySpacing,
                        0
                    );

                    GameObject brickGO = Instantiate(brickPrefab, rowGO.transform);
                    brickGO.transform.localPosition = pos;

                    BrickScript brick = brickGO.GetComponent<BrickScript>();
                    brick.brickNumber = c;

                    row.bricksList.Add(brick);
                }
            }
        }

        level.GetAllBricksInAllRows();
    }

    void ClearExistingLevel()
    {
        foreach (Transform child in rowsParent)
        {
            Destroy(child.gameObject);
        }

        level.bricksList.Clear();
    }
}
