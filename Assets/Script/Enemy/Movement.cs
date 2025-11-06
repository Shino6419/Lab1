using UnityEngine;

public class Movement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float minSpeed = 3f;     // tốc độ thấp nhất
    public float maxSpeed = 15f;     // tốc độ cao nhất
    private float speed;            // tốc độ thực tế (ngẫu nhiên)

    private Vector2 direction;      // hướng di chuyển
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;

        // Gán tốc độ ngẫu nhiên giữa minSpeed và maxSpeed
        speed = Random.Range(minSpeed, maxSpeed);

        // Góc ngẫu nhiên hướng xuống (200°–340°)
        float randomAngle = Random.Range(200f, 340f);
        float rad = randomAngle * Mathf.Deg2Rad;
        direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }

    private void Update()
    {
        Move();
        CheckWallBounce();
    }

    private void Move()
    {
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }

    private void CheckWallBounce()
    {
        Vector3 screenPos = cam.WorldToViewportPoint(transform.position);

        // Chạm tường trái/phải → đảo hướng X
        if (screenPos.x <= 0f || screenPos.x >= 1f)
        {
            direction.x = -direction.x;

            // Giữ vật thể trong biên
            float clampedX = Mathf.Clamp01(screenPos.x);
            Vector3 newWorldPos = cam.ViewportToWorldPoint(new Vector3(clampedX, screenPos.y, screenPos.z));
            transform.position = new Vector3(newWorldPos.x, transform.position.y, transform.position.z);
        }

        
    }
}
