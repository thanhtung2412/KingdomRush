using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "InfoKnight")]
public class InfoKnight : ScriptableObject
{
    public int dame;
    public int armor;
    public float moveSpeed;
    public float maxHeal;
    public int timeResSpawn;
    public float coolDown;
    public float radius;
}
