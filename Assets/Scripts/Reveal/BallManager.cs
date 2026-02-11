using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallManager : MonoBehaviour
{
    [Header("Scripts Instances")]
    [SerializeField] MyDepenciesManager depenciesManagerInstance;
    RevealGameManager revealGameManagerInstance;
    MyPowerUpManager powerUpManagerInstance;
    PaddleScript paddleScriptInstance;

    [Header("UI")]
    [SerializeField] Button launchBallBtn;

    [Header("Game Objects")]
    [SerializeField] GameObject paddle;
    [SerializeField] GameObject ballPrefab;

    [Header("Transforms")]
    [SerializeField] Transform ballSpawnPosition;

    public List<GameObject> ballsList = new List<GameObject>();
    public int ballCount = 0;


    private bool isBallSpeedUpTimerRunning;
    private bool isBallSpeedDownTimerRunning;
    float counter;

    void Start()
    {
        depenciesManagerInstance = FindObjectOfType<MyDepenciesManager>();
        revealGameManagerInstance = depenciesManagerInstance.revealGameManagerInstance;
        powerUpManagerInstance = depenciesManagerInstance.myPowerUpManagerInstance;
        paddleScriptInstance = depenciesManagerInstance.myPaddleScriptInstance;

        powerUpManagerInstance.OnBallSpeedUpEvent += BallSpeedUp;
        powerUpManagerInstance.OnBallSpeedDownEvent += BallSpeedDown;
        powerUpManagerInstance.OnBallMultiplierEvent += BallMultiply;
        powerUpManagerInstance.OnBallStickEvent += BallStick;

        MethodSubscriber();
        SpawnFirstBall();
    }

    void MethodSubscriber()
    {
        launchBallBtn.onClick.AddListener(LaunchBall);
    }

    public void LaunchBall()
    {
        foreach (var ball in ballsList)
        {
            ball.GetComponent<BallScript>().LaunchTheBall();
        }
        revealGameManagerInstance.ActivateMagicTileButton();
    }

    void SpawnFirstBall()
    {
        Debug.Log("In spawn first ball");
        GameObject ball = Instantiate(ballPrefab, ballSpawnPosition.transform.position, ballSpawnPosition.transform.rotation);
        ball.transform.SetParent(paddle.transform);
        ballsList.Add(ball);
        ballCount = 1;
    }


    public void AddBall()
    {
        Debug.Log("adding balls");

        for (int i = 0; i < 2; i++)
        {
            if (ballCount >= 9)
            {
                // exit loop
                Debug.Log("max balls spawned");
                break;
            }
            else
            {
                GameObject newBall = Instantiate(ballPrefab);
                newBall.transform.position = ballsList[0].transform.position;
                newBall.GetComponent<BallScript>().LaunchTheBall();
                ballCount++;

                ballsList.Add(newBall);
            }
        }

    }

    public void DestroyBall(GameObject ball)
    {
        ballCount--;
        ballsList.Remove(ball);
        ball.GetComponent<SpriteRenderer>().enabled = false;
        Destroy(ball,0.5f);
        if (ballCount < 1)
        {
            paddleScriptInstance.ResetPaddle();
            paddleScriptInstance.ResetPaddleSpeed();
            paddleScriptInstance.ResetLaserPowerUp();
            paddleScriptInstance.ResetHomingMissilePowerUp();
            StopBallSpeedUpTimer();
            StopBallSpeedDownTimer();
            revealGameManagerInstance.isSticky = false;
            paddleScriptInstance.Sticky(false);
            revealGameManagerInstance.DestroyAllBombsInAir();
            revealGameManagerInstance.TurnOffLevelWarp();
            revealGameManagerInstance.DeactivateMagicTileButton();
            powerUpManagerInstance.DestroyAllActivePowerUpsInAir();
            revealGameManagerInstance.LivesChanger();
            SpawnFirstBall();
        }
    }

    public void StopBall()
    {
        foreach (var ball in ballsList)
        {
            ball.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }


    #region Ball Related Power Ups

    public void BallSpeedUp()
    {
        Debug.Log("BallManager ==> in ball speed up");
        //Debug.Log($"ball speed => {rb.velocity.magnitude}");
        
        foreach (var ball in ballsList)
        {
            ball.GetComponent<Rigidbody2D>().AddForce(ball.GetComponent<Rigidbody2D>().linearVelocity * 10);
            ball.GetComponent<BallScript>().ballVelocity = 9.6f;
        }

        //rb.AddForce(rb.velocity * 10);
        //_ballvelocity = 9.6f;
        StartBallSpeedUpTimer(5f);
        //Debug.Log($"ball speed => {rb.velocity.magnitude}");
        //Debug.Log($"editor paused here");
        //Debug.Break();
    }
    public void BallSpeedDown()
    {
        Debug.Log("BallManager ==> in ball speed down");
        //Debug.Log($"ball speed => {rb.velocity.magnitude}");

        foreach (var ball in ballsList)
        {
            ball.GetComponent<Rigidbody2D>().AddForce(ball.GetComponent<Rigidbody2D>().linearVelocity * -10);
            ball.GetComponent<BallScript>().ballVelocity = 6.4f;
        }

        //rb.AddForce(rb.velocity * -10);
        //_ballvelocity = 6.4f;
        StartBallSpeedDownTimer(5f);
        //Debug.Log($"ball speed => {rb.velocity.magnitude}");
        //Debug.Log($"editor paused here");
        //Debug.Break();
    }
    public void BallMultiply()
    {
        Debug.Log("BallManager ==> In ball multiply method");
        //gameManagerInstance.AddBall();
        AddBall();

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
        revealGameManagerInstance.Sticky();
        paddleScriptInstance.Sticky(true);
        foreach(GameObject ball in ballsList) 
        {
            ball.GetComponent<BallScript>().BallStick();
        }
    }

    #endregion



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
            foreach (var ball in ballsList)
            {
                ball.GetComponent<Rigidbody2D>().AddForce(ball.GetComponent<Rigidbody2D>().linearVelocity * -8);
                ball.GetComponent<BallScript>().ballVelocity = 8f;
            }
            //rb.AddForce(rb.velocity * -8);
            //_ballvelocity = 8f;
            //Debug.Log($"editor paused here");
            //Debug.Break();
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
            foreach (var ball in ballsList)
            {
                ball.GetComponent<Rigidbody2D>().AddForce(ball.GetComponent<Rigidbody2D>().linearVelocity * 8);
                ball.GetComponent<BallScript>().ballVelocity = 8f;
            }
            //rb.AddForce(rb.velocity * 8);
            //_ballvelocity = 8f;
            //Debug.Log($"editor paused here");
            //Debug.Break();
        }

        ResetBallSpeedDownTimer();

        yield return null;
    }
    #endregion


    #endregion

}
