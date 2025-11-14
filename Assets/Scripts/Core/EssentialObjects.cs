using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Basic script to make object persist on scene load
public class EssentialObjects : MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
