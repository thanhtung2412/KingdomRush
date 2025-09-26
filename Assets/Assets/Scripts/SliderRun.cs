using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SliderRun : MonoBehaviour
{
    public float speed;
    [SerializeField] GameObject parent;
    private float fillAmount;
    private new string name = null;

    void Start()
    {     
        fillAmount = 0;
        if (parent.GetComponent<SpriteRenderer>().sprite.name == "BarrackBuild")
        {
            name = "Barrack";
        }
        else if (parent.GetComponent<SpriteRenderer>().sprite.name == "ArcherBuild")
        {
            name = "Archer";
        }
        else if (parent.GetComponent<SpriteRenderer>().sprite.name == "CannonBuild")
        {
            name = "Cannon";
        }
        else if (parent.GetComponent<SpriteRenderer>().sprite.name == "MageBuild")
        {       
            name = "Mage";
        }
        transform.parent.transform.parent.transform.parent.GetChild(0).gameObject.SetActive(false);
    }

    void Update()
    {
        if (fillAmount >= 1f)
        {
            fillAmount = 1f;
            Manager.instance.ShowTower(name, parent.transform.position, parent.transform.parent.gameObject);
            Destroy(parent);
        }
        else
        {
            fillAmount += Time.deltaTime * speed;
            transform.localScale = new Vector3(fillAmount, 1, 1);
        }
    }

}
