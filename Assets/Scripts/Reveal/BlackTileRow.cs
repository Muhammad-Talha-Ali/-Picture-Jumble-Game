using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackTileRow : MonoBehaviour
{
    public List<SpriteRenderer> spritesList;

    [ContextMenu("Find Sprites")]
    public void FindSprites()
    {
        SpriteRenderer[] sprites = new SpriteRenderer[gameObject.transform.childCount];
        for (int i = 0; i < this.transform.childCount; i++)
        {
            //bricksList.Add(transform.GetComponentsInChildren<BrickScript>());
            sprites = transform.GetComponentsInChildren<SpriteRenderer>();
        }

        for (int i = 0; i < sprites.Length; i++)
        {
            spritesList.Add(sprites[i]);

        }
    }

    public void FadeOut()
    {
        foreach (var tile in spritesList)
        {
            StartCoroutine(DoFadeOut(tile));
        }
    }

    IEnumerator DoFadeOut(SpriteRenderer sprite)
    {
        Color tempColor = sprite.color;
        
        while (tempColor.a > 0f)
        {
            tempColor.a -= Time.deltaTime / 3f;
            sprite.color = tempColor;

            if (tempColor.a <= 0f)
            {
                tempColor.a = 0f;
            }

            yield return null;
        }
        
        sprite.color = tempColor;
    }
}
