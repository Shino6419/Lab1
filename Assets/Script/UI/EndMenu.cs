using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenu : MonoBehaviour
{
    [SerializeField] GameObject endMenu;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void End()
    {
        endMenu.SetActive(true);
        Time.timeScale = 0;
        audioManager.PlayMusic(audioManager.background_end);
    }

    public void Menu()
    {
        audioManager.PlaySFX(audioManager.click);
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");

    }

    public void Retry()
    {
        audioManager.PlaySFX(audioManager.click);
        Time.timeScale = 1;
        SceneManager.LoadScene("Play");

    }
}
