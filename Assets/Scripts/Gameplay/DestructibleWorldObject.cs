//using EcoSim;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestructibleWorldObject : MonoBehaviour, Interactable
{

    [SerializeField] ItemDefinition itemEffected;
    [SerializeField] int supplyChange;
    [SerializeField] int demandChange;
    [SerializeField] Sprite destroyedVersion;
    [SerializeField] Sprite goodVersion;
    [SerializeField] float respawnTime;
    private SpriteRenderer spriteRenderer;

    private float TimeDestroyed = 0;
    private bool isDestroyed = false;
    public void Interact(Transform initiator)
    {
        if (!isDestroyed)
        {
            isDestroyed = true;
            TimeDestroyed = Time.time;
            Debug.Log(TimeDestroyed);
            spriteRenderer.sprite = destroyedVersion;
            EcoSimBridge.NotifyOfChange(itemEffected, supplyChange, demandChange);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(TimeDestroyed != 0)
        {
            if(Time.time - TimeDestroyed > respawnTime)
            {
                Debug.Log("Re-spawning Tree");
                isDestroyed = false;
                TimeDestroyed = 0;
                spriteRenderer.sprite = goodVersion;
            }
        }   
    }
}
