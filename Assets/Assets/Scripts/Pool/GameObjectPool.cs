
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool<T> where T : MonoBehaviour
{
    private T prefab;
    private Transform parent;
    private Stack<T> poolStack;

    public GameObjectPool(T prefab, int size, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
        poolStack = new Stack<T>(size);

        for(int i = 0; i < size; i++)
        {
            T obj = GameObject.Instantiate(prefab, parent);
            obj.gameObject.SetActive(false);
            poolStack.Push(obj);
        }
    }
    public T Spawn(Vector3 position, Quaternion rotation)
    {
        T obj = poolStack.Count > 0 ? poolStack.Pop() : GameObject.Instantiate(prefab, parent); 
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.gameObject.SetActive(true);
        return obj;
    }
    public void Despawn(T obj)
    {
        obj.gameObject.SetActive(false);
        obj.transform.SetParent(parent);
        poolStack.Push(obj);
    }

}
