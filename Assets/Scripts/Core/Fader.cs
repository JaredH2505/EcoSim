using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

//Script to control a UI document that fades and unfade the screen to black
public class Fader : MonoBehaviour
{
    //Reference to UIDocument object
    [SerializeField]
    private GameObject uIObject;
    //Reference to UIDocument component
    private UIDocument faderUIDocument;
    //Reference to element in UIDocument
    private VisualElement fader;

    //Attach references on startup
    private void Awake()
    {
        faderUIDocument = uIObject.GetComponent<UIDocument>();
        fader = faderUIDocument.rootVisualElement.Q<VisualElement>("Fader");
    }

    //Coroutine to fade from balck to screen
    public IEnumerator FadeIn(float time)
    {
        float counter = 0f;
        while(counter < time)
        {
            counter += Time.deltaTime;
            float alpha = Mathf.Lerp(1f,0f,counter/time);
            fader.style.backgroundColor = new Color(0, 0, 0, alpha);
            yield return null;
        }
    }
    //Coroutine to fade from screen to black
    public IEnumerator FadeOut(float time)
    {
        float counter = 0f;
        while (counter < time)
        {
            counter += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, counter / time);
            fader.style.backgroundColor = new Color(0, 0, 0, alpha);
            yield return null;
        }
    }

}
