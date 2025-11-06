using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuControl : MonoBehaviour
{
    [SerializeField] GameObject _mainMenu;

    [SerializeField] GameObject _leadBoard;


    public void Menu()
    {
        _mainMenu.SetActive(true);
        _leadBoard.SetActive(false);
    }
    public void LeadBoard()
    {
        _mainMenu.SetActive(false);
        _leadBoard.SetActive(true);
    }
    public void ResetLeadBoard()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save();
    }
    public void Play()
    {
        SceneManager.LoadScene("Play");
    }

}
