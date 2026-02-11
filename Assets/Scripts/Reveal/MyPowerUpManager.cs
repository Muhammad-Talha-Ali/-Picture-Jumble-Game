using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyPowerUpManager : MonoBehaviour
{
    [SerializeField] RevealGameManager gameManagerInstance;
    [SerializeField] PaddleScript paddleScriptInstance;
    [SerializeField] BallManager ballManagerInstance;

    [SerializeField] private List<GameObject> _powerUpList;

    [SerializeField] List<GameObject> activePowerUpsList = new List<GameObject>();

    public event Action OnPaddeGrowEvent;
    public event Action OnStretchEvent;
    public event Action OnDoubleStretchEvent;
    public event Action OnTrippleStretchEvent;
    public event Action OnBallMultiplierEvent;
    public event Action OnLaserPowerUpObtainedEvent;
    public event Action OnHomingMissileObtainedEvent;
    public event Action OnExtraLifeGainedEvent;
    public event Action OnLevelWarpEvent;
    public event Action OnPadSpeedUpEvent;
    public event Action OnBallStickEvent;
    public event Action OnCarpetBombEvent;
    public event Action OnRubberSheildEvent;
    public event Action OnBallSpeedDownEvent;
    // grenade
    public event Action OnPaddeShrinkEvent;
    public event Action OnBallSpeedUpEvent;
    public event Action OnPuzzlePieceEvent;
    public event Action OnKeyEvent;

    // unlockable indestructible tile

    int powerUpMaxRandomValue;

    private void Start()
    {
        //powerUpMaxRandomValue = LevelSelector.gameLevel;
        int gameLevelIndex = LevelSelector.revealGameLevel;

        switch (gameLevelIndex)
        {
            case 1:
                powerUpMaxRandomValue = 5;
                break;
            case 2:
                powerUpMaxRandomValue = 7;
                break;
            case 3:
                powerUpMaxRandomValue = 9;
                break;
            case 4:
                powerUpMaxRandomValue = 12;
                break;
            case 5:
                powerUpMaxRandomValue = 14;
                break;
            case 6:
                powerUpMaxRandomValue = 16;
                break;
            case 7:
                powerUpMaxRandomValue = 17;
                break;
            default:
                powerUpMaxRandomValue = 17;
                break;
        }

        Debug.Log($"game level: {gameLevelIndex},       powerUpMaxRandomValue: {powerUpMaxRandomValue}");
    }

    public void SpawnPowerup(Vector3 position)
    {
        int probability = UnityEngine.Random.Range(1, 101);
        if (probability > 50)
        {
            int powerUpTypeRandom = UnityEngine.Random.Range(0, powerUpMaxRandomValue/*17*/);
            Debug.Log($"random value: {powerUpTypeRandom}");
            GameObject powerUp = Instantiate(_powerUpList[powerUpTypeRandom], position, Quaternion.identity);
            activePowerUpsList.Add(powerUp);
        }
    }

    public void MagicTilePowerUp()
    {
        int powerUpTypeRandom = UnityEngine.Random.Range(0, powerUpMaxRandomValue);
        Debug.Log($"power up name: {_powerUpList[powerUpTypeRandom].name}");

        switch (powerUpTypeRandom)
        {
            case 0:
                gameManagerInstance.PuzzlePieceObtained();
                break;
            case 1:
                paddleScriptInstance.PaddleShrink();
                break;
            case 2:
                ballManagerInstance.BallSpeedDown();
                break;
            case 3:
                ballManagerInstance.BallSpeedUp();
                break;
            case 4:
                paddleScriptInstance.Stretch();
                break;
            case 5:
                paddleScriptInstance.DoubleStretch();
                break;
            case 6:
                ballManagerInstance.BallStick();
                break;
            case 7:
                paddleScriptInstance.TrippleStretch();
                break;
            case 8:
                paddleScriptInstance.PadSpeedUp();
                break;
            case 9:
                gameManagerInstance.KeyObtained();
                break;
            case 10:
                ballManagerInstance.AddBall();
                break;
            case 11:
                gameManagerInstance.AddLife();
                break;
            case 12:
                paddleScriptInstance.LaserObtained();
                break;
            case 13:
                paddleScriptInstance.HomingMissileObtained();
                break;
            case 14:
                paddleScriptInstance.LevelWarp();
                break;
            case 15:
                paddleScriptInstance.CarpetBombActivate();
                break;
            case 16:
                paddleScriptInstance.RubberSheildActivate();
                break;
        }
    }

    public void RemovePowerUp(GameObject powerUpType)
    {
        Debug.Log($"Removing {powerUpType} power up");
        Destroy(powerUpType, 0.25f);
        activePowerUpsList.Remove(powerUpType);
    }

    public void DestroyAllActivePowerUpsInAir()
    {
        Debug.Log("destroying all power ups");
        foreach (var powerUp in activePowerUpsList)
        {
            Destroy(powerUp);
        }
        activePowerUpsList.Clear();
    }

    public void PowerUpHandler(string powerUpType)
    {

        Debug.Log(powerUpType);
        if (powerUpType == TagClass.PowerUPBallSpeedUp) OnBallSpeedUp();
        if (powerUpType == TagClass.PowerUPBallSpeedDown) OnBallSpeedDown();
        if (powerUpType == TagClass.PowerUPPaddleGrow) OnPaddleGrow();
        if (powerUpType == TagClass.PowerUPStretch) OnStretch();
        if (powerUpType == TagClass.PowerUPDoubleStretch) OnDoubleStretch ();
        if (powerUpType == TagClass.PowerUPTrippleStretch) OnTrippleStretch();
        if (powerUpType == TagClass.PowerUPPaddleShrink) OnPaddleShrink();
        if (powerUpType == TagClass.PowerUpBallMultiply) OnBallMultiply();
        if (powerUpType == TagClass.PowerUpExtraLifeGained) OnExtraLifeGained();
        if (powerUpType == TagClass.PowerUpSticky) OnBallStick();
        if (powerUpType == TagClass.PowerUpLaser) OnLaserPowerUp();
        if (powerUpType == TagClass.PowerUpHomingMissile) OnHomingMissile();
        if (powerUpType == TagClass.PowerUpCarpetBomb) OnCarpetBomb();
        if (powerUpType == TagClass.PowerUpRubberSheild) OnRubberSheild();
        if (powerUpType == TagClass.PowerUpLevelWarp) OnLevelWarp();
        if (powerUpType == TagClass.PowerUpPadSpeedUp) OnPadSpeedUp();
        if (powerUpType == TagClass.PowerUpPuzzlePiece) OnPuzzlePieceObtained();
        if (powerUpType == TagClass.PowerUpKey) OnKeyObtained();
    }

    public void OnPaddleGrow()
    {
        OnPaddeGrowEvent?.Invoke();
    }
    public void OnStretch()
    {
        OnStretchEvent?.Invoke();
    }
    public void OnDoubleStretch()
    {
        OnDoubleStretchEvent?.Invoke();
    }
    public void OnTrippleStretch()
    {
        OnTrippleStretchEvent?.Invoke();
    }
    public void OnPaddleShrink()
    {
        OnPaddeShrinkEvent?.Invoke();
    }
    public void OnBallSpeedUp()
    {
        OnBallSpeedUpEvent?.Invoke();
    }
    public void OnBallSpeedDown()
    {
        OnBallSpeedDownEvent?.Invoke();
    }
    public void OnBallMultiply()
    {
        OnBallMultiplierEvent?.Invoke();
        OnExtraLifeGainedEvent?.Invoke();
    }
    public void OnExtraLifeGained()
    {
        OnExtraLifeGainedEvent?.Invoke();
    }
    public void OnBallStick()
    {
        OnBallStickEvent?.Invoke();
    }
    public void OnLaserPowerUp()
    {
        OnLaserPowerUpObtainedEvent?.Invoke();
    }
    public void OnCarpetBomb()
    {
        OnCarpetBombEvent?.Invoke();
    }
    public void OnRubberSheild()
    {
        OnRubberSheildEvent?.Invoke();
    }
    public void OnLevelWarp()
    {
        OnLevelWarpEvent?.Invoke();
    }
    public void OnPadSpeedUp()
    {
        OnPadSpeedUpEvent?.Invoke();
    }
    public void OnPuzzlePieceObtained()
    {
        OnPuzzlePieceEvent?.Invoke();
    }
    public void OnKeyObtained()
    {
        OnKeyEvent?.Invoke();
    }
    public void OnHomingMissile()
    {
        OnHomingMissileObtainedEvent?.Invoke();
    }
}
