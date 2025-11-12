using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void Pause()
    {
        audioManager.PlaySFX(audioManager.click);
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
        audioManager.PauseMusic();
    }

    public void Menu()
    {
        audioManager.PlaySFX(audioManager.click);
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1;
    }

    public void Resume()
    {
        audioManager.PlaySFX(audioManager.click);
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
        audioManager.ContinueMusic();
    }

    public void Restart()
    {
        audioManager.PlaySFX(audioManager.click);
        Time.timeScale = 1;
        SceneManager.LoadScene("Play");

    }
}
