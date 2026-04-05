using System;
using System.Numerics;
using PurrNet;
using UnityEngine;
using Quaternion = UnityEngine.Quaternion;
using Vector2 = UnityEngine.Vector2;

public class Ball : NetworkBehaviour
{
    [SerializeField] private float maxSpeed = 20;
    [SerializeField] private float bounceSpeed = 0.05f;
    [SerializeField] private float chanceToAddSpeed = 0.15f;
    [SerializeField] private Rigidbody2D _rigidbody2D;
    
    private float _speed = 5;
    private Vector2 _direction;
    private GameManager _gameManager;

    [SerializeField] private ParticleSystem particlePrefab;
    
    
    protected override void OnSpawned() 
    {
        base.OnSpawned();

        if (!isServer) return;
        if (InstanceHandler.TryGetInstance(out GameManager gameManager))
        {
            //Debug.Log($" Instance GameManager found : {gameManager}");
            _gameManager = gameManager;
        }

    }
    
    public void Configure(Vector2 dir, float spd)
    {
        if (!isServer) return;
        _direction = dir.normalized;
        _speed = spd;
        _rigidbody2D.linearVelocity = _direction * _speed;
    }

    private void FixedUpdate()
    {
        if (!isServer) return;
        _rigidbody2D.linearVelocity = _direction * _speed;
    }

    private void ResetBall()
    {
        if  (!isServer) return;
        _rigidbody2D.linearVelocity = Vector2.zero;
        transform.position = Vector2.zero;
        Destroy(gameObject);
        _gameManager.SpawnBallServerRPC();
    }

    private void ReflectBall(Collision2D other)
    {
        Vector2 normal = other.GetContact(0).normal;
        Vector2 reflect = Vector2.Reflect(_direction, normal);
        _direction = reflect.normalized;
        
        PlaySfx();
        
        if (UnityEngine.Random.value <= chanceToAddSpeed)
        {
            _speed += bounceSpeed;
        }
        
        if (_speed > maxSpeed)
        {
            _speed = maxSpeed;
            Debug.Log($"Max speed reached: {_speed}");
        }
    }
    
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!isServer) return;
        
        ReflectBall(other);
        
    }

    [ObserversRpc(bufferLast: true)]
    private void PlaySfx()
    {
        var newParticle = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        newParticle.Play();
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        
        switch (other.gameObject.tag)
        {
            case "LeftGoal":
                _gameManager.UpdateScore(2);
                ResetBall();
                break;
            case "RightGoal":
                _gameManager.UpdateScore(1);
                ResetBall();
                break;
        }
    }
}
