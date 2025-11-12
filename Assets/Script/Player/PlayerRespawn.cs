using UnityEngine;
using System.Collections;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField]
    private Vector3 _respawnPosition = new Vector3(0, -3, 0);

    [SerializeField]
    private float _respawnDelay;

    [SerializeField]
    private float _invincibleTime;
    [SerializeField] EndMenu endMenu;


    private bool _isDead = false;
    private Animator _animator;
    public bool _isInvincible = false;

    private Rigidbody2D _rb;
    private Collider2D _collider;
    private Renderer _renderer;
    public bool IsInvincible => _isInvincible;
    AudioManager audioManager;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _collider = GetComponent<Collider2D>();
        _renderer = GetComponent<Renderer>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy") && !_isDead && !_isInvincible)
        {
            audioManager.PlaySFX(audioManager.death);
            DieAndRespawn();
        }
    }

    private void DieAndRespawn()
    {
        _isDead = true;
        _collider.enabled = false;
        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;
        _animator.SetTrigger("isDead");
        Invoke(nameof(Respawn), _respawnDelay);
    }

    private void Respawn()
    {
        _animator.SetTrigger("isRespawn");
        PlayerLive player = gameObject.GetComponent<PlayerLive>();
        player.LoseLife();
        if (player.currentLives == 0)
        {
            endMenu.End();
            return;
        }
        transform.position = _respawnPosition;
        _collider.enabled = true;
        _renderer.enabled = true;
        _isDead = false;
        StartCoroutine(InvincibilityRoutine());
    }

    private IEnumerator InvincibilityRoutine()
    {
        _isInvincible = true;
        float elapsed = 0f;
        int playerLayer = gameObject.layer;
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);
        while (elapsed < _invincibleTime)
        {
            _renderer.enabled = !_renderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }
        _renderer.enabled = true;
        _isInvincible = false;
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, false);
    }

}
