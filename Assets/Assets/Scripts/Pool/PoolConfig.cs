using UnityEngine;

[System.Serializable]
public class PoolConfig
{
    public PoolType poolType;
    public GameObject prefab;
    public int initialSize = 5;
    public bool isParticle = false;
}
