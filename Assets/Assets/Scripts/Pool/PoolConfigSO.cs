using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(menuName = "Pooling/Pool Config List")]
public class PoolConfigSO : ScriptableObject
{
    public List<PoolConfig> pools;
}
