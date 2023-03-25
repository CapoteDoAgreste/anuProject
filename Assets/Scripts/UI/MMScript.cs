using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MMScript : MonoBehaviour
{
    public GameObject MainMenu;
    public GameObject OptionsMenu;

    public AudioMixer audioMixer;
    // Start is called before the first frame update
    void Start()
    {
        OptionsMenu.SetActive(false);
    }

    //Main Menu Scripts

    public void OptionsEnter()
    {
        OptionsMenu.SetActive(true);
        MainMenu.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    //Options Screen Scripts

    public void OptionsExit()
    {
        OptionsMenu.SetActive(false);
        MainMenu.SetActive(true);
    }

    public void ChangeAudio(float volume)
    {
        audioMixer.SetFloat("volume", volume);
    }

    public void setQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void setFullscreen(bool isFullScreen)
    {
        Screen.fullScreen = isFullScreen;
    }
}
