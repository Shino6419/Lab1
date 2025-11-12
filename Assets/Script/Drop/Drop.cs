using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField]
    private int _dropPoint;

    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            audioManager.PlaySFX(audioManager.drop);
            ScoreManager.Instance.AddPoints(_dropPoint);

            Destroy(gameObject);
        }
    }
}
