using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

//Singleton script to manage the dialog UI
public class DialogManager : MonoBehaviour
{
    //Singleton reference
    public static DialogManager Instance { get; private set; }
    //Property to know if a dialog is being shown
    public bool IsShowing { get; private set; }
    //Referenes to dialog UIDocument object and component 
    [SerializeField] private GameObject uIDocumentObject;
    private UIDocument m_UIDocument;

    //Events trigger when dialog is shown and hidden
    public event Action OnShowDialog;
    public event Action OnHideDialog;

    //Referene to Input controler
    [SerializeField] private PlayerInput playerInput;

    //Delegate to call when dialog is hidden
    private Action onDialogFinished;

    //Make class singleton and get references
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        m_UIDocument = uIDocumentObject.GetComponent<UIDocument>();
        VisualElement root = Instance.m_UIDocument.rootVisualElement;
        uIDocumentObject.SetActive(false);
        IsShowing = false;

        
    }
    //Process update by checking if player hits interact button and hiding if so
    public void DoUpdate()
    {
        if(playerInput.actions["Interact"].triggered && IsShowing)
        {
            HideDialog();
        }
    }

    //Addition method that may be used with file of dialog to show a specific entry
    public static void ShowDialog(int id)
    {

    }
    //Addition method that may be used with file of dialog to show a specific entry
    public static void ShowDialog(string id)
    {

    }
    //Show dialog with given title and message, optional delegate to call once dialog closed
    public void ShowDialogMessage(string title, string message, Action onFinished=null)
    {
        //Send event stated a dialog was opened
        OnShowDialog.Invoke();
        //Adjust interal state
        IsShowing = true;
        onDialogFinished = onFinished;
        //Activate UI and populate it
        uIDocumentObject.SetActive(true);
        VisualElement root = m_UIDocument.rootVisualElement;
        Label Title = root.Q<Label>("Title");
        Label Content = root.Q<Label>("BodyText");
        Title.text = title;
        Content.text = message;
        root.SetEnabled(true);

    }
    //Hide the current dialog, call delegate if not null
    public void HideDialog()
    {
        OnHideDialog.Invoke();
        IsShowing= false;
        uIDocumentObject.SetActive(false);
        onDialogFinished?.Invoke();
    }

}
