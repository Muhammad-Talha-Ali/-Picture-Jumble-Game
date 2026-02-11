using UnityEngine;

public class Laser : MonoBehaviour
{
    private float speed = 10.0f;
    public Vector2 target;
    public Transform Target;
    private Vector2 position;

    PaddleScript paddleInstance;

    /// <summary>
    /// need to apply a bool variable to check if Block homing missile is active and only then move projectile towards brick
    /// </summary>




    private void Start()
    {
        paddleInstance = FindObjectOfType<PaddleScript>();

        float temp = 100f;
        BrickScript[] bricks = FindObjectsOfType<BrickScript>();
        foreach (var brick in bricks)
        {
            float distance = Vector2.Distance(this.transform.position, brick.transform.position);

            if (distance < temp)
            {
                temp = distance;
                target = brick.transform.position;
                Target = brick.transform;
            }
        }
        //target = new Vector2(0.0f, 0.0f);
        position = gameObject.transform.position;
        //Debug.Break();
    }

    private void Update()
    {
        if (paddleInstance.isHomingMissileActive)
        {
            try
            {
                if (!Target.gameObject.activeInHierarchy)
                {
                    //Destroy(this.gameObject);
                    //return;
                    Debug.Log("In try block");
                }
            }
            catch
            {
                Debug.Log("In catch block");
                Destroy(gameObject);
            }

            //Debug.Log("In movetowards");
            float step = speed * Time.deltaTime;

            // move sprite towards the target location
            transform.position = Vector2.MoveTowards(transform.position, target, step); 
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        //if (collision.transform.tag == TagClass.Brick)
        //{
        //    //collision.gameObject.SetActive(false);
        //    Destroy(this);
        //}

        if (collision.transform.tag == TagClass.Wall)
        {
            Debug.Log("laser Hit Wall");
            Destroy(this.gameObject);
        }
    }
}
