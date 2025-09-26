using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "InfoEnemy")] 
public class InfoEnemy : ScriptableObject
{
    public int maxHeal;
    public int dame;
    public float moveSpeed;
    public int armor;
    public int resistantMagic;
}
