using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Row : MonoBehaviour
{
    public List<BrickScript> bricksList;
    public int rowNumber;

    int gameLevel;

    private void Awake()
    {
        gameLevel = LevelSelector.revealGameLevel;
        if (gameLevel > 10)
        {
            GenerateBricks();
        }
    }

    [ContextMenu("Find Bricks")]
    public void FindBricks()
    {
        BrickScript[] bricks = new BrickScript[gameObject.transform.childCount];
        for (int i = 0; i < this.transform.childCount; i++)
        {
            //bricksList.Add(transform.GetComponentsInChildren<BrickScript>());
            bricks = transform.GetComponentsInChildren<BrickScript>();
        }

        for (int i = 0; i < bricks.Length; i++)
        {
            bricksList.Add(bricks[i]);

        }
    }

    public void ClearBrickArrayAndList()
    {
        bricksList.Clear();
    }

    public List<BrickScript> GetBreakableBricks()
    {
        List<BrickScript> breakableBricks = new List<BrickScript>();

        if (LevelSelector.revealGameLevel < 11)
        {
            foreach (BrickScript brick in bricksList)
            {
                if (!brick.unbreakable)
                {
                    breakableBricks.Add(brick);
                }
            }
        }
        else
        {
            foreach (BrickScript brick in bricksList)
            {
                if (!brick.unbreakable && brick.gameObject.activeInHierarchy)
                {
                    breakableBricks.Add(brick);
                }
            }
        }

        return breakableBricks;
    }



    void GenerateBricks()
    {
        int probability = 0;
        if (rowNumber < 17)
        {
            for (int i = 0; i < 9; i++)
            {
                probability = Random.Range(0, 100);
                if (probability > 50)
                {
                    bricksList[i].gameObject.SetActive(true);
                }
                else
                {
                    bricksList[i].gameObject.SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < 9; i++)
            {
                probability = Random.Range(0, 100);
                if (probability < 25)
                {
                    bricksList[i].gameObject.SetActive(true);
                }
                else
                {
                    bricksList[i].gameObject.SetActive(false);
                }
            }
        }
    }
}
