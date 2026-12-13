using NUnit.Framework.Internal;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSceneManager : MonoBehaviour
{
    [HideInInspector]public static GameSceneManager instance;
    string activeScene;
    AsyncOperation load;
    AsyncOperation unload;
    [SerializeField] GameObject player;
    [SerializeField] GameObject loadingScreen;
    [SerializeField] Image loadBar;

    private void Awake()
    {
        instance = this;
        loadingScreen.SetActive(false);
    }

    private void Start()
    {
        //SceneManager.UnloadSceneAsync("Garden");
        SceneManager.LoadSceneAsync("Village", LoadSceneMode.Additive);
        activeScene = "Village";
        player.GetComponent<NavMeshAgent>().enabled = false;
        player.transform.position = new Vector3(0, 1.2f, 0);
        player.GetComponent<NavMeshAgent>().enabled = true;
    }

    public void ExecuteTransition(string dest) 
    {
        StartCoroutine(Transition(dest));
        player.GetComponent<NavMeshAgent>().enabled = false;
        switch (dest) 
        {
            case "Forest":
                player.transform.position = new Vector3(-2, 1.2f, -4);
                break;
            case "Village":
                player.transform.position = new Vector3(0, 1.2f, 0);
                break;
            case "Bridges":
                player.transform.position = new Vector3(-2, 1.2f, -4);
                break;
            case "Garden":
                player.transform.position = new Vector3(0, 1.2f, 0);
                break;
            case "Castle":
                player.transform.position = new Vector3(0, 1.2f, 0);
                break;
            default:
                Debug.LogError("Could not catch scene to set position");
                break;
        }
        player.GetComponent<NavMeshAgent>().enabled = true;
    }

    public IEnumerator Transition(string dest) 
    {
        loadingScreen.SetActive(true);
        SwitchScenes(dest);
        while (load.isDone == false & unload.isDone == false)
        {
            update_load_bar();
            yield return new WaitForSeconds(0.4f);
        }
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(dest));
        load = null;
        unload = null;
        loadingScreen.SetActive(false);
        //player.transform.position = Vector3.zero;
    }

    public void SwitchScenes(string dest) 
    {
        load = SceneManager.LoadSceneAsync(dest, LoadSceneMode.Additive);
        unload = SceneManager.UnloadSceneAsync(activeScene);
        activeScene = dest;
    }

    public IEnumerator update_load_bar() 
    {
        loadBar.fillAmount = load.progress * 10 / 9;
        yield return null;
    }

    public void End() 
    {
        print("end");
        SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        MainMenuController.instance.isGameBeaten = true;
        MainMenuController.instance.show_game_over_panel();
        SceneManager.UnloadSceneAsync("Essential");
        SceneManager.UnloadSceneAsync("Castle");
    }
}
