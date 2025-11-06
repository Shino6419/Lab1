using UnityEngine;
using TMPro;

public class PlayerLive : MonoBehaviour
{
    [Header("Thiết lập ban đầu")]
    [SerializeField] private int startingLives = 3;              // số mạng ban đầu
    [SerializeField] private TextMeshProUGUI livesText;          // UI hiển thị số mạng
    [SerializeField] EndMenu endMenu;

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

    // Gọi khi muốn cộng thêm mạng
    public void AddLife()
    {
        currentLives += 1;
        UpdateLivesText();
    }

    // Cập nhật UI hiển thị
    private void UpdateLivesText()
    {
        if (livesText != null)
            livesText.text = $"x {currentLives}";
    }

    // Cho phép script khác lấy số mạng hiện tại
    public int GetLives()
    {
        return currentLives;
    }
}
