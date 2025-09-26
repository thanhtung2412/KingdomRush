using System.Collections.Generic;
using UnityEngine;
public class ParticlePool 
{
    private GameObject prefab;
    private Transform parent;
    private Stack<GameObject> poolStack;
    public ParticlePool(GameObject prefab, int size, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
        poolStack = new Stack<GameObject>(size);

        for(int i = 0; i < size; i++)
        {
            var obj = GameObject.Instantiate(prefab, parent);
            obj.SetActive(false);
            poolStack.Push(obj);
        }
    }
    public GameObject Spawn(Vector3 position, Quaternion rotation)
    {
        GameObject obj = poolStack.Count > 0 ? poolStack.Pop() : GameObject.Instantiate(prefab, parent);

        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);

        var ps = obj.GetComponent<ParticleSystem>();
        if(ps != null)
        {
            ps.Play();
        }
        return obj;
    }
    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.SetParent(parent);
        poolStack.Push(obj);
    }
}
