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
    AudioManager audioManager;
    void Awake()
    {
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Bullet"))
        {
            _collider.enabled = false;
            _animator.SetTrigger("isDestroy");
            ScoreManager.Instance.AddPoints(_destroyPoint);
            Destroy(gameObject, 0.14f);
            audioManager.PlaySFX(audioManager.explosion);
            float randomValue = Random.value;
            if (randomValue <= _dropChange)
            {
                GameObject drop = Instantiate(_dropPrefab, transform.position, Quaternion.identity);
                Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
                rb.linearVelocity = Vector2.down * _dropSpeed;
            }
        }

        else if (collision.gameObject.CompareTag("Player"))
        {
            PlayerRespawn player = collision.gameObject.GetComponent<PlayerRespawn>();

            if (player != null && !player._isInvincible)
            {
                _collider.enabled = false;
                _animator.SetTrigger("isDestroy");

                Destroy(gameObject, 0.14f);
            }
        }
    }
}
