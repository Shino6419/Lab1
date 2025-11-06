using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;

    [SerializeField]
    private float _minimumSpawnTime;

    [SerializeField]
    private float _maximumSpawnTime;

    [SerializeField]
    private float _timeMinDecre; // Thời gian sau bao lâu thì giảm _minimumSpawnTime
    [SerializeField]
    private float _timeMaxDecre; // Thời gian sau bao lâu thì giảm _maximumSpawnTime

    [SerializeField]
    private float _minDecre; // Giới hạn thấp nhất cho _minimumSpawnTime
    [SerializeField]
    private float _maxDecre; // Giới hạn thấp nhất cho _maximumSpawnTime

    [SerializeField]
    private int _maxEnemy; // Số lượng enemy tối đa tồn tại cùng lúc

    private float _timeUntilSpawn;
    private float _timeSinceMinDecre;
    private float _timeSinceMaxDecre;

    void Awake()
    {
        SetTimeUntilSpawn();
    }

    void Update()
    {
        _timeUntilSpawn -= Time.deltaTime;
        _timeSinceMinDecre += Time.deltaTime;
        _timeSinceMaxDecre += Time.deltaTime;

        // Kiểm tra nếu đủ thời gian để giảm minimum spawn time
        if (_timeSinceMinDecre >= _timeMinDecre)
        {
            _timeSinceMinDecre = 0f;
            _minimumSpawnTime = Mathf.Max(_minimumSpawnTime - 1f, _minDecre);
        }

        // Kiểm tra nếu đủ thời gian để giảm maximum spawn time
        if (_timeSinceMaxDecre >= _timeMaxDecre)
        {
            _timeSinceMaxDecre = 0f;
            _maximumSpawnTime = Mathf.Max(_maximumSpawnTime - 1f, _maxDecre);
        }

        // Spawn enemy nếu đủ thời gian và chưa vượt quá số lượng tối đa
        if (_timeUntilSpawn <= 0)
        {   
            int currentEnemyCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
            if (currentEnemyCount < _maxEnemy)
            {
                Instantiate(_enemyPrefab, transform.position, Quaternion.identity);
            }

            SetTimeUntilSpawn();
        }
    }

    private void SetTimeUntilSpawn()
    {
        _timeUntilSpawn = Random.Range(_minimumSpawnTime, _maximumSpawnTime);
    }
}
