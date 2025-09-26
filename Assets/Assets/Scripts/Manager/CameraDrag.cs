using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraDrag : MonoBehaviour
{
    public float dragSpeed = 0.5f;
    public GameObject map { get; set; }
    public GameObject[] maplist;
    public float sizeXmap;
    public float sizeYmap;
    public float height;
    public float width;
    public float distanceX, distanceY;
    Camera cam;
    private Vector3 oldPos, panOrigin;
    void Start()
    {
        if (SceneManager.GetActiveScene().buildIndex == 2)
        {
            map = maplist[SpawnLevel.level - 1];
            map.SetActive(true);
        }
        else
        {
            map = maplist[0];
            map.SetActive(true);
        }
        sizeXmap = map.GetComponent<SpriteRenderer>().sprite.bounds.size.x * 0.5f;
        sizeYmap = map.GetComponent<SpriteRenderer>().sprite.bounds.size.y * 0.5f;
        cam = Camera.main;
        height = cam.orthographicSize;
        width = height * cam.aspect;
        distanceX = Mathf.Abs(sizeXmap - width);
        distanceY = Mathf.Abs(sizeYmap - height);
        transform.position = new Vector3(Mathf.Clamp(transform.position.x, map.transform.position.x - distanceX, map.transform.position.x + distanceX), Mathf.Clamp(transform.position.y, map.transform.position.y - distanceY, map.transform.position.y + distanceY), -10f);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            oldPos = transform.position;
            panOrigin = Camera.main.ScreenToViewportPoint(Input.mousePosition);                
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 pos = Camera.main.ScreenToViewportPoint(Input.mousePosition) - panOrigin;   
            transform.position = oldPos + -pos * dragSpeed;
            transform.position = new Vector3(Mathf.Clamp(transform.position.x, map.transform.position.x - distanceX, map.transform.position.x + distanceX), Mathf.Clamp(transform.position.y, map.transform.position.y - distanceY, map.transform.position.y + distanceY), -10f);
        }

    }
}
