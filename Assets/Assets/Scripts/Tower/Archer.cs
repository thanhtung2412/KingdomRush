using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class Archer : MonoBehaviour
{
    [HideInInspector]
    public GameObject currentZone, nextZone;
    public int archerIndex, nextIndex;
    [HideInInspector]
    public List<GameObject> enemies = new List<GameObject>();
    public GameObject target;
    public float coolDown;
    public int dame;
    private float value = 0.5f;

    public Transform posDown1;

    public Transform posDown2;

    public Transform posUp1;

    public Transform posUp2;

    [SerializeField] private Transform solider1;

    [SerializeField] private Transform solider2;

    [SerializeField] private Animator soliderAnim1;

    [SerializeField] private Animator solideAnim2;

    private GameObject archerInterface = null;

    public bool isShooting = false;

    public bool isGun;

    private Canvas canvas;

    private GameObject archerUi;

    private TextMeshProUGUI speedText, dametext, rangeText;

    private SpriteRenderer sprite;
    void Start()
    {
        UpgradeArcher();
        canvas = CanvasInfoTower.instance.gameObject.GetComponent<Canvas>();
        archerUi = CanvasInfoTower.instance.archerUi;
        dametext = CanvasInfoTower.instance.dameArcherTxt;
        speedText = CanvasInfoTower.instance.speedArcherTxt;
        rangeText = CanvasInfoTower.instance.rangeArcherTxt;
        nextIndex = archerIndex + 1;

        currentZone = Instantiate(Resources.Load("Archer/Zone" + archerIndex)) as GameObject;
        currentZone.transform.parent = transform;
        currentZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
        currentZone.GetComponent<SpriteRenderer>().color = Color.blue;
        currentZone.SetActive(false);
        if (Resources.Load("Archer/Zone" + nextIndex) != null)
        {
            nextZone = Instantiate(Resources.Load("Archer/Zone" + nextIndex)) as GameObject;
            nextZone.transform.parent = transform;
            nextZone.transform.position = new Vector3(transform.position.x, transform.position.y, 1f);
            nextZone.SetActive(false);
        }
        if (canvas.enabled == true)
            EnableUiInfo();
        SoundTower.instance.ArcherTower();
        sprite = GetComponent<SpriteRenderer>();
        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 15)), 1, 150);
        sprite.sortingOrder = layer;
    }
    private void UpgradeArcher()
    {
        if (PlayerPrefs.GetInt("Archerupgrade2") == 1)
        {
            GameObject zone = transform.Find("Zone").gameObject;
            zone.transform.localScale = new Vector2(zone.transform.localScale.x + 0.1f, zone.transform.localScale.y + 0.1f);
        }
        if (PlayerPrefs.GetInt("Archerupgrade3") == 1)
        {
            dame += 2;
        }
        if (PlayerPrefs.GetInt("Archerupgrade4") == 1)
        {
            GameObject zone = transform.Find("Zone").gameObject;
            zone.transform.localScale = new Vector2(zone.transform.localScale.x + 0.1f, zone.transform.localScale.y + 0.1f);
        }
        if (PlayerPrefs.GetInt("Archerupgrade5") == 1)
        {
            dame += 2;
        }
    }
    void OnMouseDown()
    {
        SoundTower.instance.Click();
        if (archerIndex < 3)
        {
            if (archerInterface == null)
            {
                archerInterface = Instantiate(Resources.Load("Interface/ArcherInterface" + archerIndex), transform.position, Quaternion.identity) as GameObject;
                archerInterface.transform.parent = this.transform;
                currentZone.SetActive(true);
                EnableUiInfo();
            }
            else
            {
                currentZone.SetActive(false);
                Destroy(archerInterface, 0.2f);
                canvas.enabled = false;
                archerUi.SetActive(false);
            }
        }
        else
        {
            if (archerInterface == null)
            {
                archerInterface = Instantiate(Resources.Load("Interface/ArcherInterface" + archerIndex), transform.position, Quaternion.identity) as GameObject;
                archerInterface.transform.parent = this.transform;
                EnableUiInfo();
            }
            else
            {
                currentZone.SetActive(false);
                if (archerInterface.activeSelf == false)
                {
                    archerInterface.SetActive(true);
                    EnableUiInfo();
                }
                else
                {
                    archerInterface.SetActive(false);
                    GameObject.Find("Canvas_Tower").GetComponent<Canvas>().enabled = false;
                    canvas.enabled = false;
                    archerUi.SetActive(false);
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
            target = enemies[0];
            if (isShooting == false && !isGun)
            {
                isShooting = true;
                Invoke("SetShootingFalse", coolDown);
                StartCoroutine(ShootArrow());
            }
            else if (isShooting == false && isGun)
            {
                isShooting = true;
                Invoke("SetShootingFalse", coolDown);
                StartCoroutine(ShootBullet());
            }
        }
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition).origin, Vector3.zero);
        if (hit.collider == null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                canvas.enabled = false;
                archerUi.SetActive(false);
            }
        }
        else
        {
            if (hit.collider.gameObject.tag == "LimitSpell")
            {
                if (Input.GetMouseButton(0))
                {
                    canvas.enabled = false;
                    archerUi.SetActive(false);
                }
            }
        }
    }
    IEnumerator ShootArrow()
    {
        if (target == null) yield break;
        if (transform.position.x < target.transform.position.x)
        {
            solider1.transform.localScale = new Vector3(1, 1, 1);
            solider2.transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            solider1.transform.localScale = new Vector3(-1, 1, 1);
            solider2.transform.localScale = new Vector3(-1, 1, 1);
        }
        if (target == null) yield break;

        if (transform.position.y < target.transform.position.y)
        {
            if (enemies.Count == 0)
            {
                yield break;
            }
            soliderAnim1.SetTrigger("Atk_up");
            yield return new WaitForSeconds(0.5f);
            MakeArrow(posUp1);
            if (enemies.Count == 0)
            {
                yield break;
            }
            solideAnim2.SetTrigger("Atk_up");
            yield return new WaitForSeconds(0.5f);
            MakeArrow(posUp2);
        }
        else
        {
            if (enemies.Count == 0)
            {
                yield break;
            }
            soliderAnim1.SetTrigger("Atk_down");
            yield return new WaitForSeconds(0.5f);
            MakeArrow(posDown1);
            if (enemies.Count == 0)
            {
                yield break;
            }
            solideAnim2.SetTrigger("Atk_down");
            yield return new WaitForSeconds(0.5f);
            MakeArrow(posDown2);
        }
    }
    private void SetShootingFalse()
    {
        isShooting = false;
    }
    private void MakeArrow(Transform pos)
    {
        GameObject arrow = Instantiate(Resources.Load("Archer/Arrow"), pos.transform.position, Quaternion.identity) as GameObject;
        Parabol _arrow = arrow.GetComponent<Parabol>();
        _arrow.Dame = dame;
        if (enemies.Count > 0)
        {
            if (target == null && enemies[0] != null) target = enemies[0];
            _arrow.target = target;
            _arrow.maxLaunch = GetMinSpeed();
        }
        else
        {
            Destroy(arrow);
        }
    }
    private float GetMinSpeed()
    {
        float aux = 1f;
        while (MoreSpeed(aux) == true)
        {
            aux = aux + value;
        }
        return aux;
    }
    private bool MoreSpeed(float speed)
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
    public void ShowNextZone(bool turn)
    {
        nextZone.SetActive(turn);
    }
    public void ShowCurrentZone(bool turn)
    {
        currentZone.SetActive(turn);
    }
    IEnumerator ShootBullet()
    {
        RemoveNull();
        if (target == null)
        {
            yield break;
        }
        if (transform.position.x < target.transform.position.x)
        {
            transform.Find("Solider").transform.localScale = new Vector3(1, 1, 1);
            transform.Find("Solider2").transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.Find("Solider").transform.localScale = new Vector3(-1, 1, 1);
            transform.Find("Solider2").transform.localScale = new Vector3(-1, 1, 1);
        }
        if (target == null)
        {
            yield break;
        }
        if (transform.position.y < target.transform.position.y)
        {
            soliderAnim1.SetTrigger("Atk_up");
            yield return new WaitForSeconds(0.5f);
            MakeBullet(posUp1, false, false);
            solideAnim2.SetTrigger("Atk_up");
            yield return new WaitForSeconds(0.5f);
            MakeBullet(posUp1, false, false);
        }
        else
        {
            soliderAnim1.SetTrigger("Atk_down");
            yield return new WaitForSeconds(0.5f);
            MakeBullet(posDown1, false, false);
            solideAnim2.SetTrigger("Atk_down");
            yield return new WaitForSeconds(0.5f);
            MakeBullet(posDown2, false, false);
        }
    }
    private void MakeBullet(Transform pos, bool oneshot, bool shootgun)
    {
        GameObject bullet = Instantiate(Resources.Load("Archer/Bullet_gun"), pos.transform.position, Quaternion.identity) as GameObject;
        Gun _bullet = bullet.GetComponent<Gun>();
        if (oneshot == false)
            _bullet.dame = dame;
        else
            _bullet.dame = 500;
        if (enemies.Count == 0)
        {
            Destroy(bullet);
        }
        else
        {
            if (target == null && enemies[0] != null) target = enemies[0];
            _bullet.enemy = target;
        }
    }
    private void EnableUiInfo()
    {
        canvas.enabled = true;
        canvas.transform.GetChild(1).gameObject.SetActive(false);
        canvas.transform.GetChild(2).gameObject.SetActive(false);
        canvas.transform.GetChild(3).gameObject.SetActive(false);
        canvas.transform.GetChild(0).gameObject.SetActive(true);
        dametext.text = dame.ToString();
        if (coolDown <= 0.5) { speedText.text = "Very Fast"; }
        else if (coolDown > 0.5 && coolDown < 1) { speedText.text = "Fast"; }
        else if (coolDown > 1 && coolDown < 1.5) { speedText.text = "Medium"; }
        else { speedText.text = "Slow"; }
        if (archerIndex == 0) { rangeText.text = "Short"; }
        else if (archerIndex == 1) { rangeText.text = "Average"; }
        else if (archerIndex == 2) { rangeText.text = "Long"; }
        else if (archerIndex == 3) { rangeText.text = "Great"; }
        else { rangeText.text = "Extreme"; }
    }
    void RemoveNull()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (enemies[i] == null)
                enemies.Remove(enemies[i]);
        }
    }
}
