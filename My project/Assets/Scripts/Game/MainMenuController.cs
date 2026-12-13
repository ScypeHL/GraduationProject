using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public static MainMenuController instance;
    public bool isGameBeaten = false;
    [SerializeField] GameObject gameOverPanel;

    private void Start()
    {
        instance = this;
        gameOverPanel.SetActive(false);
    }

    public void play() 
    {
        print("hello");
        SceneManager.LoadSceneAsync("Essential", LoadSceneMode.Single);
    }

    public void settings() 
    { 
    
    }

    public void FixedUpdate()
    {

    }

    public void show_game_over_panel() 
    {
        if (isGameBeaten) 
        { 
            gameOverPanel.SetActive(true);
        }
    }

    public void hide_game_over_panel() 
    {
        gameOverPanel.SetActive(false);
    }
}
