using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PaddleScript : MonoBehaviour
{
    [Header("Script References")]
    [SerializeField] MyPowerUpManager powerUpManagerInstance;
    [SerializeField] RevealGameManager revealGameManagerInstance;

    [Header("Paddle Related References")]
    [SerializeField] private List<GameObject> paddleList;
    [SerializeField] private GameObject[] gluePaddles;
    [SerializeField] Rigidbody2D rb;
    public float speed;
    float extraSpeed = 0/*1.25f*/;      //  1.25 is 25% of 5

    [Header("Transforms")]
    [SerializeField] Transform defaultPaddlePos;
    [SerializeField] Transform ballSpawnPosition;

    [Header("Laser Related References")]
    [SerializeField] GameObject laserPrefab;
    [SerializeField] Transform leftLaserPos;
    [SerializeField] Transform rightLaserPos;

    [Header("Rubber Sheild")]
    [SerializeField] GameObject rubberSheild;

    [Header("UI")]
    [SerializeField] Button fireLaserBtn;
    [SerializeField] Button rubberSheildBtn;

    float[] maxXArray = { 3.5f, 3.35f, 3.25f, 3.0f, 2.85f };
    float maxX = 3.35f;     // XL = 2.85,   L = 3.00,   M = 3.25,   S = 3.35,   XS = 3.5
    int paddleSize;
    int defaultPaddleSize = 1;
    Vector3 pos;
    private AudioManager _audioMG;

    bool isRightPressed = false;
    bool isLeftPressed = false;
    public bool laserPowerUp = false/*true*/;
    public bool isHomingMissileActive = false;

    float x;

    float deltaX;

    private void Awake()
    {
        //powerUpManagerInstance.OnPaddeGrowEvent += PaddleGrow;
        powerUpManagerInstance.OnStretchEvent += Stretch;
        powerUpManagerInstance.OnDoubleStretchEvent += DoubleStretch;
        powerUpManagerInstance.OnTrippleStretchEvent += TrippleStretch;
        powerUpManagerInstance.OnPaddeShrinkEvent += PaddleShrink;
        powerUpManagerInstance.OnExtraLifeGainedEvent += ExtraLife;
        powerUpManagerInstance.OnLaserPowerUpObtainedEvent += LaserObtained;
        powerUpManagerInstance.OnHomingMissileObtainedEvent += HomingMissileObtained;
        powerUpManagerInstance.OnCarpetBombEvent += CarpetBombActivate;
        powerUpManagerInstance.OnRubberSheildEvent += RubberSheildActivate;
        powerUpManagerInstance.OnLevelWarpEvent += LevelWarp;
        powerUpManagerInstance.OnPadSpeedUpEvent += PadSpeedUp;
    }


    void Start()
    {
        paddleSize = defaultPaddleSize;
        Debug.Log("New Max X value => " + maxX);

        MethodSubscriber();
        _audioMG = GetComponent<AudioManager>();
    }

    private void MethodSubscriber()
    {
        fireLaserBtn.onClick.AddListener(FireLaser);
        rubberSheildBtn.onClick.AddListener(ActivateRubberSheild);
    }

    public void Hit() 
    {
        _audioMG.Play("StandardHit");
    }


    public void ResetLaserPowerUp()
    {
        laserPowerUp = false;
        fireLaserBtn.gameObject.SetActive(false);
        leftLaserPos.gameObject.SetActive(false);
        rightLaserPos.gameObject.SetActive(false);
    }

    public void Sticky(bool isSticky) 
    {

        foreach (GameObject _g in gluePaddles) 
        {
            _g.SetActive(isSticky);
        }
    }

    public void ResetHomingMissilePowerUp()
    {
        isHomingMissileActive = false;
    }

    public void ResetPaddleSpeed()
    {
        extraSpeed = 0;
    }

    public void ResetPaddle()
    {
        this.transform.position = defaultPaddlePos.position;
        ResetPaddleSize();
    }

    void ResetPaddleSize()
    {
        Hide(paddleList[defaultPaddleSize]);
        defaultPaddleSize = 1;
        maxX = maxXArray[defaultPaddleSize];
        Show(paddleList[defaultPaddleSize]);
    }

    public void PaddleGrow()
    {
        if (paddleSize < 4)
        {
            paddleSize++;
            Debug.Log("new grow " + paddleSize);
            //PaddleSizeManager(paddleSize);
            int _newPaddleSize = paddleSize;
            Debug.Log("clamped paddlesize" + _newPaddleSize);
            Hide(paddleList[defaultPaddleSize]);
            Show(paddleList[_newPaddleSize]);
            maxX = maxXArray[_newPaddleSize];
            Debug.Log("New Max X value => " + maxX);
            defaultPaddleSize = _newPaddleSize;
            
        }
        //_audioMG.Play("Grow");

    }

    public void Stretch()
    {
        if (defaultPaddleSize < 2)
        {
            int _newPaddleSize = 2;
            Hide(paddleList[defaultPaddleSize]);
            Show(paddleList[_newPaddleSize]);
            maxX = maxXArray[_newPaddleSize];
            defaultPaddleSize = _newPaddleSize;
            _audioMG.Play("Grow");
        }
    }
    public void DoubleStretch()
    {
        if (defaultPaddleSize < 3)
        {
            int _newPaddleSize = 3;
            Hide(paddleList[defaultPaddleSize]);
            Show(paddleList[_newPaddleSize]);
            maxX = maxXArray[_newPaddleSize];
            defaultPaddleSize = _newPaddleSize;
            _audioMG.Play("Grow");
        }
    }
    public void TrippleStretch()
    {
        if (defaultPaddleSize < 4)
        {
            int _newPaddleSize = 4;
            Hide(paddleList[defaultPaddleSize]);
            Show(paddleList[_newPaddleSize]);
            maxX = maxXArray[_newPaddleSize];
            defaultPaddleSize = _newPaddleSize;
            _audioMG.Play("Grow");
        }
    }


    public void PaddleShrink()
    {

        //if (paddleSize > 0)
        //{
        //    paddleSize--;

        //    Debug.Log("new shrink " + paddleSize);
        //    //PaddleSizeManager(paddleSize);
        //    int _newPaddleSize = paddleSize;
        //    Debug.Log("clamped paddlesize" + _newPaddleSize);
        //    Hide(paddleList[defaultPaddleSize]);
        //    Show(paddleList[_newPaddleSize]);
        //    maxX = maxXArray[_newPaddleSize];
        //    Debug.Log("New Max X value => " + maxX);
        //    defaultPaddleSize = _newPaddleSize;
        //}

        int _newPaddleSize = 0;
        Hide(paddleList[defaultPaddleSize]);
        Show(paddleList[_newPaddleSize]);
        maxX = maxXArray[_newPaddleSize];
        defaultPaddleSize = _newPaddleSize;
        _audioMG.Play("Shrink");
    }

    public void ExtraLife()
    {
        revealGameManagerInstance.AddLife();
    }

    [ContextMenu("Activate Laser")]
    public void LaserObtained()
    {
        laserPowerUp = true;
        fireLaserBtn.gameObject.SetActive(true);
        leftLaserPos.gameObject.SetActive(true);
        rightLaserPos.gameObject.SetActive(true);
    }

    public void HomingMissileObtained()
    {
        isHomingMissileActive = true;
    }

    public void CarpetBombActivate()
    {
        revealGameManagerInstance.ActivateCarpetBomb();
    }

    public void RubberSheildActivate()
    {
        Debug.Log("RubberSheildActivate");
        PaddleShrink();
        ActivateRubberSheild();
        rubberSheildBtn.gameObject.SetActive(true);
        //revealGameManagerInstance.ActivateRubberSheild();
    }

    public void LevelWarp()
    {
        revealGameManagerInstance.StartLevelWarpCoroutine();
    }

    public void PadSpeedUp()
    {
        extraSpeed = 1.25f;
    }

    private void Show(GameObject paddle)
    {
        paddle.SetActive(true);
    }
    private void Hide(GameObject paddle)
    {
        paddle.SetActive(false);
    }

    void FixedUpdate()
    {
        //  <<<<<==============================================================================================================================================================================>>>>>
        //  <<<<<==========================================================     FOR UI BUTTONS CONTROLS    ====================================================================================>>>>>
        //  <<<<<==============================================================================================================================================================================>>>>>

        x = Input.GetAxis("Horizontal");

        //if (Input.GetKeyDown(KeyCode.F) && laserPowerUp)
        //{
        //    FireLaser();
        //}

        //if (isLeftPressed)
        //{
        //    //Debug.Log("left pressed = " + isLeftPressed);
        //    MoveLeft();
        //}
        //else if (isRightPressed)
        //{
        //    //Debug.Log("right pressed");
        //    MoveRight();
        //}
        //else
        //{
        //    Stop();
        //}

        if (x < 0/* || isLeftPressed*/)
        {
            MoveLeft();
        }
        if (x > 0/* || isRightPressed*/)
        {
            MoveRight();
        }
        if (x == 0)
        {
            Stop();
        }

        //pos = transform.position;
        //pos.x = Mathf.Clamp(pos.x, -maxX, maxX);
        //transform.position = pos;


        //  <<<<<==============================================================================================================================================================================>>>>>
        //  <<<<<==========================================================     FOR DRAG CONTROLS    ==========================================================================================>>>>>
        //  <<<<<==============================================================================================================================================================================>>>>>



        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(touch.position);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    deltaX = touchPos.x - transform.position.x;
                    break;

                case TouchPhase.Moved:
                    rb.MovePosition(new Vector2(touchPos.x - deltaX, transform.position.y));
                    break;

                case TouchPhase.Ended:
                    rb.linearVelocity = Vector2.zero;
                    break;
            }
        }

    }

    private void LateUpdate()
    {
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, -maxX, maxX), transform.position.y, transform.position.z);
    }

    void MoveLeft()
    {
        Debug.Log("moving left");
        rb.linearVelocity = new Vector2(-(speed + extraSpeed), 0);
    }

    void MoveRight()
    {
        Debug.Log("moving right");
        rb.linearVelocity = new Vector2((speed + extraSpeed), 0);
    }

    void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    public void MovePaddleLeftPointerDown()
    {
        isLeftPressed = true;
        Debug.Log("left " + isLeftPressed);
    }
    public void MovePaddleLeftPointerUp()
    {
        isLeftPressed = false;
        Debug.Log("left " + isLeftPressed);
    }
    public void MovePaddleRightPointerDown()
    {
        isRightPressed = true;
        Debug.Log("right " + isRightPressed);
    }
    public void MovePaddleRightPointerUp()
    {
        isRightPressed = false;
        Debug.Log("right " + isRightPressed);
    }

    public void FireLaser()
    {
        Debug.Log("in FireLaser Method");
        if (laserPowerUp)
        {
            Debug.Log("Pew Pew");

            GameObject laserLeft = Instantiate(laserPrefab, leftLaserPos.transform.position, leftLaserPos.transform.rotation);
            GameObject laserRight = Instantiate(laserPrefab, rightLaserPos.transform.position, rightLaserPos.transform.rotation);

            laserLeft.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 250);
            laserRight.GetComponent<Rigidbody2D>().AddForce(Vector2.up * 250);

            _audioMG.Play("Laser");
        }
    }

    void ActivateRubberSheild()
    {
        Debug.Log("ActivateRubberSheild");
        rubberSheild.SetActive(true);
        rubberSheildBtn.gameObject.SetActive(false);
    }
}
