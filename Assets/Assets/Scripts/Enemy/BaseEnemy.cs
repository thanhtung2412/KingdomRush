using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseEnemy : MonoBehaviour
{
    public float maxHeal;
    public float currentHeal;
    public int dame;
    public float moveSpeed;
    public int armor;
    public int resistantMagic;
    protected Transform slider;
    protected Animator anim;
    public bool isDead = false;
    public GameObject path;
    protected List<GameObject> paths = new List<GameObject>();
    protected List<Vector3> pathsPos = new List<Vector3>();
    protected Vector3 offset;
    protected Vector3 pointToMove;
    protected SpriteRenderer sprite;
    public InfoEnemy infoEnemy;

    public virtual void Start()
    {
        SetInfoEnemy();
        currentHeal = maxHeal;
        slider = transform.Find("HealBar").transform.Find("slider").transform;
        sprite = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        anim.SetInteger("Change", 0);
    }
    private void SetInfoEnemy()
    {
        if (infoEnemy == null) return;
        maxHeal = infoEnemy.maxHeal;
        dame = infoEnemy.dame;
        moveSpeed = infoEnemy.moveSpeed;
        armor = infoEnemy.armor;
        resistantMagic = infoEnemy.resistantMagic;
    }
}
