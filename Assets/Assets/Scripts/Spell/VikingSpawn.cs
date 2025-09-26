using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class VikingSpawn : MonoBehaviour
{
    public GameObject[] vikings;
    public Transform[] pos;
    private bool move = true;
    public bool active = false;
    void Update()
    {
        if (move == false) return;
        if (Input.GetMouseButton(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePos.x, mousePos.y, 0);
        }
        if (Input.GetMouseButtonUp(0))
        {
            Check();
        }
    }
    private void Check()
    {
        if (active)
        {
            FindObjectOfType<SetViking>().ChangeImage();
            move = false;
            SpawnViking();
        }
    }
    private void SpawnViking()
    {
        SoundTower.instance.SoliderSpawn();
        for (int i = 0; i <= 1; i++)
        {
            Instantiate(vikings[i], pos[i].position, Quaternion.identity);
        }
        SetViking.countTime = true;
        Destroy(gameObject, 0.2f);
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "LimitSpell")
        {
            active = true;
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.tag == "LimitSpell")
        {
            active = false;
        }
    }
}
