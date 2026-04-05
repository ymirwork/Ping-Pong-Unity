using System;
using PurrNet;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    [SerializeField] private float speed = 5;
    
    private PlayerInput _playerInput;
    private Rigidbody2D _rigidbody2D;
    
    
    protected override void OnSpawned()
    {
        base.OnSpawned();
        if (!isOwner) return;
    }

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        
        if (_playerInput == null)
        {
            _playerInput = new PlayerInput();
        }
        
    }
    

    private void OnEnable()
    {
        _playerInput.Enable();
    }

    private void OnDisable()
    {
        if (_playerInput != null)
        {
            _playerInput.Disable();
        }
    }


    private void FixedUpdate()
    {
        if (Keyboard.current.wKey.isPressed)
        {      
            _rigidbody2D.linearVelocity = Vector2.up * speed;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            _rigidbody2D.linearVelocity = Vector2.down * speed;
        }
        else
        {
            _rigidbody2D.linearVelocity = Vector2.zero;
        }
    }
    
}
