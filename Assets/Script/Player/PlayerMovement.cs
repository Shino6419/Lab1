using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float _normalSpeed;
    public float _slowSpeed;
    public float paddingX;
    public float paddingY;

    private Rigidbody2D _rigidbody;
    private Vector2 _movementInput;
    private Vector2 _smoothedMovementInput;
    private Vector2 _movementInputSmoothVelocity;
    private Camera _camera;
    private Animator _animator;
    private float _speed;
    private float _screenBorder=0;
    private float _lastY;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _camera = Camera.main;
        _speed = _normalSpeed;
        _animator = GetComponent<Animator>();
        _lastY = 0f;
    }

    private void FixedUpdate()
    {
        SetAnimation(); 
        SetPlayerVelocity();
    }

    private void SetPlayerVelocity()
    {
        _smoothedMovementInput = Vector2.SmoothDamp(
            _smoothedMovementInput,
            _movementInput,
            ref _movementInputSmoothVelocity,
            0.1f
        );

        _rigidbody.linearVelocity = _smoothedMovementInput * _speed;

        PreventPlayerGoingOffScreen();
    }

    private void PreventPlayerGoingOffScreen()
    {
        Vector2 screenPosition = _camera.WorldToScreenPoint(transform.position);

        if ((screenPosition.x < _screenBorder + paddingX && _rigidbody.linearVelocity.x < 0) ||
            (screenPosition.x > _camera.pixelWidth - _screenBorder - paddingX && _rigidbody.linearVelocity.x > 0))
        {
            _rigidbody.linearVelocity = new Vector2(0, _rigidbody.linearVelocity.y);
        }

        if ((screenPosition.y < _screenBorder + paddingY && _rigidbody.linearVelocity.y < 0) ||
            (screenPosition.y > _camera.pixelHeight - _screenBorder - paddingY && _rigidbody.linearVelocity.y > 0))
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, 0);
        }
    }

    private void OnMove(InputValue inputValue)
    {
        _movementInput = inputValue.Get<Vector2>();
    }

    private void OnSlowTrigger(InputValue _)
    {
        _speed = _slowSpeed;
    }

    private void OnSlowCancel(InputValue _)
    {
        _speed = _normalSpeed;
    }

    private void SetAnimation()
    {
        float currentY = _movementInput.y;

        if (currentY > _lastY)
        {
            _animator.SetBool("isForward", true);
        }
        else 
            _animator.SetBool("isForward", false);

        _lastY = currentY;
    }
}
