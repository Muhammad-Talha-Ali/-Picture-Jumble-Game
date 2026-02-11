using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyDepenciesManager : MonoBehaviour
{
    public RevealGameManager revealGameManagerInstance;
    public MyPowerUpManager myPowerUpManagerInstance;
    public BallManager ballManagerInstance;
    public PaddleScript myPaddleScriptInstance;
    public BallScript ballScriptInstance;

    public GameObject paddleGameObject;
    public Transform ballSpawnPosition;

    //public LivesBar livesBar;
    //public ScoreBar scoreBar;
    //public Coinbar coinBar;
    //public PlayerBehaviour playerBehaviour;
}
