using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogWindow : MonoBehaviour, IBootstraped
{
    [SerializeField] TextMeshProUGUI textComponent;
    [SerializeField] float letterDelay = 0.05f;

    string fullText;
    Coroutine typingCoroutine;

    public void ShowInstant(string text)
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        textComponent.text = text;
    }

    public void ShowByLetter(string text)
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        fullText = text;
        typingCoroutine = StartCoroutine(TypeText());
    }

    public void Clear()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        textComponent.text = "";
    }

    IEnumerator TypeText()
    {
        textComponent.text = "";
        for (int i = 0; i <= fullText.Length; i++)
        {
            textComponent.text = fullText.Substring(0, i);
            yield return new WaitForSeconds(letterDelay);
        }
        typingCoroutine = null;
    }

    public void Init()
    {
        //throw new System.NotImplementedException();
    }
}