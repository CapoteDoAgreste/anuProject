using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InitialPanel : MonoBehaviour
{
    public RawImage rawImage;
    public Texture2D[] texture;
    public int panelCount = 3;
    public float[] delays;

    private int currentPanelIndex = 0;

    void Start()
    {
        LoadPanelImage(delays[currentPanelIndex]);
        panelCount = texture.Length;
        Debug.Log(panelCount);

        // Start the coroutine to automatically change panels
        StartCoroutine(ChangePanelCoroutine());
    }

    void Update()
    {
        
    }

    void LoadPanelImage(float delay)
    {
        StartCoroutine(LoadPanelImageCoroutine(delay));
    }

    IEnumerator LoadPanelImageCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        rawImage.texture = texture[currentPanelIndex];
    }

    IEnumerator ChangePanelCoroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(delays[currentPanelIndex]); // Change panels every 1 second

            currentPanelIndex++;
            if (currentPanelIndex >= panelCount)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                currentPanelIndex = 0;
            }
            LoadPanelImage(delays[currentPanelIndex]);
        }
    }
}
