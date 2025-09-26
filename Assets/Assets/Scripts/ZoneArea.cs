using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZoneArea : MonoBehaviour
{
    private Archer archer = null;
    private Cannon cannon = null;
    private Mage mage = null;
    private Lighting light = null;
    void Start()
    {
        if (transform.parent.GetComponent<Archer>() != null)
        {
            archer = transform.parent.GetComponent<Archer>();
        }
        else if (transform.parent.GetComponent<Cannon>() != null)
        {
            cannon = transform.parent.GetComponent<Cannon>();
        }
        else if(transform.parent.GetComponent<Mage>()!=null)
        {
            mage = transform.parent.GetComponent<Mage>();
        }
        else
        {
            light = transform.parent.GetComponent<Lighting>();
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.tag == "Enemy" && col.GetComponent<EnemyController>()!=null)
        {
            if (archer != null )
            {
                if (col.GetComponent<EnemyController>().currentHeal > 0)
                    archer.AddEnemy(col.gameObject);
                else
                    archer.RemoveEnemy(col.gameObject);
            }
            else if (cannon != null )
            {
                if (col.GetComponent<EnemyController>().currentHeal > 0)
                    cannon.AddEnemy(col.gameObject);
                else
                    cannon.RemoveEnemy(col.gameObject);
            }
            else if(mage!=null )
            {
                if (col.GetComponent<EnemyController>().currentHeal > 0)
                    mage.AddEnemy(col.gameObject);
                else
                    mage.RemoveEnemy(col.gameObject);
            }
            else if(light!=null )
            {
                if (col.GetComponent<EnemyController>().currentHeal > 0)
                    light.AddEnemy(col.gameObject);
                else
                    light.RemoveEnemy(col.gameObject);
            }
        }
        else if (col.gameObject.tag == "Fly")
        {
            if (archer != null)
            {
                archer.AddEnemy(col.gameObject);
            }
            else if (mage != null)
            {
                mage.AddEnemy(col.gameObject);
            }
        }
    }
    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.tag == "Enemy")
        {
            if (archer != null)
            {
                archer.RemoveEnemy(col.gameObject);
            }
            else if (cannon != null)
            {
                cannon.RemoveEnemy(col.gameObject);
            }
            else if(mage!=null)
            {
                mage.RemoveEnemy(col.gameObject);
            }
            else
            {
                light.RemoveEnemy(col.gameObject);
            }
        }
        else if (col.gameObject.tag == "Fly")
        {
            if (archer != null)
            {
                archer.RemoveEnemy(col.gameObject);
            }
            else if (mage != null)
            {
                mage.RemoveEnemy(col.gameObject);
            }
        }
    }
}
