using UnityEngine;

public class KillZoneWall : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Drop"))
        {
            Destroy(other.gameObject);
        }
    }
}
