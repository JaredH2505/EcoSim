using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class NPCController : MonoBehaviour, Interactable
{
    
    public enum NPCState { Idle, Walking, Dialog}

    //Private fields that are exposed to the editor.
    //List of point to move between
    [SerializeField] private List<Vector2> movmentPattern;
    //Time deplay to move between the points in the list
    [SerializeField] private float timeBetweenPatterns;

    private NPCInventory inventory;

    //Reference to Character script
    Character character;
    //Internal state controller
    NPCState state = NPCState.Idle;
    //Private fields that control the patern position and time at a given point
    float idleTimer = 0f;
    int currentPattern =0;

    //Attaches reference to other script on startup
    private void Awake()
    {
        character = GetComponent<Character>();
        inventory = GetComponent<NPCInventory>();
    }

    public void EndInteraction()
    {
        DialogManager.Instance.HideDialog();
    }

    //Interface method, shows hard coded message when a player interacts with a NPC
    public void Interact(Transform i)
    {
        if (state == NPCState.Idle)
        {
            character.LookTowards(transform.position);
            state = NPCState.Dialog;
            if(inventory != null)
            {
                TradeManager.Instance.ShowTradeWindow(inventory, () => {
                    state = NPCState.Idle;
                    idleTimer = 0f;
                });
            }
            else
            {
                DialogManager.Instance.ShowDialogMessage("Test", "Major modern General", () =>
                {
                    state = NPCState.Idle;
                    idleTimer = 0f;
                });
            }
            
        }
        
    }

    //Update code to move player around the points given in the patern 
    void Update()
    {
        if(state == NPCState.Idle)
        {
            idleTimer += Time.deltaTime;
            if(idleTimer > timeBetweenPatterns)
            {
                idleTimer = 0f;
                if(movmentPattern.Count > 0)
                {
                    StartCoroutine(Walk());
                }
            }
        }

        //Sends update to the charactor base script
        character.DoUpdate();
    }

    //Coroutine to handel moving the NPC and modifing the NPC state
    IEnumerator Walk()
    {
        state = NPCState.Walking;

        Vector3 oldPosition = transform.position;

        yield return character.Move(movmentPattern[currentPattern]);
        if(transform.position != oldPosition)
            currentPattern = (currentPattern+1)% movmentPattern.Count;


        state = NPCState.Idle;
    }
}
