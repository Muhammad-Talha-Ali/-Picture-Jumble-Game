using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PictureJumbleController : MonoBehaviour
{
    [SerializeField] private PictureJumbleGameManager jumbleGameManagerInstance;

    [SerializeField] private int sliceXCount;
    [SerializeField] private int sliceYCount;

    [SerializeField] private LayerMask blockLayer;

    [SerializeField] private List<Transform> fixedBlockList = new List<Transform>();    //
    [SerializeField] private List<Transform> blockList = new List<Transform>();         //
    [SerializeField] private List<Vector2> blockPos = new List<Vector2>();              //

    [SerializeField] private Transform hitblock;    //
    [SerializeField] private Transform emptyBlock;  //

    [SerializeField] private int previousIndex;     //
    [SerializeField] private int shufflesRemain;    //

    [SerializeField] private AudioSource aSource;
    [SerializeField] private AudioClip slidingSound;
    [SerializeField] private AudioClip winSound;

    [SerializeField] private Vector3 startBlockScale;   //

    [SerializeField] private bool blockIsMoving;
    [SerializeField] private bool puzzleCompleted;

    private void Start()
    {
        jumbleGameManagerInstance = FindObjectOfType<PictureJumbleGameManager>();

        //Save original piece scale
        startBlockScale = transform.GetChild(0).localScale;

        //Store information and reduce piece scale
        foreach (Transform t in transform)
        {
            blockList.Add(t);
            fixedBlockList.Add(t);
            blockPos.Add(t.position);

            t.localScale *= 0.96f;
        }

        //Set last block as empty block
        emptyBlock = blockList[blockList.Count - 1];

        //How many times we need to shuffle puzzle? 3 x 3 = 9 suffles
        shufflesRemain = sliceXCount * sliceYCount;

        previousIndex = blockList.Count - 1;

        //Disable empty block SpriteRenderer
        blockList[blockList.Count - 1].GetComponent<SpriteRenderer>().enabled = false;

        //Suffle when the game start
        StartCoroutine(ShufflePuzzle(shufflesRemain * 3));

    }

    void Update()
    {
        //Mouse click to select near pieces from empty piece
        //pieces == block
        Vector2 currentMousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(currentMousePos, Camera.main.transform.forward, 50f, blockLayer);

        if (!puzzleCompleted && !blockIsMoving && Input.GetMouseButtonDown(0))
        {
            if (hit.collider != null)
            {
                hitblock = hit.transform;
                LimitVerification();
            }
        }
    }

    //If selected block/pece is near empty block
    private void LimitVerification()
    {
        if (blockList.IndexOf(hitblock) == -1) return;

        int[] offsets =
          {
            1,
            -1,
            sliceYCount,
            -sliceYCount
        };

        int emptyBlockIndex = blockList.IndexOf(emptyBlock);
        int hitblockIndex = blockList.IndexOf(hitblock);

        for (int a = 0; a < offsets.Length; a++)
        {
            if (emptyBlockIndex + offsets[a] == hitblockIndex &&
                (blockPos[emptyBlockIndex].x.ToString("F3").Equals(blockPos[hitblockIndex].x.ToString("F3")) ||
                 blockPos[emptyBlockIndex].y.ToString("F3").Equals(blockPos[hitblockIndex].y.ToString("F3"))))
            {
                StartCoroutine(ChangePosition((int)emptyBlockIndex, (int)hitblockIndex));
                break;
            }
        }
    }

    //Used to change empty block to selected block
    private IEnumerator ChangePosition(int movedIndex, int targetIndex)
    {
        jumbleGameManagerInstance.UpdateMoves();

        blockIsMoving = true;

        Transform movedBlock = blockList[movedIndex];
        Transform targetBlock = blockList[targetIndex];

        aSource.pitch = Random.Range(0.9f, 1.1f);
        aSource.PlayOneShot(slidingSound);

        while ((Vector2)movedBlock.position != blockPos[targetIndex] ||
            (Vector2)targetBlock.position != blockPos[movedIndex])
        {
            movedBlock.position = Vector2.MoveTowards(movedBlock.position, blockPos[targetIndex], 5 * Time.deltaTime);
            targetBlock.position = Vector2.MoveTowards(targetBlock.position, blockPos[movedIndex], 5 * Time.deltaTime);
            yield return null;
        }

        blockList[movedIndex] = targetBlock;
        blockList[targetIndex] = movedBlock;

        hitblock = null;

        OrderVerification();
    }

    //Is called to Suffle pieces
    private IEnumerator ShufflePuzzle(int shufflesRemain)
    {
        blockIsMoving = true;

        int[] offsets = { 1, -1, sliceYCount, -sliceYCount };


        while (shufflesRemain > 0)
        {
            int hitblockIndex = blockList.IndexOf(emptyBlock);

            int offset = Random.Range(0, offsets.Length);

            int moveBlockToIndex = hitblockIndex + offsets[offset];
            if (moveBlockToIndex != previousIndex)
            {
                if (
                    (moveBlockToIndex >= 0 &&
                    moveBlockToIndex < blockList.Count) &&
                    (blockPos[moveBlockToIndex].x.ToString("F3").Equals(blockPos[hitblockIndex].x.ToString("F3")) ||
                    blockPos[moveBlockToIndex].y.ToString("F3").Equals(blockPos[hitblockIndex].y.ToString("F3")))
                    )
                {
                    previousIndex = hitblockIndex;

                    Transform movedBlock = blockList[hitblockIndex];
                    Transform targetBlock = blockList[moveBlockToIndex];

                    while ((Vector2)movedBlock.position != blockPos[moveBlockToIndex] ||
                        (Vector2)targetBlock.position != blockPos[hitblockIndex])
                    {

                        movedBlock.position = Vector2.MoveTowards(movedBlock.position, blockPos[moveBlockToIndex], 50 * Time.deltaTime);
                        targetBlock.position = Vector2.MoveTowards(targetBlock.position, blockPos[hitblockIndex], 50 * Time.deltaTime);
                        yield return null;
                    }

                    blockList[hitblockIndex] = targetBlock;
                    blockList[moveBlockToIndex] = movedBlock;

                    shufflesRemain--;
                }

            }
            yield return null;
        }

        blockIsMoving = false;

    }

    private void OrderVerification()
    {
        bool isWrong = false;

        for (int i = 0; i < fixedBlockList.Count; i++)
        {
            if (!fixedBlockList[i].Equals(blockList[i]))
            {
                isWrong = true;
                break;

            }
        }

        blockIsMoving = false;

        if (isWrong) return;

        blockList[blockList.Count - 1].GetComponent<SpriteRenderer>().enabled = true;

        for (int i = 0; i < blockList.Count; i++)
        {
            blockList[i].localScale = startBlockScale;
        }

        puzzleCompleted = true;
        aSource.PlayOneShot(winSound);

        jumbleGameManagerInstance.LevelCompletedSuccessfully();
    }

    //Call this to reorder puzzle for the second... time
    public void ReorderPuzzle()
    {
        if (blockIsMoving) return;

        foreach (Transform t in transform)
        {
            t.localScale = startBlockScale * 0.96f;
        }
        if (puzzleCompleted)
        {
            blockList[blockList.Count - 1].GetComponent<SpriteRenderer>().enabled = false;
            puzzleCompleted = false;

        }
        shufflesRemain = sliceXCount * sliceYCount;
        StartCoroutine(ShufflePuzzle(shufflesRemain * 3));
    }
}
