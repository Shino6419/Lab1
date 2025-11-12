using UnityEngine;
using TMPro;

public class PlayerLive : MonoBehaviour
{
    [Header("Thiết lập ban đầu")]
    [SerializeField] private int startingLives = 3;              // số mạng ban đầu
    [SerializeField] private TextMeshProUGUI livesText;          // UI hiển thị số mạng
    [SerializeField] EndMenu endMenu;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public int currentLives;

    void Start()
    {
        currentLives = startingLives;
        UpdateLivesText();
    }

    public void LoseLife()
    {
        if (currentLives <= 0) return;

        currentLives--;
        UpdateLivesText();

        if (currentLives <= 0)
        {
        }
    }


    public void AddLife()
    {
        currentLives += 1;
        audioManager.PlaySFX(audioManager.liveup);
        UpdateLivesText();
    }


    private void UpdateLivesText()
    {
        if (livesText != null)
            livesText.text = $"x {currentLives}";
    }


    public int GetLives()
    {
        return currentLives;
    }
}
