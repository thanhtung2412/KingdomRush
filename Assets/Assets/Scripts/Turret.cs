using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Turret : MonoBehaviour
{
    private Vector3 nodePosition;
    private Collider2D coll;
    public Canvas uiInterface = null;
    public Text text;
    public GameObject Zone = null;
    private int number = 0;
    public Turret[] turrets;
    public bool wasPick = false;
    public bool allowClick = false;
    private Vector3 offset = new Vector3(0, 0.5f, 0);
    private bool wasCall = false;

    private SpriteRenderer sprite;
    public int cost = 10;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        allowClick = false;
        turrets = FindObjectsOfType<Turret>();
        nodePosition = transform.parent.transform.position;
        coll = GetComponent<Collider2D>();
        uiInterface = GameObject.Find("Canvas_Tower").GetComponent<Canvas>();
        text = uiInterface.transform.GetChild(0).transform.GetChild(0).transform.GetComponent<Text>();
        InvokeRepeating("CheckEnoughMoney", 0f, 0.5f);
    }
    void SetOnClickTrue()
    {
        allowClick = true;
        wasCall = false;
    }
    private void Update()
    {
        if (allowClick == false && !wasCall)
        {
            wasCall = true;
            Invoke("SetOnClickTrue", 0.1f);
        }
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition).origin, Vector3.zero);
        if (hit.collider != null)
        {
            if (hit.collider == coll)
            {
                wasPick = true;
            }
            else
            {
                wasPick = false;
                if (Input.GetMouseButtonDown(0) && allowClick == true)
                {
                    Invoke("Check", 0.1f);
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                wasPick = false;
                number = 0;
                HideUI();
                Destroy(transform.parent.gameObject, 0.1f);
            }
        }
    }
    private void Check()
    {
        turrets = FindObjectsOfType<Turret>();
        if (!turrets[0].wasPick && !turrets[1].wasPick && !turrets[2].wasPick && !turrets[3].wasPick)
        {

            HideUI();
            number = 0;
            Destroy(transform.parent.gameObject, 0.1f);
        }
        else
        {
            number = 0;
            if (Zone != null)
            {
                Destroy(Zone);
            }
        }
    }
    private void HideUI()
    {
        if (uiInterface.isActiveAndEnabled == true)
        {
            uiInterface.enabled = false;
        }
        if (Zone != null)
        {
            Destroy(Zone);
        }
    }
    private void OnMouseDown()
    {
        wasPick = true;
        SoundTower.instance.Click();
        if (cost > Manager.money)
        {
            return;
        }
        number++;
        ShowZone();
        ShowUiText();
        if (number >= 2)
        {
            HideUI();
            Manager.money -= cost;
            Manager.instance.SetCoin();
            number = 0;
            BuildTower();
        }
    }
    private void ShowUiText()
    {
        if (uiInterface.isActiveAndEnabled == false)
        {
            uiInterface.enabled = true;
            uiInterface.transform.position = transform.position + offset;

            if (this.transform.name == "Barrack")
            {
                text.text = "Nha Barrack";
            }
            else if (this.transform.name == "Mage")
            {
                text.text = "Nha Mage";
            }
            if (this.transform.name == "Cannon")
            {
                text.text = "Nha Cannon";
            }
            if (this.transform.name == "Archer")
            {
                text.text = "Nha Archer";
            }
        }
        else
        {
            if (uiInterface.transform.position == transform.position + offset)
            {
                uiInterface.enabled = false;
            }

            else
            {
                uiInterface.enabled = true;
                uiInterface.transform.position = transform.position + offset;
            }
        }
    }
    private void ShowZone()
    {
        if (this.gameObject.name == "Barrack")
        {
            if (Zone == null)
            {
                Zone = Instantiate(Resources.Load("Barrack/Zone0"), transform.parent.transform.parent.transform.position, Quaternion.identity) as GameObject;
                Zone.transform.parent = transform;
            }
            else
                Destroy(Zone);
        }
        else if (this.gameObject.name == "Archer")
        {
            if (Zone == null)
            {
                Zone = Instantiate(Resources.Load("Archer/Zone0"), transform.parent.transform.parent.transform.position, Quaternion.identity) as GameObject;
                Zone.transform.parent = transform;
            }
            else
                Destroy(Zone);
        }
        else if (this.gameObject.name == "Cannon")
        {
            if (Zone == null)
            {
                Zone = Instantiate(Resources.Load("Cannon/Zone0"), transform.parent.transform.parent.transform.position, Quaternion.identity) as GameObject;
                Zone.transform.parent = transform;
            }

            else
                Destroy(Zone);
        }
        else if (this.gameObject.name == "Mage")
        {
            if (Zone == null)
            {
                Zone = Instantiate(Resources.Load("Mage/Zone0"), transform.parent.transform.parent.transform.position, Quaternion.identity) as GameObject;
                Zone.transform.parent = transform;
            }

            else
                Destroy(Zone);
        }
    }
    private void BuildTower()
    {
        transform.parent.transform.parent.GetComponent<Collider2D>().enabled = false;
        if (this.transform.name == "Barrack")
        {
            Manager.instance.Build("BarrackBuild", nodePosition, this.gameObject);
        }
        else if (this.transform.name == "Mage")
        {
            Manager.instance.Build("MageBuild", nodePosition, this.gameObject);
        }
        else if (this.transform.name == "Cannon")
        {
            Manager.instance.Build("CannonBuild", nodePosition, this.gameObject);
        }
        else if (this.transform.name == "Archer")
        {
            Manager.instance.Build("ArcherBuild", nodePosition, this.gameObject);
        }
        Destroy(transform.parent.gameObject);
    }
    private void CheckEnoughMoney()
    {
        if (Manager.money >= cost)
        {
            sprite.color = Color.white;
        }
        else
        {
            sprite.color = Color.grey;
        }
    }

}
