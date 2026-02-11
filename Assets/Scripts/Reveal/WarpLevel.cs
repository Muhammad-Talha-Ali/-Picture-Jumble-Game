using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarpLevel : MonoBehaviour
{
    [SerializeField] RevealGameManager revealGameManagerInstance;
    [SerializeField] MyPowerUpManager myPowerUpManagerInstance;
    [SerializeField] BallManager ballManagerInstance;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == TagClass.Paddle)
        {
            Debug.Log("warp to next level");
            revealGameManagerInstance.levelWarpObtained = true;
            ballManagerInstance.StopBall();
            revealGameManagerInstance.LevelCompletedSuccessfully();
            revealGameManagerInstance.DestroyAllBombsInAir();
            myPowerUpManagerInstance.DestroyAllActivePowerUpsInAir();
            revealGameManagerInstance.DeactivateMagicTileButton();
        }
    }
}
