using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackTilesRowManager : MonoBehaviour
{
    public List<BlackTileRow> blackTileRowsList;

    public void RemoveBlackBGSprite(int rowNum, int brickNum)
    {
        blackTileRowsList[rowNum].spritesList[brickNum].GetComponent<SpriteRenderer>().enabled = false;

    }

    public void CallFadeOutOnEachListElement()
    {
        foreach (var row in blackTileRowsList)
        {
            row.FadeOut();
        }
    }
}
