using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    //Last input direction
    private Vector2 inputDirection;

    //Player input object reference
    [SerializeField]
    private PlayerInput playerInput;

    //Player configeration settings
    [SerializeField] private GameObject playerAttack;
    [SerializeField] private float fireDelay;
    private float timeSinceLastShot = 0;

    //Singlton reference
    public static PlayerController I { get; private set; }
    private Character character;

    //On startup turn this class into a singlton, and grab reference to other scripts
    private void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(this);
        }
        else
        {
            I = this;
        }

        playerInput = GetComponent<PlayerInput>();
        character = GetComponent<Character>();
    }

    //Return player position
    public Vector3 GetPosition()
    {
        return transform.position;
    }

    //Subscribe to Input system on object enabled
    private void OnEnable()
    {
        playerInput.actions["Movment"].performed += InputDirectionCallback;
        playerInput.actions["Movment"].canceled += InputDirectionStopCallback;
    }
    //Unsubscribe to Input system on object disable to avoid memoey leaks
    private void OnDisable()
    {
        playerInput.actions["Movment"].performed -= InputDirectionCallback;
        playerInput.actions["Movment"].canceled -= InputDirectionStopCallback;
    }


    //Process update for player
    public void DoUpdate()
    {
        //Handel movment
        if (!character.IsMoving)
        {
            if (inputDirection != Vector2.zero)
            {

                StartCoroutine(character.Move(inputDirection,OnMoveOver));
            }
        }
        //Handle interaction
        if (playerInput.actions["Interact"].triggered)
        {
            Interact();
        }
        //Handle player Inventory
        if (playerInput.actions["Inventory"].triggered)
        {
            PlayerInventory.Instance.ShowInventory();
        }

        //Handle player attack
        if (playerInput.actions["Attack"].triggered)
        {
            if(timeSinceLastShot > fireDelay)
            {
                //Spawn Attack
                Vector2 direction = character.GetFactingDirection();
                Vector3 spawnPos = transform.position;
                spawnPos.x += direction.x;
                spawnPos.y += direction.y;
                GameObject attack = Instantiate(playerAttack, spawnPos, Quaternion.identity);
                attack.GetComponent<Attack>().SetSpeedAndDirection(5, direction);
                timeSinceLastShot = 0;
            }
            

        }
        if(timeSinceLastShot < fireDelay)
        {
            timeSinceLastShot += Time.deltaTime;
        }
        //Send update to charactor script
        character.DoUpdate();

    }
    //Delagate to be called when the player has moved, activate any triggers the player has collided with
    private void OnMoveOver()
    {
        //Get all triggers the player is hitting
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position - new Vector3(0, 0.5f), 0.2f, GameLayers.I.TriggerableLayers);

        //Loop over the triggers
        foreach(Collider2D collider in colliders)
        {
            //Activate any objects that implement the IPlayerTriggerable interface
            var triggerable = collider.GetComponent<IPlayerTriggerable>();
            if(triggerable != null)
            {
                triggerable.OnPlayerTriggered(this);
                break;
            }

        }
    }
    //Snap the player to the grid
    public void SnapToGrid(Vector2 position)
    {
        character.SetPositionAndSnapToTile(position);
    }

    //Try interacting with the object one tile in front of you
    private void Interact()
    {
        //Get player direction
        Vector3 faceingDirection = new Vector3(character.Animator2D.MoveX, character.Animator2D.MoveY);
        //Get position in front of the player
        Vector3 interactPosition = transform.position + faceingDirection;
        //Get all interactable object in front of the player
        //Debug.DrawLine(transform.position, interactPosition, Color.magenta,0.5f); //Note this only shows up in the scene view not the game view
        Collider2D collider = Physics2D.OverlapCircle(interactPosition, 0.3f, GameLayers.I.InteractableLayer);
        if (collider != null)
        {
            collider.GetComponent<Interactable>()?.Interact(transform);

        }


    }
    //Callback for player input deactivated
    private void InputDirectionStopCallback(InputAction.CallbackContext context)
    {
        inputDirection = Vector3.zero;
    }
    //Callback for player input activated
    private void InputDirectionCallback(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            inputDirection = context.ReadValue<Vector2>();
        }
    }

}

