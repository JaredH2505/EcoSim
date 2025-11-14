using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Character : MonoBehaviour, IAttackable
{

    private CharactorAnimator2D animator2D;
    public bool IsMoving { get; private set; }
    [SerializeField] private float moveSpeed;
    [SerializeField] private GameObject artObject;

    [SerializeField] private int health;
    [SerializeField] private int attackDamage;

    //Retrun reference to CharactorAnimator2D object 
    public CharactorAnimator2D Animator2D
    {
        get => animator2D;
    }

    //Attach reference to CharactorAnimator2D and reset position to be on tiles
    private void Awake()
    {
        animator2D = artObject.GetComponent<CharactorAnimator2D>();
        SetPositionAndSnapToTile(transform.position);
    }

    //Pass update to animation controller
    public void DoUpdate()
    {
        animator2D.IsMoving = IsMoving;
    }

    //Return vector2 of charactor facing direction
    public Vector2 GetFactingDirection()
    {
        return new Vector2(animator2D.MoveX, animator2D.MoveY);
    }

    //Coroutine to move a character
    public IEnumerator Move(Vector2 moveVector, Action OnMoveOver = null)
    {
        //Find target position
        Vector3 targetPosition = transform.position;
        Vector2 targetDir = Vector2.zero;
        //Prefer moving in the x axis over the y
        if (moveVector.y != 0 && moveVector.x == 0)
        {
            targetDir.y = moveVector.y;

        }
        targetDir.x = moveVector.x;
        targetPosition.x += targetDir.x;
        targetPosition.y += targetDir.y;
        //Set animation based on direction
        animator2D.MoveX = Mathf.Clamp(targetDir.x,-1f,1f);
        animator2D.MoveY = Mathf.Clamp(targetDir.y,-1f,1f);

        //Check that the path is clear of obstructions
        if (!IsPathClear(targetPosition))
        {
            yield break;
        }
        IsMoving = true;
        //Do the actual moveing of the character
        while ((targetPosition - transform.position).sqrMagnitude > Mathf.Epsilon)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        IsMoving = false;
        transform.position = targetPosition;
        //Call delegate once move is over
        OnMoveOver?.Invoke();

    }
    //IAttackable Interface method, modifies health by damage 
    public void TakeDamage(int damage)
    {
        health -= damage;

    }
    //Snap charactor to be aligned with tile grid
    public void SetPositionAndSnapToTile(Vector2 position)
    {
        position.x = Mathf.Floor(position.x) + 0.5f;
        position.y = Mathf.Floor(position.y) + 0.5f;
        transform.position = position;
    }

    //Checks if there is an obstruction in the plan walking path
    private bool IsPathClear(Vector3 targetPosition)
    {
        Vector3 difference = targetPosition - transform.position;
        Vector3 direction = difference.normalized;
        if(Physics2D.BoxCast(transform.position+direction, new Vector2(0.2f, 0.2f), 0, direction, difference.magnitude-1, GameLayers.I.UnWalkableLayer))
        {
            return false;
        }
        return true;
    }

    //Make the character look in the given direction
    public void LookTowards(Vector3 targetPos)
    {
        float xDifference = Mathf.Floor(targetPos.x) - Mathf.Floor(transform.position.x);
        float yDifference = Mathf.Floor(targetPos.y) - Mathf.Floor(transform.position.y);

        if(xDifference==0 ||  yDifference==0)
        {
            animator2D.MoveX = Mathf.Clamp(xDifference, -1f, 1f);
            animator2D.MoveY = Mathf.Clamp(yDifference, -1f, 1f);
        }
        else
        {
            Debug.Log("Can't look diagonally");
        }

    }

    //Check if a position is valid for a character
    private bool IsWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle(targetPos, 0.3f, GameLayers.I.SolidLayer | GameLayers.I.InteractableLayer) != null)
        {
            return false;
        }
        return true;
    }

}
