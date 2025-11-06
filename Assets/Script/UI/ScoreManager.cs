using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _scoreText;
    [SerializeField] private TextMeshProUGUI _highScoreText;
    [SerializeField] private TextMeshProUGUI _scoreEndText;
    [SerializeField] private TextMeshProUGUI _highScoreEndText;

    [SerializeField] private int pointsPerLife = 100;
    [SerializeField] private PlayerLive playerLive;

    [SerializeField] private int pointsPerLevel = 50;

    [SerializeField] private PlayerShoot playerLevel;

    public int Score { get; private set; }
    public int HighScore { get; private set; }

    const string KEY_HIGH_SCORE = "HighScore";

    private int _nextLifeThreshold = 0;

    private int _nextLevelThreshold = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        HighScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        Score = 0;

        _nextLifeThreshold = pointsPerLife;
        _nextLevelThreshold = pointsPerLevel;
        RefreshUI();
    }

    public void AddPoints(int amount)
    {
        if (amount <= 0) return;

        Score += amount;

        if (Score >= _nextLifeThreshold)
        {
            playerLive.AddLife();
            _nextLifeThreshold += pointsPerLife;
        }
        if (Score >= _nextLevelThreshold)
        {
            playerLevel.UpLevel();
            _nextLevelThreshold += pointsPerLevel;
        }

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, HighScore);
            PlayerPrefs.Save();
        }

        RefreshUI();
    }

    public void ResetScore()
    {
        Score = 0;
        _nextLifeThreshold = pointsPerLife;
        RefreshUI();
    }

    void RefreshUI()
    {
        _scoreText.text = $"Score: {Score}";
        _highScoreText.text = $"HighScore: {HighScore}";

        _scoreEndText.text = Score.ToString();
        _highScoreEndText.text = HighScore.ToString();
    }
}
