using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

//Inprogress scribt for enemy behavior 
public class EnemyAI : MonoBehaviour, IAttackable
{
    private enum State
    {
        Roaming,
        ChaseTarget,
        ReternToStart,
    }

    private Vector3 startingPosition;
    private Vector3 roamingPosition = Vector3.zero;
    //private Pathfinding pathfinding;
    public bool IsMoving { get; private set; }

    private float moveSpeed = 1;
    private float targetRange = 6f;
    private State state;
    [SerializeField] private GameObject attackPrefab;
    //private float attackDelayMax = 1.0f;
    //private float timeForNextAttack;
    [SerializeField] private int health = 50;
    [SerializeField] private GameObject itemDropPrefab;
    [SerializeField] private ItemDefinition itemDropDetails;


    private void Awake()
    {
        //pathfinding = GetComponent<Pathfinding>();
        state = State.Roaming;
    }


    // Start is called before the first frame update
    void Start()
    {
        startingPosition = transform.position;
        //roamingPosition = GetRoamingPosition();
    }

    private Vector3 SnapVector3ToGrid(Vector3 rawPos)
    {
        rawPos.x = Mathf.Floor(rawPos.x) + 0.5f;
        rawPos.y = Mathf.Floor(rawPos.y) + 0.5f;
        return rawPos;
    }
    private Vector3 ReduceVectorToDirection(Vector3 rawVector)
    {
        Vector3 direction = Vector3.zero;
        if(rawVector.x > 0)
        {
            direction.x = 1.0f;
        }
        else if (rawVector.x < 0)
        {
            direction.x = -1.0f;
        }
        if(rawVector.y > 0)
        {
            direction.y = 1.0f;
        }else if (rawVector.y < 0)
        {
            direction.y = -1.0f;
        }
        return direction;
    }

    private Vector3 GetRoamingPosition()
    {
        Vector3 target = startingPosition;
        //int round = 0;
        while (true)
        {
            Vector3 randomDirection = new Vector3(UnityEngine.Random.Range(-1.0f, 1.0f), UnityEngine.Random.Range(-1.0f, 1.0f));
            randomDirection.Normalize();
            target = startingPosition + randomDirection * UnityEngine.Random.Range(1f, 7f);
            target = SnapVector3ToGrid(target);
            if(IsWalkable(target))
            {
                break;
            }
            //Debug.Log($"Round:{round}");

        }
        //Debug.Log("R Target: " + target);
        return target;
    }


    // Update is called once per frame
    void Update()
    {
        if(roamingPosition == Vector3.zero)
        {
            roamingPosition = GetRoamingPosition();
        }

        if (GameplayManager.Instance.State != GameplayManager.GameState.Standard)
            return;

        if(health <=0)
        {
            GameObject itemDrop = Instantiate(itemDropPrefab, transform.position, Quaternion.identity);
            itemDrop.GetComponent<InWorldItem>().SetupItemDrop(itemDropDetails);
            Destroy(gameObject);
        }

        switch (state)
        {
            default:
            case State.Roaming:
                Vector3 targetDir = roamingPosition - transform.position;
                targetDir = ReduceVectorToDirection(targetDir);
                //Debug.Log("Target Dir: " + targetDir);
                //StartCoroutine(Move(targetDir, () => { transform.position = SnapVector3ToGrid(transform.position); }));
               // bool reachedTarget = MoveEnemy(targetDir);

                //if (reachedTarget)
                //{
                //    //Debug.Log("R Target Reached");
                //    roamingPosition = GetRoamingPosition();
                //}
                //FindTarget();
                break;
            
            //case State.ChaseTarget:
            //    //Move to the player
            //    StartCoroutine(Move((transform.position - PlayerController.I.GetPosition()).normalized));
            //    float attackRange = 5f;
            //    if(Vector3.Distance(transform.position, PlayerController.I.GetPosition())< attackRange && Time.time >= timeForNextAttack)
            //    {
            //        //Attack target
            //        Vector3 direction = PlayerController.I.GetPosition() - transform.position;
            //        direction.Normalize();
            //        GameObject attack = Instantiate(attackPrefab, transform.position+direction, Quaternion.identity);
            //        attack.GetComponent<Attack>().SetSpeedAndDirection(5, direction);
            //        timeForNextAttack = Time.time+ attackDelayMax;
            //    }
            //    if(Vector3.Distance(transform.position, PlayerController.I.GetPosition()) < targetRange*1.5)
            //    {
            //        state = State.ReternToStart;

            //    }
            //    break;
            //case State.ReternToStart:
            //    StartCoroutine(Move((transform.position - startingPosition).normalized));
            //    if (Vector3.Distance(transform.position, startingPosition) < 1.0f)
            //    {
            //        roamingPosition = GetRoamingPosition();
            //        state = State.Roaming;
            //    }
            //    break;
            
        }

        
    }

