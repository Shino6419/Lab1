using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControl : MonoBehaviour
{
    [SerializeField] GameObject _mainMenu;

    [SerializeField] GameObject _leadBoard;
    AudioManager audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }


    public void Menu()
    {
        audioManager.PlaySFX(audioManager.click);
        _mainMenu.SetActive(true);
        _leadBoard.SetActive(false);
    }
    public void LeadBoard()
    {
        audioManager.PlaySFX(audioManager.click);
        _mainMenu.SetActive(false);
        _leadBoard.SetActive(true);
    }
    public void ResetLeadBoard()
    {
        audioManager.PlaySFX(audioManager.click);
        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save();
    }
    public void Play()
    {
        audioManager.PlaySFX(audioManager.click);
        SceneManager.LoadScene("Play");
    }

}
