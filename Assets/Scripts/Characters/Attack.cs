using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Attack : MonoBehaviour
{
    //Basic configeration for a generic attack
    [SerializeField] private float lifeTime;
    [SerializeField] private int damage;
    [SerializeField] private float size;
    [SerializeField] private int hitCount;
    [SerializeField] private float speed = 0;
    [SerializeField] private Vector2 direction = Vector2.zero;
    private int hitConnected = 0;

    //Set the speed and direction
    public void SetSpeedAndDirection(float speed, Vector2 dir)
    {
        this.speed = speed;
        this.direction = dir;
    }

    //Move the attack and check for hits
    private void Update()
    {
        //skip update if gamestate is not standard
        if (GameplayManager.Instance.State != GameplayManager.GameState.Standard)
            return;

        //Check if the attack times out
        if (lifeTime > 0)
        {
            lifeTime -= Time.deltaTime;
            //Get objects that overlap the attack
            Collider2D[] objectsHit = Physics2D.OverlapCircleAll(transform.position,size,GameLayers.I.PlayerLayer | GameLayers.I.InteractableLayer | GameLayers.I.EnemyLayer);
            //Loop over objects hit
            foreach (Collider2D collider in objectsHit)
            {
                //Try to apply damage by the IAttackable interface
                IAttackable hitCharacter = collider.GetComponent<IAttackable>();
                if (hitCharacter != null)
                {
                    hitCharacter.TakeDamage(damage);
                    hitConnected++;
                    if(hitConnected > hitCount)
                    {
                        Destroy(gameObject);
                        return;
                    }
                }
            }
        }
        else
        {
            //Destroy attack at end of life
            Destroy(gameObject);
        }
        //Move attack
        if(speed > 0)
        {
            Vector3 targetPos = transform.position;
            targetPos.x += direction.x * speed * Time.deltaTime;
            targetPos.y += direction.y * speed * Time.deltaTime;
            transform.position = targetPos;
        }
        
    }



}
