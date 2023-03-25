using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuScripts : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject OptionsMenu;

    public void Start()
    {
        MainMenu = GameObject.Find("mainMenu");
        OptionsMenu = GameObject.Find("mainMenu");
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
