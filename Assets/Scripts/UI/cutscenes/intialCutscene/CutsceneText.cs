using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI    ;

public class CutsceneText : MonoBehaviour
{
    public RawImage rawImage;
    public string folderPath = "Assets/CutsceneItems/asset/paineis/";
    public int panelCount = 3;

    public Texture2D[] texture;

    private int currentPanelIndex = 0;

    void Start()
    {
        LoadPanelImage();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            currentPanelIndex++;
            if (currentPanelIndex >= panelCount)
            {
                currentPanelIndex = 0;
            }
            LoadPanelImage();
        }
    }

    void LoadPanelImage()
    {
        rawImage.texture = texture[currentPanelIndex];
    }
}
