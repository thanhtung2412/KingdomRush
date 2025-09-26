using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnLevel : MonoBehaviour {

    public static int level;
    public Transform[] posHero;
    public GameObject[] heroPref;
    public static SpawnLevel instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
	void Start ()
    {
        InstanceLevel();
        InstanceHero(0);
    }	
    private void InstanceLevel()
    {
      Instantiate(Resources.Load("Level/Level" + level));       
    }
    public void InstanceHero(int time)
    {
        StartCoroutine(ChooseHero(time));
    }

    IEnumerator ChooseHero(int time)
    {
        yield return new WaitForSeconds(time);
        for (int i = 1; i <= heroPref.Length; i++)
        {
            if (PlayerPrefs.GetInt("Hero" + i) == 1)
            {
                SpawnHero(i);
                break;
            }
        }
    }
    private void SpawnHero(int number)
    {
        Instantiate(heroPref[number - 1], posHero[level - 1].position, Quaternion.identity);
    }
}
