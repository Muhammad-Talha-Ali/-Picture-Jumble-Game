using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (collision.transform.tag == TagClass.Brick)
        //{
        //    //collision.gameObject.SetActive(false);
        //    Destroy(this);
        //}

        if (collision.transform.tag == TagClass.Wall)
        {
            Debug.Log("Hit Wall");
            Destroy(this.gameObject);
        }
    }
}
