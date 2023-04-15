using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TypeWriter : MonoBehaviour
{
    public float delay = 0.1f;
    public TextMeshProUGUI textMesh;
    public string[] fullText = {"testText1","testText2","testText3","testText4"};
    public string currentText = "";
    public int index = 0;
    private bool typing = false;

    private void Start()
    {
        StartCoroutine(Type());
    }

    private void Update() {
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(typing){
                typing = false;
            }else{
                currentText = "";
                StartCoroutine(Type());
                if(index+1<fullText.Length){
                    index++;
                }
                typing = true;
            }
        }
    }

    IEnumerator Type()
    {

        foreach (char c in fullText[index])
        {
            typing = true;
            currentText += c;
            textMesh.text = currentText;
            yield return new WaitForSeconds(delay);
        }

        typing = false;
    }

    public bool IsTyping()
    {
        return typing;
    }
}
