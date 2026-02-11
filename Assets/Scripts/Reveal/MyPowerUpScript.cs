using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class MyPowerUpScript : MonoBehaviour
{
    private Rigidbody2D _rigidbody;
    [SerializeField] private MyPowerUpManager powerUpManagerInstance;
    private AudioManager _audioManager;
    [SerializeField] private MyDepenciesManager depenciesManagerInstance;

    private void Awake()
    {
        depenciesManagerInstance = FindObjectOfType<MyDepenciesManager>();
        powerUpManagerInstance = depenciesManagerInstance.myPowerUpManagerInstance;
        _audioManager = GetComponent<AudioManager>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        _rigidbody.AddForce(new Vector2(0, 50F));
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        SpriteRenderer _sprite = GetComponent<SpriteRenderer>();
        CircleCollider2D _collider = GetComponent<CircleCollider2D>();

        if (collision.gameObject.tag == TagClass.Paddle)
        {
            _sprite.enabled = false;
            _collider.enabled = false;
            Debug.Log("OnTriggerEnter2D => powered up");
            powerUpManagerInstance.PowerUpHandler(tag);
            
            powerUpManagerInstance.RemovePowerUp(this.gameObject);
            _audioManager.Play("Pop");
            //Destroy(gameObject, 1.25f);
        }
        if (collision.CompareTag(TagClass.DeadZone))
        {
            _sprite.enabled = false;
            _collider.enabled = false;
            _rigidbody.linearVelocity = Vector3.zero;
            powerUpManagerInstance.RemovePowerUp(this.gameObject);
            Destroy(gameObject);
        }
    }
}
