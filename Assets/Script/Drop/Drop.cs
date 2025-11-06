using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField] 
    private int _dropPoint;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {   ScoreManager.Instance.AddPoints(_dropPoint);
            Destroy(gameObject);
        }
    }
}
