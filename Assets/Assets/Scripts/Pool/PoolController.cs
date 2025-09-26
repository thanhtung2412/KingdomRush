using System.Collections.Generic;
using UnityEngine;

public class PoolController : MonoBehaviour
{
    public static PoolController instance;

    public PoolConfigSO config;

    private Dictionary<PoolType, object> objectPools = new();
    private Dictionary<PoolType, ParticlePool> particlePools = new();
    private Dictionary<PoolType, Transform> poolHolders = new();

    private void Awake()
    {
        instance = this;
        InitializePools();
        DontDestroyOnLoad(gameObject);
    }

    private Transform CreateHolder(PoolType type)
    {
        if(poolHolders.TryGetValue(type, out var holder))
        {
            return holder;
        }
        GameObject holderObj = new GameObject($"{type}_Holder");
        holderObj.transform.SetParent(this.transform);
        poolHolders[type] = holderObj.transform;
        return holderObj.transform;
    }
    private void RegisterPool<T>(PoolType type, T prefab, int size, Transform holder) where T : MonoBehaviour
    {
        if (!objectPools.ContainsKey(type))
        {
            objectPools[type] = new GameObjectPool<T>(prefab, size, holder);
        }
    }
    public T Spawn<T>(PoolType type, Vector3 pos, Quaternion rot) where T : MonoBehaviour
    {
        if(objectPools.TryGetValue(type, out var poolObj) && poolObj is GameObjectPool<T> pool)
        {
            return pool.Spawn(pos, rot);
        }
        Debug.LogWarning($"[PoolController] Cannot spawn object. Pool {type} not found.");
        return null;
    }
    public void Despawn<T>(PoolType type, T obj) where T : MonoBehaviour
    {
        if (objectPools.TryGetValue(type, out var poolObj) && poolObj is GameObjectPool<T> pool)
        {
            pool.Despawn(obj);
        }
        else
        {
            Debug.LogWarning($"[PoolController] Cannot despawn. Pool {type} not found.");
        }
    }

    public GameObject SpawnParticle(PoolType type, Vector3 pos, Quaternion rot)
    {
        if (particlePools.TryGetValue(type, out var pool))
            return pool.Spawn(pos, rot);

        Debug.LogWarning($"[PoolController] Cannot spawn particle. Pool {type} not found.");
        return null;
    }

    public void DespawnParticle(PoolType type, GameObject obj)
    {
        if (particlePools.TryGetValue(type, out var pool))
            pool.ReturnToPool(obj);
        else
            Debug.LogWarning($"[PoolController] Cannot despawn particle. Pool {type} not found.");
    }
    private void InitializePools()
    {
        foreach (var entry in config.pools)
        {
            if (entry.prefab == null)
            {
                continue;
            }
            Transform holder = CreateHolder(entry.poolType);
            if (entry.isParticle)
            {
                particlePools[entry.poolType] = new ParticlePool(entry.prefab, entry.initialSize, holder);
            }
            else
            {
                switch (entry.poolType)
                {
                    //case PoolType.Bullet:
                    //    RegisterPool<Bullet>(entry.poolType, entry.prefab.GetComponent<Bullet>(), entry.initialSize, holder);
                    //    break;
                    case PoolType.Arrow:
                        RegisterPool<Parabol>(entry.poolType,entry.prefab.GetComponent<Parabol>(), entry.initialSize, holder);
                        break;
           
                    default:
                        Debug.LogWarning($"[PoolController] Unhandled PoolType: {entry.poolType}");
                        break;
                }
            }
        }
    }
}
