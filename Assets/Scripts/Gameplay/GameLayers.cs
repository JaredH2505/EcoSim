using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Singleton settings class to provide refereces to correct Unity layers
public class GameLayers : MonoBehaviour
{
    //References to Unity layer masks
    [SerializeField] private LayerMask solidLayer;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask portalsLayer;
    [SerializeField] private LayerMask enemiesLayer;
    [SerializeField] private LayerMask backgroundLayer;
    //Singleton reference
    public static GameLayers I { get; private set; }

    //Setup singleton reference
    private void Awake()
    {
        if(I != null && I != this)
        {
            Destroy(this);
        }
        else
        {
            I = this;
        }
    }
    //Return reference given layers
    public LayerMask SolidLayer
    {
        get => solidLayer;
    }

    public LayerMask InteractableLayer
    {
        get => interactableLayer;
    }
    public LayerMask PlayerLayer
    {
        get => playerLayer;
    }

    public LayerMask BackGround
    {
        get => backgroundLayer;
    }

    public LayerMask UnWalkableLayer
    {
        get => solidLayer | interactableLayer | playerLayer | enemiesLayer;
    }

    public LayerMask PortalsLayer
    {
        get => portalsLayer;
    }
    public LayerMask TriggerableLayers
    {
        get => portalsLayer;
    }
    public LayerMask EnemyLayer
    {
        get => enemiesLayer;
    }
}
