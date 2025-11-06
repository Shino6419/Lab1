using UnityEngine;

public class Destroy : MonoBehaviour
{   
    [SerializeField]
    private GameObject _dropPrefab;
    [SerializeField]
    private float _dropChange;
    [SerializeField]
    private float _dropSpeed;
    [SerializeField] 
    private int _destroyPoint;
    private Animator _animator;
    private Collider2D _collider;
    void Awake()
    {
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag("Bullet"))
        {
            if (_collider) _collider.enabled = false;
            if (_animator) _animator.SetTrigger("isDestroy");
            ScoreManager.Instance.AddPoints(_destroyPoint);
            Destroy(gameObject, 0.14f);
            float randomValue = Random.value;
                if (randomValue <= _dropChange)
                {
                    GameObject drop = Instantiate(_dropPrefab, transform.position, Quaternion.identity);
                    Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
                    rb.linearVelocity = Vector2.down * _dropSpeed;
                }
        }
        // Nếu va chạm với Player → chỉ phá hủy khi Player KHÔNG bất tử
        else if (collision.gameObject.CompareTag("Player"))
        {
            PlayerRespawn player = collision.gameObject.GetComponent<PlayerRespawn>();

            if (player != null && !player._isInvincible)
            {   
                if (_collider) _collider.enabled = false;
                if (_animator) _animator.SetTrigger("isDestroy");
                
                Destroy(gameObject,0.14f);
            }
        }
    }
}
