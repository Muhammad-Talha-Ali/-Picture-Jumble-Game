using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallScript : MonoBehaviour
{
    [SerializeField] MyDepenciesManager dependenciesManagerInstance;
    [SerializeField] RevealGameManager gameManagerInstance;
    [SerializeField] MyPowerUpManager powerUpManagerInstance;
    [SerializeField] BallManager ballManagerInstance;
    [SerializeField] PaddleScript paddleScriptInstance;
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float ballForce;
    [SerializeField] GameObject paddle;
    [SerializeField] Transform ballSpawnPosition;
    [SerializeField] Sprite normalBall_txt;
    [SerializeField] Sprite gooBall_txt;
    // To prevent ball being stuck in horizontal loop
    [SerializeField] int wallHits;

    //  6.4, 8, 9.6 ---> ball speeds
    private float _ballvelocity = 8;

    private bool ballIsStarted = false;
    private bool gameStarted = false;
    private bool gameOver = false;

    Vector2 stickyDir;

    private AudioManager _audioMG;


    //  <----- Timer Related Objects ----->
    //[Header("Timer Related Objects")]
    //[SerializeField] TMP_Text timerValueTxt;

    private bool isBallSpeedUpTimerRunning;
    private bool isBallSpeedDownTimerRunning;
    float counter;
    
    public bool GameOver
    {
        get { return gameOver; }
        set { gameOver = value; }
    }

    public float ballVelocity
    {
        get { return _ballvelocity; }
        set { _ballvelocity = value; }
    }

    private void Awake()
    {
        _audioMG = GetComponent<AudioManager>();
        dependenciesManagerInstance = FindObjectOfType<MyDepenciesManager>();
        gameManagerInstance = dependenciesManagerInstance.revealGameManagerInstance;
        powerUpManagerInstance = dependenciesManagerInstance.myPowerUpManagerInstance;
        ballManagerInstance = dependenciesManagerInstance.ballManagerInstance;
        paddleScriptInstance = dependenciesManagerInstance.myPaddleScriptInstance;
        paddle = dependenciesManagerInstance.paddleGameObject;
        ballSpawnPosition = dependenciesManagerInstance.ballSpawnPosition;
        
        //powerUpManagerInstance.OnBallSpeedUpEvent += BallSpeedUp;
        //powerUpManagerInstance.OnBallSpeedDownEvent += BallSpeedDown;
        //powerUpManagerInstance.OnBallMultiplierEvent += BallMultiply;
        //powerUpManagerInstance.OnBallStickEvent += BallStick;
    }

    void Start()
    {
        //Debug.Log("stickyDir=" + stickyDir.x);
    }


    void Update()
    {
        if (GameOver) return;

        //Debug.Log($"ball speed => {rb.velocity.magnitude}");
        if (Input.GetKeyDown(KeyCode.Space) && !ballIsStarted && !gameManagerInstance.gameOver)
        {
            LaunchTheBall();
        }

    }

    private void BallSpeedUp()
    {
        Debug.Log("in ball speed up");
        Debug.Log($"ball speed => {rb.linearVelocity.magnitude}");
        rb.AddForce(rb.linearVelocity * 10);
        _ballvelocity = 9.6f;
        StartBallSpeedUpTimer(5f);
        Debug.Log($"ball speed => {rb.linearVelocity.magnitude}");
        Debug.Log($"editor paused here");
        Debug.Break();
    }
    private void BallSpeedDown()
    {
        Debug.Log("in ball speed down");
        Debug.Log($"ball speed => {rb.linearVelocity.magnitude}");
        rb.AddForce(rb.linearVelocity * -10);
        _ballvelocity = 6.4f;
        StartBallSpeedDownTimer(5f);
        Debug.Log($"ball speed => {rb.linearVelocity.magnitude}");
        Debug.Log($"editor paused here");
        Debug.Break();
    }
    private void BallMultiply()
    {
        Debug.Log("In ball multiply method");
        
        //gameManagerInstance.AddBall();
        
        //ballManagerInstance.AddBall();

        //GameObject newBall = Instantiate(gameManagerInstance.ballPrefab);
        //newBall.transform.position = this.transform.position;
        ////newBall.GetComponent<Rigidbody2D>().isKinematic = false;
        ////Debug.Log($"isKinematic val: {newBall.GetComponent<Rigidbody2D>().isKinematic}");
        ////newBall.GetComponent<Rigidbody2D>().AddForce(new Vector2(ballForce, ballForce));
        //newBall.GetComponent<BallScript>().rb.isKinematic = false;
        //newBall.GetComponent<BallScript>().rb.AddForce(new Vector2(ballForce, ballForce));
        //newBall.GetComponent<BallScript>().LaunchTheBall();

        //gameManagerInstance.ballCount++;
        //gameManagerInstance.ballsList.Add(newBall);
    }

    public void BallStick()
    {
        //gameManagerInstance.Sticky();
        //paddleScriptInstance.Sticky();
        GetComponent<SpriteRenderer>().sprite = gooBall_txt;
    }

    public void LaunchTheBall()
    {
        if (!ballIsStarted && !gameManagerInstance.gameOver)
        {
            Debug.Log("ball launched");
            transform.SetParent(null);

            rb.isKinematic = false;

            int rand = Random.Range(0, 4);
            int ballLaunchDirection = 0;

            switch (rand)
            {
                case 0:
                    ballLaunchDirection = -180;
                    break;
                case 1:
                    ballLaunchDirection = -45;
                    break;
                case 2:
                    ballLaunchDirection = 180;
                    break;
                case 3:
                    ballLaunchDirection = 45;
                    break;
                default:
                    ballLaunchDirection = 180;
                    break;
            }

            Debug.Log($"random value: {rand}");
            Debug.Log($"ballLaunchDirection: {ballLaunchDirection}");

            Vector2 force = new Vector2();

            //force.x = Random.Range(-90f, 90f);
            //force.y = -1f;

            force.x = ballLaunchDirection;
            force.y = ballForce;

            //  need to insert a condition here which checks if sticky power up is active and launches ball or applies force in the corresponding direction according to the position of the ball on the paddle
            if (gameManagerInstance.isSticky)
            {
                //Debug.Break();
                if (stickyDir.x != 0 && stickyDir.y != 0)
                {
                    Debug.Log("in launch ball sticky IF");
                    GetComponent<Rigidbody2D>().AddForce(stickyDir * ballForce * 1.41f);
                }
                else
                {
                    Debug.Log("in launch ball sticky ELSE");
                    rb.AddForce(force.normalized * 400);
                }
                //GetComponent<Rigidbody2D>().AddForce(stickyDir * (force.normalized * 400));
            }
            else
            {
                //      a random direction in which the ball launches
                rb.AddForce(force.normalized * 400/**ballForce*/);        //  multiply by 400 to match velocity.magnitude = 8
                                                                          //rb.AddForce(new Vector2(/*ballForce*//*ballLaunchDirection*/, ballForce));
            }


            //gameStarted = true;
            ballIsStarted = true;
            Debug.Log($"Ball Speed: {rb.linearVelocity.magnitude}"); 
        }
    }

    void ResetBall()
    {
        Debug.Log("reseting ball");
        Debug.Log($"Game over value => {gameOver}");
        transform.SetParent(paddle.transform);

        rb.isKinematic = true;
        ballIsStarted = false;

        //  needs work
        if(!gameManagerInstance.isSticky)
            this.transform.position = ballSpawnPosition.position;

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        _audioMG.audioSource.pitch = 1.0f;

        if (collision.gameObject.tag == TagClass.Paddle)
        {
            wallHits = 0;
            _audioMG.audioSource.pitch = 0.5f;
            //Debug.Log("collided with paddle");

            // Calculate hit Factor
            
            float x = hitFactor(transform.position,
                              collision.transform.position,
                              collision.collider.bounds.size.x);

            // Calculate direction, set length to 1
            Vector2 dir = new Vector2(x, 1).normalized;

            //Debug.Log($"dir value => {dir}");
            //Debug.Log($"dir * ballVelocity value => {dir * _ballvelocity}");


            if (gameManagerInstance.isSticky)
            {
                stickyDir = dir;
                rb.linearVelocity = Vector3.zero;
                ResetBall();
                return;
            }


            // Set Velocity with dir * speed
            GetComponent<Rigidbody2D>().linearVelocity = dir * _ballvelocity/*8*/;
        }

        if (collision.gameObject.tag == TagClass.Brick)
        {
            wallHits = 0;
            _audioMG.audioSource.pitch = 1.1f;
            if (!collision.gameObject.GetComponent<BrickScript>().unbreakable)
            {
                int random = Random.Range(0, 11);
                if (random > 5)
                {
                    powerUpManagerInstance.SpawnPowerup(collision.transform.position);
                }
                else
                {
                    //_gameManager.SpawnCoin(collision.transform.position, collision.collider.tag);
                } 
            }

            //_gameManager.BricksCountRefresh();
            //Destroy(collision.gameObject); 
        }

        if (collision.gameObject.tag == TagClass.Wall)
        {
                        wallHits += 1;
        }

        if (wallHits > 6) {
            rb.AddForce(-transform.up * 80);
            wallHits = 0;
        }

        _audioMG.Play("StandardHit");
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == TagClass.DeadZone)
        {
            Debug.Log("collided with dead zone");
            rb.linearVelocity = Vector3.zero;
            _audioMG.Play("Dead");
            ballManagerInstance.DestroyBall(this.gameObject);
            //paddleScriptInstance.ResetPaddle();
            //paddleScriptInstance.ResetLaserPowerUp();
            StopBallSpeedUpTimer();
            StopBallSpeedDownTimer();


            // reset isSticky bool
            //gameManagerInstance.isSticky = false;
            
            // reset ball velocity
            _ballvelocity = 8;

            // destroy all power ups that were spawned and were still in air
            //powerUpManagerInstance.DestroyAllActivePowerUpsInAir();

            //ResetBall();
            //      reset ball speed, power ups, destroy any power ups that were spawaned and still alive
        }
    }

    float hitFactor(Vector2 ballPos, Vector2 paddlePos, float paddleWidth)
    {
        // ascii art:
        //
        // 1  -0.5  0  0.5   1  <- x value
        // ===================  <- racket
        //
        return (ballPos.x - paddlePos.x) / paddleWidth;
    }


    public void TurnKinematicOff()
    {
        rb.isKinematic = false;
    }

    #region TIMER FUNCTIONS

    #region speed UP timer
    public void StartBallSpeedUpTimer(float time)
    {
        StartCoroutine(CountdownTimer(time));
    }
    public void StopBallSpeedUpTimer()
    {
        isBallSpeedUpTimerRunning = false;
    }
    public void ResetBallSpeedUpTimer()
    {
        isBallSpeedUpTimerRunning = false;
    }
    public IEnumerator CountdownTimer(float time)
    {
        Debug.Log("Starting -> CountdownTimer");

        isBallSpeedUpTimerRunning = true;

        counter = time;

        //float minutes;
        //float seconds;


        while ((counter > 0) && isBallSpeedUpTimerRunning)
        {
            yield return new WaitForSeconds(1);

            //minutes = Mathf.Floor(counter / 60);
            //seconds = Mathf.RoundToInt(counter % 60);
            //timerValueTxt.SetText(string.Format("{0:00} : {1:00}", minutes, seconds));

            counter--;
        }

        Debug.Log("time over");

        if (isBallSpeedUpTimerRunning)
        {
            rb.AddForce(rb.linearVelocity * -8);
            _ballvelocity = 8f;
            Debug.Log($"editor paused here");
            Debug.Break();
        }

        ResetBallSpeedUpTimer();

        yield return null;
    }
    #endregion

    #region speed DOWN timer
    public void StartBallSpeedDownTimer(float time)
    {
        StartCoroutine(BallSpeedDownCountdownTimer(time));
    }
    public void StopBallSpeedDownTimer()
    {
        isBallSpeedDownTimerRunning = false;
    }
    public void ResetBallSpeedDownTimer()
    {
        isBallSpeedDownTimerRunning = false;
    }
    public IEnumerator BallSpeedDownCountdownTimer(float time)
    {
        Debug.Log("Starting -> CountdownTimer");

        isBallSpeedDownTimerRunning = true;

        counter = time;

        //float minutes;
        //float seconds;


        while ((counter > 0) && isBallSpeedDownTimerRunning)
        {
            yield return new WaitForSeconds(1);

            //minutes = Mathf.Floor(counter / 60);
            //seconds = Mathf.RoundToInt(counter % 60);
            //timerValueTxt.SetText(string.Format("{0:00} : {1:00}", minutes, seconds));

            counter--;
        }

        Debug.Log("time over");

        if (isBallSpeedDownTimerRunning)
        {
            rb.AddForce(rb.linearVelocity * 8);
            _ballvelocity = 8f;
            Debug.Log($"editor paused here");
            Debug.Break();
        }

        ResetBallSpeedDownTimer();

        yield return null;
    }
    #endregion


    #endregion
}