    //Check if a position is valid for a character
    private bool IsWalkable(Vector3 targetPos)
    {
        if (Physics2D.OverlapCircle(targetPos, 0.3f, GameLayers.I.UnWalkableLayer) != null)
        {
            return false;
        }
        if(Physics2D.OverlapCircle(targetPos,0.3f, GameLayers.I.BackGround) != null)
        {
            return true;
        }


        return true;
    }


    private void FindTarget()
    {
        //If Distance to player < targetRange
        if(Vector3.Distance(transform.position, PlayerController.I.GetPosition())<targetRange )
        {
            state = State.ChaseTarget;
        }
    }

    private bool MoveEnemy(Vector2 direction)
    {
        Vector3 targetPosition = transform.position;
        Vector2 targetDir = Vector2.zero;
        //Prefer moving in the x axis over the y
        if (direction.y != 0 && direction.x == 0)
        {
            targetDir.y = direction.y;

        }
        targetDir.x = direction.x;
        targetPosition.x += targetDir.x;
        targetPosition.y += targetDir.y;

        if(!IsPathClear(targetPosition))
        {
            return false;
        }
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        float maxX = Mathf.Max(transform.position.x, roamingPosition.x);
        float minX = Mathf.Min(transform.position.x, roamingPosition.x);
        float distX = maxX - minX;
        float maxY = Mathf.Max(transform.position.y, roamingPosition.y);
        float minY = Mathf.Min(transform.position.y, roamingPosition.y);
        float distY = maxY - minY;
        if(distX < 0.01f )
        {
            Debug.Log("Snaping X");
            transform.position = new Vector3(targetPosition.x,transform.position.y);
        }

        if (distX < 0.1f && distY < 0.01f)
        {
            Debug.Log("Snaping Y");
            transform.position = new Vector3(transform.position.x, targetPosition.y );
        }

        if (Vector3.Distance(transform.position, targetPosition) < Mathf.Epsilon )
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    //Coroutine to move a character
    private IEnumerator Move(Vector2 moveVector, Action OnMoveOver = null)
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

        targetPosition.x = Mathf.Floor(targetPosition.x) + 0.5f;
        targetPosition.y = Mathf.Floor(targetPosition.y) + 0.5f;

        //Check that the path is clear of obstructions
        if (!IsPathClear(targetPosition))
        {
            yield break;
        }
        IsMoving = true;
        //Do the actual moveing of the character
        while ((targetPosition - transform.position).sqrMagnitude > 0.1f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }
        IsMoving = false;
        transform.position = targetPosition;
        //Call delegate once move is over
        OnMoveOver?.Invoke();

    }

    private bool IsPathClear(Vector3 targetPosition)
    {
        Vector3 difference = targetPosition - transform.position;
        Vector3 direction = difference.normalized;
        if (Physics2D.BoxCast(transform.position + direction, new Vector2(0.2f, 0.2f), 0, direction, difference.magnitude - 1, GameLayers.I.SolidLayer | GameLayers.I.InteractableLayer | GameLayers.I.PlayerLayer))
        {
            return false;
        }
        return true;
    }


    public void TakeDamage(int damage)
    {
        health -= damage;
        Debug.Log("Enemy taking damage");
    }
}
