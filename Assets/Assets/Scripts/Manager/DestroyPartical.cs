using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyPartical : MonoBehaviour
{
    public float timelife;
    void Start()
    {
        Invoke("onDestroy", timelife);
    }
    void onDestroy()
    {
        Destroy(this.gameObject);
    }
}
