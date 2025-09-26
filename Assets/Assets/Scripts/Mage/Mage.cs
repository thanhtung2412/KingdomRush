using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Mage : MonoBehaviour
{
    public int mageIndex, nextIndex;

    private Animator anim;

    private Animator witchAnim;

    public List<GameObject> enemies = new List<GameObject>();

    public GameObject target = null;
    public float coolDown;


    public Transform posDown, posUp;

    public int dame;

    private GameObject mageInterface = null;

    private GameObject currentZone, nextZone;

    public bool isShooting = false;

    private bool shootUp;

    public Transform posLaze;

    private Canvas canvas;

    private TextMeshProUGUI speedTxt, dameTxt, rangeTxt;

    void Start()
    {
        UpgradeMage();
        canvas = CanvasInfoTower.instance.gameObject.GetComponent<Canvas>();

        dameTxt = CanvasInfoTower.instance.dameMageTxt;
        speedTxt = CanvasInfoTower.instance.speedMageTxt;
        rangeTxt = CanvasInfoTower.instance.rangeMageTxt;

        nextIndex = mageIndex + 1;
        currentZone = Instantiate(Resources.Load("Mage/Zone" + mageIndex)) as GameObject;
        currentZone.transform.parent = transform;
        currentZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
        currentZone.GetComponent<SpriteRenderer>().color = Color.blue;
        currentZone.SetActive(false);
        if (Resources.Load("Mage/Zone" + nextIndex) != null)
        {
            nextZone = Instantiate(Resources.Load("Mage/Zone" + nextIndex)) as GameObject;
            nextZone.transform.parent = transform;
            nextZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
            nextZone.SetActive(false);
        }

        anim = GetComponent<Animator>();
        InvokeRepeating("SlowUpdate", 0, 0.2f);
        witchAnim = transform.Find("Witch").GetComponent<Animator>();
        SoundTower.instance.MageTower();
        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 15)), 1, 150);
        GetComponent<SpriteRenderer>().sortingOrder = layer;
    }
    private void UpgradeMage()
    {
        if (PlayerPrefs.GetInt("Mageupgrade1") == 1)
        {
            GameObject zone = transform.Find("Mage").gameObject;
            zone.transform.localScale = new Vector2(zone.transform.localScale.x + 0.1f, zone.transform.localScale.y + 0.1f);
        }
        if (PlayerPrefs.GetInt("Mageupgrade2") == 1)
        {
            dame += 5;
        }
        if (PlayerPrefs.GetInt("Mageupgrade4") == 1)
        {
            dame += 5;
        }
        if (PlayerPrefs.GetInt("Mageupgrade5") == 1)
        {
            dame += 5;
        }
    }
    void SlowUpdate()
    {
        if (Manager.isFinishing == true) return;
        RemoveNull();
        if (enemies.Count == 0)
        {
            return;
        }
        else
        {
            target = enemies[0];
        }

        if (target == null && enemies.Count > 0)
        {
            target = enemies[0];
        }
        else
        {
            if (isShooting == false)
            {
                isShooting = true;
                Invoke("SetShootingFalse", coolDown);
                StartCoroutine(Shoot());
            }
        }
    }
    void Update()
    {
        if (Manager.isFinishing == true) return;
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition).origin, Vector3.zero);
        if (hit.collider == null)
        {
            if (Input.GetMouseButton(0))
            {
                canvas.enabled = false;
                canvas.transform.GetChild(3).gameObject.SetActive(false);
            }
        }
        else
        {
            if (hit.collider.gameObject.tag == "LimitSpell")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    canvas.enabled = false;
                    canvas.transform.GetChild(3).gameObject.SetActive(false);
                }
            }
        }
    }
    IEnumerator Shoot()
    {
        anim.SetTrigger("Fire");
        if (enemies.Count > 0)
            CheckFlip(target);
        else
            yield break;

        if (shootUp)
        {
            witchAnim.SetTrigger("Up");
            yield return new WaitForSeconds(0.35f);
            if (mageIndex < 3 || mageIndex == 4)
                MakeBullet(posUp.position);
            else
                MakeLaze();
        }
        else
        {
            witchAnim.SetTrigger("Down");
            yield return new WaitForSeconds(0.4f);
            if (mageIndex < 3 || mageIndex == 4)
                MakeBullet(posUp.position);
            else
                MakeLaze();
        }
    }
    private void SetShootingFalse()
    {
        isShooting = false;
    }
    public void MakeBullet(Vector3 pos)
    {
        if (mageIndex == 4)
        {
            GameObject bullet = Instantiate(Resources.Load("Mage/Mage_bullet"), pos, Quaternion.identity) as GameObject;
            RemoveNull();
            if (enemies.Count > 0)
            {
                if (target == null && enemies[0] != null)
                {
                    target = enemies[0];
                }
                bullet.GetComponent<Ball>().target = this.target;
            }
            else
                Destroy(bullet);
            bullet.GetComponent<Ball>().dame = this.dame;
        }
        else
        {
            GameObject bullet = Instantiate(Resources.Load("Mage/Ball"), pos, Quaternion.identity) as GameObject;
            if (enemies.Count > 0)
            {
                if (target == null && enemies[0] != null)
                {
                    target = enemies[0];
                }
                bullet.GetComponent<Ball>().target = this.target;
            }
            else
                Destroy(bullet);
            bullet.GetComponent<Ball>().dame = this.dame;
        }
    }
    public void MakeLaze()
    {
        SoundTower.instance.MageLaze();
        int type = Random.Range(1, 3);
        if (type == 1)
        {
            GameObject bullet = Instantiate(Resources.Load("Mage/Laze" + type), posLaze.position, Quaternion.identity) as GameObject;
            RemoveNull();
            if (enemies.Count > 0)
            {
                if (target == null && enemies[0] != null)
                {
                    target = enemies[0];
                }
                target = enemies[0];
                bullet.GetComponent<Light>().Target = this.target;
            }
            else
                Destroy(bullet);
            bullet.GetComponent<Light>().dame = this.dame;
        }
        else if (type == 2)
        {
            GameObject bullet = Instantiate(Resources.Load("Mage/Laze" + type), posLaze.position, Quaternion.identity) as GameObject;
            RemoveNull();
            if (enemies.Count > 0)
            {
                if (target == null && enemies[0] != null)
                {
                    target = enemies[0];
                }
                target = enemies[0];
                bullet.GetComponent<Light>().Target = this.target;
            }
            else
                Destroy(bullet);
            bullet.GetComponent<Light>().dame = this.dame;
        }
    }
    private void CheckFlip(GameObject target)
    {
        if (transform.position.y <= target.transform.position.y)
        {
            shootUp = true;
        }
        else
        {
            shootUp = false;
        }
    }
    public void AddEnemy(GameObject enemy)
    {
        if (!enemies.Contains(enemy))
        {
            enemies.Add(enemy);
        }
    }
    public void RemoveEnemy(GameObject enemy)
    {
        if (enemies.Contains(enemy))
        {
            enemies.Remove(enemy);
        }
    }
    private void RemoveNull()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
                enemies.Remove(enemies[i]);
        }
    }
    void OnMouseDown()
    {
        SoundTower.instance.Click();
        if (mageIndex < 3)
        {
            if (mageInterface == null)
            {
                mageInterface = Instantiate(Resources.Load("Interface/MageInterface" + mageIndex), transform.position, Quaternion.identity) as GameObject;
                mageInterface.transform.parent = this.transform;
                currentZone.SetActive(true);
                EnableUI_Infomation();
            }
            else
            {
                currentZone.SetActive(false);
                Destroy(mageInterface, 0.2f);
                canvas.enabled = false;
                canvas.transform.GetChild(3).gameObject.SetActive(false);
            }
        }
        else
        {
            if (mageInterface == null)
            {
                mageInterface = Instantiate(Resources.Load("Interface/MageInterface" + mageIndex), transform.position, Quaternion.identity) as GameObject;
                mageInterface.transform.parent = this.transform;
                EnableUI_Infomation();
            }
            else
            {
                if (mageInterface.activeSelf == false)
                {
                    mageInterface.SetActive(true);
                    EnableUI_Infomation();
                }
                else
                {
                    mageInterface.SetActive(false);
                    canvas.enabled = false;
                    GameObject.Find("Canvas_Tower").GetComponent<Canvas>().enabled = false;
                    canvas.transform.GetChild(3).gameObject.SetActive(false);
                }
            }
        }
    }
    public void ShowNextZone(bool turn)
    {
        nextZone.SetActive(turn);
    }
    public void ShowCurrentZone(bool turn)
    {
        currentZone.SetActive(turn);
    }
    private void EnableUI_Infomation()
    {
        canvas.enabled = true;
        canvas.transform.GetChild(0).gameObject.SetActive(false);
        canvas.transform.GetChild(1).gameObject.SetActive(false);
        canvas.transform.GetChild(2).gameObject.SetActive(false);
        canvas.transform.GetChild(3).gameObject.SetActive(true);
        dameTxt.text = dame.ToString();
        if (coolDown <= 0.5) { speedTxt.text = "Very Fast"; }
        else if (coolDown > 0.5 && coolDown < 1) { speedTxt.text = "Fast"; }
        else if (coolDown > 1 && coolDown < 1.5) { speedTxt.text = "Medium"; }
        else { speedTxt.text = "Slow"; }
        if (mageIndex == 0) { rangeTxt.text = "Short"; }
        else if (mageIndex == 1) { rangeTxt.text = "Average"; }
        else if (mageIndex == 2) { rangeTxt.text = "Long"; }
        else if (mageIndex == 3) { rangeTxt.text = "Great"; }
        else { rangeTxt.text = "Great"; }
    }
}
