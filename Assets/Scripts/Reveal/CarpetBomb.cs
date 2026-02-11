using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarpetBomb : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.transform.tag == TagClass.Wall)
        {
            Debug.Log("carpet bomb Hit Wall");
            FindObjectOfType<RevealGameManager>().RemoveCBFromList(this.gameObject);
            Destroy(this.gameObject);
        }
    }
}
