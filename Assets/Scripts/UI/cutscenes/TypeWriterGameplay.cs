using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypeWriterGameplay : MonoBehaviour
{
    public GameObject textBox;
    public float delay = 0.1f;
    public TextMeshProUGUI textMesh;
    public string[] fullText = {"testText1","testText2","testText3","testText4"};
    public string currentText = "";
    public int index = 0;
    private bool typing = true;
    private Coroutine typeCoroutine;
    public int textCount = 0;
    public int timesDisplayed = 0;
    public GameObject EventSystem;
    public PauseMenu pausemenu;

    private void Start()
    {
        pausemenu = EventSystem.GetComponent<PauseMenu>();
        pausemenu.TextBoxIsActive = true;
        textCount = fullText.Length+1;
        Time.timeScale = 0f;
        textBox.SetActive(true);
        typeCoroutine = StartCoroutine(Type());
    }

    private void Update()
    {
        if (timesDisplayed < textCount){
            if (Input.anyKeyDown && !(Input.GetKeyDown(KeyCode.Escape)))
            {
                if (typing)
                {
                    typing = false;
                    StopCoroutine(typeCoroutine);
                    currentText = fullText[index];
                    textMesh.text = currentText;
                }
                else
                {
                    typing = true;
                    currentText = "";
                    index = (index + 1) % fullText.Length;
                    typeCoroutine = StartCoroutine(Type());
                }
            }
        }else{
            Time.timeScale = 1f;
            textBox.SetActive(false);
            pausemenu.TextBoxIsActive = false;
        }
    }

    IEnumerator Type()
    {
        timesDisplayed++;
        foreach (char c in fullText[index])
        {
            currentText += c;
            textMesh.text = currentText;
            if (typing)
            {
                yield return new WaitForSecondsRealtime(delay);
            }
        }
    }

    public bool IsTyping()
    {
        return typing;
    }
}
