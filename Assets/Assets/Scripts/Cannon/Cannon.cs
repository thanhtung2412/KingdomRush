using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cannon : MonoBehaviour
{
    [HideInInspector]
    public GameObject CurrentZone, NextZone; 

    public int index, nextIndex;

    [HideInInspector]
    public List<GameObject> enemies = new List<GameObject>();

    private GameObject target; 

    public float coolDown;

    public int dame;

    private float searchValue = 0.5f;

    public Transform posBullet; 

    private Animator anim;

    [HideInInspector]

    public GameObject cannonInterface = null; 

    private bool isShooting = false;

    private Canvas canvas;

    private TextMeshProUGUI speedTxt, dameTxt, rangeTxt;

    void Start()
    {
        canvas = CanvasInfoTower.instance.gameObject.GetComponent<Canvas>();
        speedTxt = CanvasInfoTower.instance.speedCannonTxt;
        dameTxt = CanvasInfoTower.instance.dameCannonTxt;
        rangeTxt = CanvasInfoTower.instance.rangeCannonTxt;
        if (canvas.enabled)
        {
            ShowUiInfo();
        }
        nextIndex = index + 1;
        CurrentZone = Instantiate(Resources.Load("Cannon/Zone" + index)) as GameObject;
        CurrentZone.transform.parent = transform;
        CurrentZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
        CurrentZone.GetComponent<SpriteRenderer>().color = Color.blue;
        CurrentZone.SetActive(false);
        if (Resources.Load("Cannon/Zone" + nextIndex) != null)
        {
            NextZone = Instantiate(Resources.Load("Cannon/Zone" + nextIndex)) as GameObject;
            NextZone.transform.parent = transform;
            NextZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
            NextZone.SetActive(false);
        }
        anim = GetComponent<Animator>();
        SoundTower.instance.CannonTower();
        UpgradeCannon(); 
        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 15)), 1, 150);
        GetComponent<SpriteRenderer>().sortingOrder = layer;
    }
    private void UpgradeCannon()
    {
        if (PlayerPrefs.GetInt("Cannonupgrade1") == 1)
        {
            dame += 5;
        }
        if (PlayerPrefs.GetInt("Cannonupgrade2") == 1)
        {
            GameObject zone = transform.Find("Zone").gameObject;
            zone.transform.localScale = new Vector2(zone.transform.localScale.x + 0.1f, zone.transform.localScale.y + 0.1f);
        }
        if (PlayerPrefs.GetInt("Cannonupgrade5") == 1)
        {
            dame += 10;
        }
    }
    void OnMouseDown() 
    {
        SoundTower.instance.Click();
        if (index < 3)
        {
            if (cannonInterface == null)
            {
                cannonInterface = Instantiate(Resources.Load("Interface/CannonInterface" + index), transform.position, Quaternion.identity) as GameObject;
                cannonInterface.transform.parent = this.transform;
                CurrentZone.SetActive(true);
                ShowUiInfo();
            }
            else
            {
                CurrentZone.SetActive(false);
                Destroy(cannonInterface, 0.2f);
                canvas.enabled = false;
                canvas.transform.GetChild(2).gameObject.SetActive(false);
            }
        }
        else
        {
            if (cannonInterface == null)
            {
                cannonInterface = Instantiate(Resources.Load("Interface/CannonInterface" + index), transform.position, Quaternion.identity) as GameObject;
                cannonInterface.transform.parent = this.transform;
                ShowUiInfo();
            }
            else
            {
                CurrentZone.SetActive(false);
                if (cannonInterface.activeSelf == false)
                {
                    cannonInterface.SetActive(true);
                    ShowUiInfo();
                }
                else
                {
                    cannonInterface.SetActive(false);
                    GameObject.Find("Canvas_Tower").GetComponent<Canvas>().enabled = false;
                    canvas.enabled = false;
                    canvas.transform.GetChild(2).gameObject.SetActive(false);
                }
            }
        }
    }
    void Update()
    {
        if (Manager.isFinishing == true) return;
        RemoveNull();
        if (enemies.Count > 0)
        {
            if (isShooting == false)
            {
                target = enemies[0];
                isShooting = true;
                Invoke("SetShootingFalse", coolDown);
                Shoot();
            }
        }
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition).origin, Vector3.zero);
        if (hit.collider == null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                canvas.enabled = false;
                canvas.transform.GetChild(2).gameObject.SetActive(false);
            }
        }
        else
        {
            if (hit.collider.gameObject.tag == "LimitSpell")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    canvas.enabled = false;
                    canvas.transform.GetChild(2).gameObject.SetActive(false);
                }
            }
        }
    }
    private void Shoot()
    {
        SoundTower.instance.Cannon_Fire();
        anim.SetTrigger("Fire");
    }
    private void SetShootingFalse()
    {
        isShooting = false;
    }
    public void ShowImageBullet()
    {
        InstanceBullet(posBullet);
    }
    private void InstanceBullet(Transform pos)
    {
        GameObject Bullet = Instantiate(Resources.Load("Cannon/Bullet" + index), pos.transform.position, Quaternion.identity) as GameObject;
        Parabol _Bullet = Bullet.GetComponent<Parabol>();
        _Bullet.Dame = dame;
        if (enemies.Count > 0)
        {
            if (target == null && enemies[0] != null) target = enemies[0];
            _Bullet.target = target;
            _Bullet.maxLaunch = GetMinSpeed();
        }
        else
            Destroy(Bullet);
    }
    private float GetMinSpeed()
    {
        float aux = 3f;
        while (moreSpeed(aux) == true)
        { aux = aux + searchValue; }
        return aux;
    }
    private bool moreSpeed(float speed)
    {
        if (enemies[0] == null) return false;
        bool aux = false;
        float xTarget = enemies[0].transform.position.x;
        float yTarget = enemies[0].transform.position.y;
        float xCurrent = transform.position.x;
        float yCurrent = transform.position.y;
        float xDistance = Mathf.Abs(xTarget - xCurrent);
        float yDistance = yTarget - yCurrent;
        float fireAngle = 1.57075f - (float)(Mathf.Atan((Mathf.Pow(speed, 2f) + Mathf.Sqrt(Mathf.Pow(speed, 4f) - 9.8f * (9.8f * Mathf.Pow(xDistance, 2f) + 2f * yDistance * Mathf.Pow(speed, 2f)))) / (9.8f * xDistance)));
        float xSpeed = (float)Mathf.Sin(fireAngle) * speed;
        float ySpeed = (float)Mathf.Cos(fireAngle) * speed;
        if ((xTarget - xCurrent) < 0f) { xSpeed = -xSpeed; }
        if (float.IsNaN(xSpeed) || float.IsNaN(ySpeed)) { aux = true; }
        return aux;
    }
    public void AddEnemy(GameObject enemy)
    {
        if (!enemies.Contains(enemy))
            enemies.Add(enemy);
    } 
    public void RemoveEnemy(GameObject enemy)
    {
        if (enemy != null)
        {
            enemies.Remove(enemy);
        }
    } 
    private void RemoveNull()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
            {
                enemies.RemoveAt(i);
            }
        }
    } 
    public void ShowNextZone(bool turn)
    {
        NextZone.SetActive(turn);
    } 
    public void ShowCurrentZone(bool turn)
    {
        CurrentZone.SetActive(turn);
    }

    private void ShowUiInfo()
    {
        canvas.enabled = true;
        canvas.transform.GetChild(0).gameObject.SetActive(false);
        canvas.transform.GetChild(1).gameObject.SetActive(false);
        canvas.transform.GetChild(3).gameObject.SetActive(false);
        canvas.transform.GetChild(2).gameObject.SetActive(true);
        dameTxt.text = dame.ToString();
        speedTxt.text = "Very Slow";
        if (index == 0) { rangeTxt.text = "Average"; }
        else if (index == 1) { rangeTxt.text = "Average"; }
        else if (index == 2) { rangeTxt.text = "Long"; }
        else if (index == 3) { rangeTxt.text = "Long"; }
        else { rangeTxt.text = "Average"; }
    }
}
