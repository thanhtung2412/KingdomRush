using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightController : BaseKnight
{   
    private Barrack barrack;

    public override void Start()
    {
        base.Start();
        InvokeRepeating("UpdateTarget", 0f, 0.2f);      
        barrack = transform.parent.gameObject.GetComponent<Barrack>();
        UpgradeProperty();
    }
    private void UpgradeProperty()
    {
        if (PlayerPrefs.GetInt("Barrackupgrade1") == 1)
        {
            maxHeal = maxHeal + (maxHeal / 10);
            currentHeal = maxHeal;
        }
        if (PlayerPrefs.GetInt("Barrackupgrade2") == 1)
        {
            armor = armor + 1;
        }
        if (PlayerPrefs.GetInt("Barrackupgrade3") == 1)
        {
            timeResSpawn = timeResSpawn - 2;
        }

        if (PlayerPrefs.GetInt("Barrackupgrade4") == 1)
        {
            maxHeal = maxHeal + 0.2f * maxHeal;
            currentHeal = maxHeal;
        }
        if (PlayerPrefs.GetInt("Barrackupgrade5") == 1)
        {
            dame += 2;
        }

    }
  
    public override void Die()
    {
        base.Die();
        barrack.StartRespawn(timeResSpawn);
    }
}
