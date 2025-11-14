using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Interface to allow player to hit triggers
public interface IPlayerTriggerable
{
    void OnPlayerTriggered(PlayerController player);
}
