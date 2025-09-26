using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Golem : BaseKnight
{   
    private MageGolem mage;
    public bool isGolem;
    private Vector3 posOrigin;

    public override void Start()
    {
        base.Start();
        SoundTower.instance.SoliderSpawn();  
        if (isGolem)
        {
            mage = transform.parent.GetComponent<MageGolem>();
            InvokeRepeating("CheckUpgrade", 0f, 0.5f);
        }
        else if (!isGolem)
        {
            UpgradeSolider();
            Invoke("Die", 15f);
        }
        posOrigin = transform.position;
        InvokeRepeating("UpdateTarget", 0f, 0.2f);

    }
    private void UpgradeSolider()
    {
        if (PlayerPrefs.GetInt("Soliderupgrade1") == 1)
        {
            dame += 1;
            maxHeal = maxHeal + 0.1f * maxHeal;
            currentHeal = maxHeal;
        }
        if (PlayerPrefs.GetInt("Soliderupgrade2") == 1)
        {
            maxHeal = maxHeal + 0.2f * maxHeal;
            currentHeal = maxHeal;
            armor += 1;
        }
        if (PlayerPrefs.GetInt("Soliderupgrade3") == 1)
        {
            maxHeal = maxHeal + 0.3f * maxHeal;
            currentHeal = maxHeal;
            armor += 2;
        }
        if (PlayerPrefs.GetInt("Soliderupgrade4") == 1)
        {
            maxHeal = maxHeal + 0.4f * maxHeal;
            currentHeal = maxHeal;
            armor += 3;
        }
        if (PlayerPrefs.GetInt("Soliderupgrade5") == 1)
        {
            maxHeal = maxHeal + 0.4f * maxHeal;
            currentHeal = maxHeal;
            armor += 3;
            dame += 3;
        }
    }
    private void CheckUpgrade()
    {
        if (mage.levelgolem == 2) { maxHeal = 350; dame = 15; }
        else if (mage.levelgolem == 3) { maxHeal = 400; dame = 20; }
    }
  
}
