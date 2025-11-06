using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField]
    private GameObject _bulletPrefab;

    [SerializeField]
    private float _bulletSpeed;

    [SerializeField] private Transform _gunOffset_1;
    [SerializeField] private Transform _gunOffset_2;
    [SerializeField] private Transform _gunOffset_3;

    [SerializeField]
    private float _timeBetweenShots;

    private bool _fireContinuously;
    private bool _fireSingle;
    private float _lastFireTime;
    [SerializeField] private int Level = 1;

    void Update()
    {
        if (_fireContinuously || _fireSingle)
        {
            float timeSinceLastFire = Time.time - _lastFireTime;

            if (timeSinceLastFire >= _timeBetweenShots)
            {
                FireBullet();

                _lastFireTime = Time.time;
                _fireSingle = false;
            }
        }
    }
    public void UpLevel()
    {
        if (Level < 3)
        {
            Level += 1;
        }

    }
    private void FireBullet()
    {
        if (Level == 1)
            ShootFromOffset(_gunOffset_1);

        if (Level == 2)
        {
            ShootFromOffset(_gunOffset_2);
            ShootFromOffset(_gunOffset_3);
        }

        if (Level == 3)
        {
            ShootFromOffset(_gunOffset_1);
            ShootFromOffset(_gunOffset_2);
            ShootFromOffset(_gunOffset_3);
        }
    }

    private void ShootFromOffset(Transform offset)
    {
        if (offset == null) return;

        GameObject bullet = Instantiate(_bulletPrefab, offset.position, transform.rotation);
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.linearVelocity = _bulletSpeed * transform.up;
    }

    private void OnShoot(InputValue inputValue)
    {
        _fireContinuously = inputValue.isPressed;

        if (inputValue.isPressed)
        {
            _fireSingle = true;
        }
    }
}

