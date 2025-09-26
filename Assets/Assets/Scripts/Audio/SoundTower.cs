using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundTower : MonoBehaviour
{
    [Header("Mage Tower")]
    public AudioClip[] mage;
    public AudioClip ball;
     public AudioClip laze;
    [Header("Cannon Tower")]
    public AudioClip[] Cannon;
    public AudioClip shoot;
    public AudioClip bum;
    public AudioClip lighting;
    [Header("Archer Tower")]
    public AudioClip[] archer;
    public AudioClip[] arrow;
    [Header("Barrack Tower")]
    public AudioClip[] barrack;
    public AudioClip[] attack ;
    public AudioClip opengate;
    [Header("Solider")]
    public AudioClip[] soliders;
    public AudioClip sell;
    public AudioClip upgrade;
    public AudioClip click;

    public AudioClip build;
    private int a=0, b=0, c=0, m=0,s=0;

    public static SoundTower instance;
    private  AudioSource audioTower;
    public static bool state=true;
    void Awake()
    {
        if (instance == null)
            instance = this;
    }
	void Start ()
    {
        DontDestroyOnLoad(this.gameObject);
        audioTower = GetComponent<AudioSource>();
        if (state == true)
        {
            audioTower.mute = false;
        }
        else
        {
            audioTower.mute = true;
        }
	}

    public void MageTower()
    {
        audioTower.PlayOneShot(mage[m]);
        m++;
        if(m>= mage.Length)
        {
            m = 0;
        }
    }
    public void ArcherTower()
    {
        audioTower.PlayOneShot(archer[a]);
        a++;
        if (a >= archer.Length)
        {
            a = 0;
        }
    }
    public void BarrackTower()
    {
        audioTower.PlayOneShot(barrack[b]);
        b++;
        if (b >= barrack.Length)
        {
            b = 0;
        }
    }
    public void CannonTower()
    {
        audioTower.PlayOneShot(Cannon[c]);
        c++;
        if (c >= Cannon.Length)
        {
            c = 0;
        }
    }
    public void SoliderSpawn()
    {
        audioTower.PlayOneShot(soliders[s]);
        s++;
        if (s >= soliders.Length)
        {
            s = 0;
        }
    }
    public void KnightFight()
    {
        audioTower.PlayOneShot(attack[Random.Range(0,attack.Length)]);
    }
    public void ShootArrow()
    {
        audioTower.PlayOneShot(arrow[Random.Range(0, arrow.Length)]);
    }
    public void Cannon_Fire()
    {
        audioTower.PlayOneShot(shoot);
    }
    public void CannonExplosion()
    {
        audioTower.PlayOneShot(bum);
    }
    public void Light()
    {
        audioTower.PlayOneShot(lighting);
    }
    public void OpenGate()
    {
        audioTower.PlayOneShot(opengate);
    }
    public void Sell()
    {
        audioTower.PlayOneShot(sell);
    }
    public void Upgrade()
    {
        audioTower.PlayOneShot(upgrade);
    }
    public void MageBall()
    {
        audioTower.PlayOneShot(ball);
    }
    public void MageLaze()
    {
        audioTower.PlayOneShot(laze);
    }
    public void Build()
    {
        audioTower.PlayOneShot(build);
    }
    public void Click()
    {
        audioTower.PlayOneShot(click);
    }
    public void SetSound(bool boo)
    {
        if (boo == true)
        {
            audioTower.mute = false;
            state = true;
        }
        else
        {
            audioTower.mute = true;
            state = false;
        }
    }
}
