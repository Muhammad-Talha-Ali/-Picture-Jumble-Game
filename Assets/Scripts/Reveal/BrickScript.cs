/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickScript : MonoBehaviour
{
    [Header("Sprite List")]
    [SerializeField] List<Sprite> brickSprites;
    [SerializeField] GameObject destroyed;

    
    
    [Header("Colours")]
    [SerializeField] Color blue;
    [SerializeField] Color darkBlue;
    [SerializeField] Color brown;
    [SerializeField] Color darkGreen;
    [SerializeField] Color green;
    [SerializeField] Color orange;
    [SerializeField] Color purple;
    [SerializeField] Color red;
    [SerializeField] Color yellow;
    [SerializeField] Color black;

    [Header("boolians")]
    [SerializeField] bool isTesting;
    [SerializeField] bool isBlue;
    [SerializeField] bool isDarkBlue;
    [SerializeField] bool isBrown;
    [SerializeField] bool isDarkGreen;
    [SerializeField] bool isGreen;
    [SerializeField] bool isOrange;
    [SerializeField] bool isPurple;
    [SerializeField] bool isRed;
    [SerializeField] bool isYellow;
    [SerializeField] bool isBlack;

    private AudioManager _audioMG;

    public SpriteRenderer spriteRenderer { get; private set; }
    [Space]
    public Sprite[] states = new Sprite[0];
    public int health { get; private set; }
    public int points = 100;
    public bool unbreakable;

    public int brickNumber;
    int rowNum;

    RevealGameManager revealGameManagerInstance;
    BlackTilesRowManager blackTilesRowManagerInstance;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        _audioMG = GetComponent<AudioManager>();
    }

    private void Start()
    {
        if (isTesting)
        {
            GetBrickInfo();
        }

        ResetBrick();

        revealGameManagerInstance = FindObjectOfType<RevealGameManager>();
        blackTilesRowManagerInstance = FindObjectOfType<BlackTilesRowManager>();
        rowNum = transform.GetComponentInParent<Row>().rowNumber;
    }

    //  for testing - client request
    void GetBrickInfo()
    {
        Debug.Log("in GetBrickInfo");

        if (isBlue)
        {
            spriteRenderer.color = blue;
            health = PlayerPrefs.GetInt("BlueBrickHits");
            //spriteRenderer.sprite = brickSprites[health - 1];

            //for (int i = 0; i < health; i++)
            //{
            //    states[i] = brickSprites[i];
            //}
        }
        else if (isDarkBlue)
        {
            spriteRenderer.color = darkBlue;
            health = PlayerPrefs.GetInt("DarkBlueBrickHits");
        }
        else if (isBrown)
        {
            spriteRenderer.color = brown;
            health = PlayerPrefs.GetInt("BrownBrickHits");
        }
        else if (isDarkGreen)
        {
            spriteRenderer.color = darkGreen;
            health = PlayerPrefs.GetInt("DarkGreenBrickHits");
        }
        else if (isGreen)
        {
            spriteRenderer.color = green;
            health = PlayerPrefs.GetInt("GreenBrickHits");
        }
        else if (isOrange)
        {
            spriteRenderer.color = orange;
            health = PlayerPrefs.GetInt("OrangeBrickHits");
        }
        else if (isPurple)
        {
            spriteRenderer.color = purple;
            health = PlayerPrefs.GetInt("PurpleBrickHits");
        }
        else if (isRed)
        {
            spriteRenderer.color = red;
            health = PlayerPrefs.GetInt("RedBrickHits");
        }
        else if (isYellow)
        {
            spriteRenderer.color = yellow;
            health = PlayerPrefs.GetInt("YellowBrickHits");
        }
        else if (isBlack)
        {
            spriteRenderer.color = black;
            health = PlayerPrefs.GetInt("BlackBrickHits");
        }

        //spriteRenderer.sprite = brickSprites[health - 1];

        //states = new Sprite[health];

        //for (int i = 0; i < health; i++)
        //{
        //    states[i] = brickSprites[i];
        //}

        //  <<<----------------------------------------------------------------------------------->>>

        int levelNumber = LevelSelector.revealGameLevel;

        if (levelNumber <= 15)
        {
            health = 1;
        }
        else if (levelNumber > 15 && levelNumber <= 30)
        {
            health = 2;
        }
        else if (levelNumber > 30 && levelNumber <= 50)
        {
            health = 3;
        }
        else if (levelNumber > 50 && levelNumber <= 100)
        {
            health = 4;
        }
        else if (levelNumber > 100 && levelNumber <= 200)
        {
            health = 5;
        }
        else if (levelNumber > 200 && levelNumber <= 400)
        {
            health = 6;
        }
        
        spriteRenderer.sprite = brickSprites[health - 1];

        states = new Sprite[health];

        for (int i = 0; i < health; i++)
        {
            states[i] = brickSprites[i];
        }

        //  <<<----------------------------------------------------------------------------------->>>
    }

    public void ResetBrick()
    {
        gameObject.SetActive(true);

        if (!isTesting)
        {
            if (!unbreakable)
            {
                health = states.Length;
                spriteRenderer.sprite = states[health - 1];
            }
        }
    }

    private void Hit()
    {
        if (unbreakable)
        {
            if (revealGameManagerInstance.isKeyActive)
            {
                unbreakable = false;
            }
            return;
        }
        //_audioMG.Play("Shit");
        health--;
         

        if (health <= 0)
        {
            //gameObject.SetActive(false);
            FindObjectOfType<Level>().RemoveBrick(this);
            blackTilesRowManagerInstance.RemoveBlackBGSprite(rowNum, brickNumber);
            Destroy(this.gameObject);
            Collapse(destroyed);
        }
        else
        {
            spriteRenderer.sprite = states[health - 1];
        }

        FindObjectOfType<RevealGameManager>().Hit(this);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == TagClass.Ball)
        {
            //Debug.Log("Hit");
            Hit();
        }
        if (collision.gameObject.tag == TagClass.Laser)
        {
            Debug.Log("Hit by Laser");
            Destroy(collision.gameObject);
            Hit();
        }
        if (collision.gameObject.tag == TagClass.CarpetBomb)
        {
            Debug.Log("Hit by Carpet Bomb");
            FindObjectOfType<RevealGameManager>().RemoveCBFromList(collision.gameObject);
            Destroy(collision.gameObject);
            Hit();
        }
    }


    private GameObject Collapse(GameObject collapseAnimation)
    {
        return Instantiate(collapseAnimation, transform.position, transform.rotation);

    }
}
*/using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrickScript : MonoBehaviour
{
    [Header("Sprite List")]
    [SerializeField] List<Sprite> brickSprites;
    [SerializeField] GameObject destroyed;

    [Header("Colours")]
    [SerializeField] Color blue;
    [SerializeField] Color darkBlue;
    [SerializeField] Color brown;
    [SerializeField] Color darkGreen;
    [SerializeField] Color green;
    [SerializeField] Color orange;
    [SerializeField] Color purple;
    [SerializeField] Color red;
    [SerializeField] Color yellow;
    [SerializeField] Color black;

    [Header("Booleans")]
    [SerializeField] bool isTesting;
    [SerializeField] bool isBlue;
    [SerializeField] bool isDarkBlue;
    [SerializeField] bool isBrown;
    [SerializeField] bool isDarkGreen;
    [SerializeField] bool isGreen;
    [SerializeField] bool isOrange;
    [SerializeField] bool isPurple;
    [SerializeField] bool isRed;
    [SerializeField] bool isYellow;
    [SerializeField] bool isBlack;

    private AudioManager _audioMG;

    public SpriteRenderer spriteRenderer { get; private set; }

    [Space]
    public Sprite[] states = new Sprite[0];
    public int health { get; private set; }
    public int points = 100;
    public bool unbreakable;

    public int brickNumber;
    int rowNum;

    RevealGameManager revealGameManagerInstance;
    BlackTilesRowManager blackTilesRowManagerInstance;

    #region UNITY LIFECYCLE

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        _audioMG = GetComponent<AudioManager>();
    }

    private void Start()
    {
        // Try to find Reveal manager
        revealGameManagerInstance = FindObjectOfType<RevealGameManager>();

        // 🟢 CHALLENGE MODE (no RevealGameManager in scene)
        if (revealGameManagerInstance == null)
        {
            // Challenge bricks are initialized externally
            EnableCoreComponents();
            return;
        }

        // 🔵 REVEAL MODE
        if (isTesting)
            GetBrickInfo();

        ResetBrick();

        blackTilesRowManagerInstance = FindObjectOfType<BlackTilesRowManager>();

        Row row = GetComponentInParent<Row>();
        if (row != null)
            rowNum = row.rowNumber;
    }

    #endregion

    #region CHALLENGE MODE INIT

    /// <summary>
    /// Call this immediately after instantiating a brick in Challenge mode
    /// </summary>
    public void InitForChallenge(Sprite sprite, int hp)
    {
        isTesting = false;
        unbreakable = false;

        health = Mathf.Max(1, hp);

        states = new Sprite[health];
        for (int i = 0; i < health; i++)
            states[i] = sprite;

        spriteRenderer.sprite = sprite;

        EnableCoreComponents();
    }

    void EnableCoreComponents()
    {
        gameObject.SetActive(true);
        enabled = true;
        Debug.Log("enabled in brick");
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = true;
    }

    #endregion

    #region REVEAL MODE SETUP

    void GetBrickInfo()
    {
        if (isBlue) { spriteRenderer.color = blue; health = PlayerPrefs.GetInt("BlueBrickHits"); }
        else if (isDarkBlue) { spriteRenderer.color = darkBlue; health = PlayerPrefs.GetInt("DarkBlueBrickHits"); }
        else if (isBrown) { spriteRenderer.color = brown; health = PlayerPrefs.GetInt("BrownBrickHits"); }
        else if (isDarkGreen) { spriteRenderer.color = darkGreen; health = PlayerPrefs.GetInt("DarkGreenBrickHits"); }
        else if (isGreen) { spriteRenderer.color = green; health = PlayerPrefs.GetInt("GreenBrickHits"); }
        else if (isOrange) { spriteRenderer.color = orange; health = PlayerPrefs.GetInt("OrangeBrickHits"); }
        else if (isPurple) { spriteRenderer.color = purple; health = PlayerPrefs.GetInt("PurpleBrickHits"); }
        else if (isRed) { spriteRenderer.color = red; health = PlayerPrefs.GetInt("RedBrickHits"); }
        else if (isYellow) { spriteRenderer.color = yellow; health = PlayerPrefs.GetInt("YellowBrickHits"); }
        else if (isBlack) { spriteRenderer.color = black; health = PlayerPrefs.GetInt("BlackBrickHits"); }

        int levelNumber = LevelSelector.revealGameLevel;

        if (levelNumber <= 15) health = 1;
        else if (levelNumber <= 30) health = 2;
        else if (levelNumber <= 50) health = 3;
        else if (levelNumber <= 100) health = 4;
        else if (levelNumber <= 200) health = 5;
        else health = 6;

        health = Mathf.Clamp(health, 1, brickSprites.Count);

        spriteRenderer.sprite = brickSprites[health - 1];

        states = new Sprite[health];
        for (int i = 0; i < health; i++)
            states[i] = brickSprites[i];
    }

    public void ResetBrick()
    {
        gameObject.SetActive(true);

        if (!isTesting && !unbreakable && states.Length > 0)
        {
            health = states.Length;
            spriteRenderer.sprite = states[health - 1];
        }
    }

    #endregion

    #region DAMAGE / COLLISION

    private void Hit()
    {
        if (unbreakable)
        {
            if (revealGameManagerInstance != null && revealGameManagerInstance.isKeyActive)
                unbreakable = false;
            return;
        }

        health--;

        if (health <= 0)
        {
            FindObjectOfType<Level>()?.RemoveBrick(this);

            if (blackTilesRowManagerInstance != null)
                blackTilesRowManagerInstance.RemoveBlackBGSprite(rowNum, brickNumber);

            Destroy(gameObject);
            Collapse(destroyed);
        }
        else if (states.Length > 0)
        {
            spriteRenderer.sprite = states[health - 1];
        }

        revealGameManagerInstance?.Hit(this);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(TagClass.Ball))
        {
            Hit();
        }
        else if (collision.gameObject.CompareTag(TagClass.Laser))
        {
            Destroy(collision.gameObject);
            Hit();
        }
        else if (collision.gameObject.CompareTag(TagClass.CarpetBomb))
        {
            revealGameManagerInstance?.RemoveCBFromList(collision.gameObject);
            Destroy(collision.gameObject);
            Hit();
        }
    }

    #endregion

    GameObject Collapse(GameObject collapseAnimation)
    {
        return Instantiate(collapseAnimation, transform.position, transform.rotation);
    }
}
