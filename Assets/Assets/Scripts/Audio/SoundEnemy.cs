using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundEnemy : MonoBehaviour 
{
    public AudioClip enemyDie;
    public AudioClip enemyHurt;
    public AudioClip soundBird;
    public AudioClip spawnMinion;
    public AudioClip shoot;
    public AudioClip strike;
    public static SoundEnemy instance;
    private AudioSource audioEnemy;
    void Awake()
    {
        if (instance == null)
            instance = this;
    }
    void Start ()
    {
        audioEnemy = GetComponent<AudioSource>();
      
        DontDestroyOnLoad(this.transform);
	}
    public void SpawnSound()
    {
        audioEnemy.PlayOneShot(spawnMinion);
    }
    public void Twitter()
    {
        audioEnemy.PlayOneShot(soundBird);
    }
    public void Hurt()
    {
        audioEnemy.PlayOneShot(enemyHurt);
    }
    public void Die()
    {
        audioEnemy.PlayOneShot(enemyDie);
    }
    public void SetSound(bool boo)
    {
        if (boo == true)
        {          
            audioEnemy.mute = false;
        }
        else
        {    
            audioEnemy.mute = true;
        }
    }
    public void Shoot()
    {
        audioEnemy.PlayOneShot(shoot);
    }
    public void Strike()
    {
        audioEnemy.PlayOneShot(strike);
    }
}
