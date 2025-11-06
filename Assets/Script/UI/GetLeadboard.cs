using UnityEngine;
using TMPro;

public class GetLeadboard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _highScoreText;

    private const string KEY_HIGH_SCORE = "HighScore";

    void Start()
    {
        int highScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        _highScoreText.text = highScore.ToString();
    }
    void Update()
    {
        int highScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        _highScoreText.text = highScore.ToString();
    }
}
