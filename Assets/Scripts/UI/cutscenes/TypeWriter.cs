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
    private bool typing = true;
    private Coroutine typeCoroutine;

    private void Start()
    {
        typeCoroutine = StartCoroutine(Type());
    }

    private void Update()
    {
        if (Input.anyKeyDown)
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
    }

    IEnumerator Type()
    {
        foreach (char c in fullText[index])
        {
            currentText += c;
            textMesh.text = currentText;
            if (typing)
            {
                yield return new WaitForSeconds(delay);
            }
        }
    }

    public bool IsTyping()
    {
        return typing;
    }
}
