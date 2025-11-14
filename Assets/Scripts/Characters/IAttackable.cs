using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Interface for an object taking damage
public interface IAttackable 
{
    public void TakeDamage(int damage);
}
