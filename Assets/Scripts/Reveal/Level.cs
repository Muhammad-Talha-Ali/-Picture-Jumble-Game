using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    public List<Row> rowList;

    public List<BrickScript> bricksList = new List<BrickScript>();

    private void Start()
    {
        GetAllBricksInAllRows();
    }

    public void GetAllBricksInAllRows()
    {
        List<BrickScript> tempList;

        foreach (Row rowItem in rowList)
        {
            tempList = rowItem.GetBreakableBricks();

            bricksList.AddRange(tempList);
        }

    }

    public void RemoveBrick(BrickScript brick)
    {
        bricksList.Remove(brick);

        FindObjectOfType<RevealGameManager>().BrickDestroyed();

        if (bricksList.Count < 1)
        {
            Debug.Log("Level Complete");
            FindObjectOfType<RevealGameManager>().LevelCompletedSuccessfully();
            FindObjectOfType<BallManager>().StopBall();
        }
    }
}
