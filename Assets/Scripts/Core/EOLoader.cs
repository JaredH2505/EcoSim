using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Load the essential objects into the scene if there are no copies already loaded 
public class EOLoader : MonoBehaviour
{
    [SerializeField] GameObject essentialObjectsPrefab;

    //Load objects if no copies have alreay done so
    private void Awake()
    {
        var excistingObjects = FindObjectsOfType<EssentialObjects>();
        if(excistingObjects.Length == 0)
        {
            Instantiate(essentialObjectsPrefab, new Vector3(0,0,0),Quaternion.identity);
        }
    }
}
