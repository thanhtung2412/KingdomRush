using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Barrack : MonoBehaviour
{
    public GameObject knight; 

    public Transform flag;

    private GameObject knight1, knight2, knight3;

    private KnightController knightControll1, knightControll2, knightControll3;

    private Vector3 offset1, offset2, offset3;    

    public float timeToMove;

    public Transform gate;

    private Animator barrackAnim;

    public int index = 0;

    [HideInInspector]
    public Vector3 pos1, pos2, pos3; 

    public bool spawnFirstime = true;

    public Sprite[] spritesSolider; 

    private GameObject BarrackInter = null;
    
    private Canvas canvas;

    private Image soliderImage;

    private TextMeshProUGUI heal, dame, armor, respawn;
    void Start()
    {
        canvas = CanvasInfoTower.instance.gameObject.GetComponent<Canvas>();
        soliderImage = CanvasInfoTower.instance.soliderImage;       
        heal = CanvasInfoTower.instance.healBarrackText;
        dame = CanvasInfoTower.instance.dameArcherTxt;
        armor = CanvasInfoTower.instance.armorBarrackText;
        respawn = CanvasInfoTower.instance.respanwBarrackText;

        soliderImage.sprite = spritesSolider[index];
   
        offset1 = new Vector3(-0.15f, 0.1f, 0);
        offset2 = new Vector3(0, -0.1f, 0);
        offset3 = new Vector3(0.15f, 0.1f, 0);
 
        flag = this.transform.gameObject.transform.Find("Flag");
        InvokeRepeating("UpdateLate", 0, 0.5f);
        barrackAnim = GetComponent<Animator>();
		if (spawnFirstime) 
		{ StartCoroutine(SpawnFirstTime(1f, 1f, 1f)); }
		else 
            SpawnKnight();
		
		int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 30)), 1, 150); 
        GetComponent<SpriteRenderer>().sortingOrder = layer;
    }

    void UpdateLate()
    {
        SetPosFlag();
        if (knightControll1 != null) 
        {
            heal.text = knightControll1.maxHeal.ToString();
            if (knightControll1.armor < 5) { armor.text = "None"; }
            else if (knightControll1.armor >= 5 && knightControll1.armor < 10) { armor.text = "Low"; }
            else { armor.text = "Medium"; }
            dame.text = knightControll1.dame.ToString();
            respawn.text = knightControll1.timeResSpawn.ToString();
        }
        if(knight1==null||knight2==null||knight3 == null)
        {
            StartRespawn(10);
        }
    }
    void Update()
    {
        if (Manager.isFinishing == true) return;

        if (knightControll1 != null)
        {
            if (knight1.activeSelf && (knightControll1.target == null || knightControll1.allowMove==false))
            {
				if (knight1.transform.position != (flag.transform.position + offset1))
                {
					knight1.transform.position = Vector2.MoveTowards(knight1.transform.position, flag.transform.position + offset1, Time.deltaTime * timeToMove);
                    if (knightControll1 != null)
                    {
						knightControll1.anim.SetInteger("Change", 1);
						knightControll1.CheckFlipWith(flag.gameObject);
                    }
                }
            }
        }
        if (knightControll2 != null)
        {
            if (knight2.activeSelf && (knightControll2.target == null || knightControll2.allowMove == false))
            {
                if (knight2.transform.position != (flag.transform.position + offset2))
                {
                    knight2.transform.position = Vector3.MoveTowards(knight2.transform.position, flag.transform.position + offset2, Time.deltaTime * timeToMove);
                    if (knightControll2 != null)
                    {
                        knightControll2.anim.SetInteger("Change", 1);
                        knightControll2.CheckFlipWith(flag.gameObject);
                    }
                }
            }
        }
        if (knightControll3 != null)
        {
            if (knight3.activeSelf && (knightControll3.target == null || knightControll1.allowMove == false))
            {
                if (knight3.transform.position != (flag.transform.position + offset3))
                {
                    knight3.transform.position = Vector3.MoveTowards(knight3.transform.position, flag.transform.position + offset3, Time.deltaTime * timeToMove);
                    if (knightControll3 != null)
                    {
                        knightControll3.anim.SetInteger("Change", 1);
                        knightControll3.CheckFlipWith(flag.gameObject);
                    }
                }
            }
        }
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition).origin, Vector3.zero);
        if (hit.collider == null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                canvas.enabled = false;
                canvas.transform.GetChild(1).gameObject.SetActive(false);
            }
        }
        else
        {
            if (hit.collider.gameObject.tag == "LimitSpell")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    canvas.enabled = false;
                    canvas.transform.GetChild(1).gameObject.SetActive(false);
                }
            }
        }
    }
    private void SetPosFlag()
    {
        if (knightControll1 != null)
            knightControll1.positionFlag = flag.transform.position + offset1;
        if (knightControll2 != null)
            knightControll2.positionFlag = flag.transform.position + offset2;
        if (knightControll3 != null)
            knightControll3.positionFlag = flag.transform.position + offset3;
    }
    IEnumerator SpawnFirstTime(float time1, float time2, float time3)
    {
        yield return new WaitForSeconds(time1);
        knight1 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
        barrackAnim.SetTrigger("Open");
        SoundTower.instance.OpenGate();
        knight1.name = "Knight1";
        knight1.transform.parent = this.transform;        
        knightControll1 = knight1.GetComponent<KnightController>();

        yield return new WaitForSeconds(time2);
        knight2 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
        barrackAnim.SetTrigger("Open");
        SoundTower.instance.OpenGate();
        knight2.name = "Knight2";
        knight2.transform.parent = this.transform;
        knightControll2 = knight2.GetComponent<KnightController>();

        yield return new WaitForSeconds(time3);
        knight3 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
        barrackAnim.SetTrigger("Open");
        SoundTower.instance.OpenGate();
        knight3.name = "Knight3";
        knight3.transform.parent = this.transform;
        knightControll3 = knight3.GetComponent<KnightController>();
    }
    public void GetinforKnight()
    {
        if (knight1 != null && transform.Find("Knight1"))
        {
            pos1 = knight1.transform.position;
        }
        if (knight2 != null && transform.Find("Knight2"))
        {
            pos2 = knight2.transform.position;
        }
        if (knight3 != null && transform.Find("Knight3"))
        {
            pos3 = knight3.transform.position;
        }
    }
    public void SpawnKnight()
    {
        if (pos1 != Vector3.zero)
        {
            knight1 = Instantiate(knight, pos1, Quaternion.identity) as GameObject;
            knight1.name = "Knight1";
            knight1.transform.parent = this.transform;
            knightControll1 = knight1.GetComponent<KnightController>();
        }
        if (pos2 != Vector3.zero)
        {
            knight2 = Instantiate(knight, pos2, Quaternion.identity) as GameObject;
            knight2.name = "Knight2";
            knight2.transform.parent = this.transform;
            knightControll2 = knight2.GetComponent<KnightController>();
        }
        if (pos3 != Vector3.zero)
        {
            knight3 = Instantiate(knight, pos3, Quaternion.identity) as GameObject;
            knight3.name = "Knight3";
            knight3.transform.parent = this.transform;
            knightControll3 = knight3.GetComponent<KnightController>();
        }
        else
            RespawnKnight();
    }
    public void StartRespawn(int time)
    {
        Invoke("RespawnKnight", time);
    }
    void RespawnKnight()
    {
        if (knight1 == null && !transform.Find("Knight1"))
        {
            knight1 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
            barrackAnim.SetTrigger("Open");
            SoundTower.instance.OpenGate();
            knight1.name = "Knight1";
            knight1.transform.parent = this.transform;
            knightControll1 = knight1.GetComponent<KnightController>();
        }
        else if (knight2 == null && !transform.Find("Knight2"))
        {
            knight2 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
            barrackAnim.SetTrigger("Open");
            SoundTower.instance.OpenGate();
            knight2.name = "Knight2";
            knight2.transform.parent = this.transform;
            knightControll2 = knight2.GetComponent<KnightController>();
        }
      else  if (knight3 == null && !transform.Find("Knight3"))
        {
            knight3 = Instantiate(knight, gate.position, Quaternion.identity) as GameObject;
            barrackAnim.SetTrigger("Open");
            SoundTower.instance.OpenGate();
            knight3.name = "Knight3";
            knight3.transform.parent = this.transform;
            knightControll3 = knight3.GetComponent<KnightController>();
        }

        heal.text = knightControll1.maxHeal.ToString();
        if (knightControll1.armor < 5) { armor.text = "None"; }
        else if (knightControll1.armor >= 5 && knightControll1.armor < 10) { armor.text = "Low"; }
        else { armor.text = "Medium"; }
        dame.text = knightControll1.dame.ToString();
        respawn.text = knightControll1.timeResSpawn.ToString();
    }
	void OnMouseDown()
    {
        SoundTower.instance.Click();
        if (index < 3)
        {
            if (BarrackInter == null)
            {
                GameObject BarrackInterface = Resources.Load("Interface/BarrackInterface" + index) as GameObject;
                BarrackInter = Instantiate(BarrackInterface, transform.position, Quaternion.identity);
                BarrackInter.transform.parent = transform;
                ShowUIInfo();
            }
            else
            {
                canvas.enabled = false;
                canvas.transform.GetChild(1).gameObject.SetActive(false);
                Destroy(BarrackInter, 0.1f);
            }
        }
        else
        {
            if (BarrackInter == null)
            {
                BarrackInter = Instantiate(Resources.Load("Interface/BarrackInterface" + index), transform.position, Quaternion.identity) as GameObject;
                BarrackInter.transform.parent = this.transform;
                ShowUIInfo();
            }
            else
            {
                if (BarrackInter.activeSelf == false)
                {
                    BarrackInter.SetActive(true);
                    ShowUIInfo();
                }
                else
                {
                    BarrackInter.SetActive(false);
                    GameObject.Find("Canvas_Tower").GetComponent<Canvas>().enabled = false;
                    canvas.enabled = false;
                    canvas.transform.GetChild(1).gameObject.SetActive(false);
                }
            }
        }
    }
	private void ShowUIInfo()
    {
        canvas.enabled = true;
        canvas.transform.GetChild(0).gameObject.SetActive(false);
        canvas.transform.GetChild(2).gameObject.SetActive(false);
        canvas.transform.GetChild(3).gameObject.SetActive(false);
        canvas.transform.GetChild(1).gameObject.SetActive(true);
    }
}
