
using UnityEngine;

public class DropSpawner : MonoBehaviour
{

    [SerializeField]
    private GameObject _dropPrefab;
    [SerializeField]
    private float _dropChange;
    [SerializeField] 
    private float _dropSpeed;

    [SerializeField]
    private float _minimumSpawnTime;

    [SerializeField]
    private float _maximumSpawnTime;



    private float _timeUntilSpawn;

    void Awake()
    {
        SetTimeUntilSpawn();
    }

    void Update()
    {
        _timeUntilSpawn -= Time.deltaTime;

        
        if (_timeUntilSpawn <= 0)
        {   
            float randomValue = Random.value;
            if (randomValue <= _dropChange)
            {
                GameObject drop = Instantiate(_dropPrefab, transform.position, Quaternion.identity);
                Rigidbody2D rb = drop.GetComponent<Rigidbody2D>();
                rb.linearVelocity = Vector2.down * _dropSpeed;
            }
            SetTimeUntilSpawn();
        }
    }

    private void SetTimeUntilSpawn()
    {
        _timeUntilSpawn = Random.Range(_minimumSpawnTime, _maximumSpawnTime);
    }
}
