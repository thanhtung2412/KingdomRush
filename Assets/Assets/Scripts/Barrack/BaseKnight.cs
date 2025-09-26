using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseKnight : MonoBehaviour
{
    public int dame;
    public int armor;
    public float moveSpeed;
    public float maxHeal;
    public float currentHeal;
    public int timeResSpawn;
    public float coolDown;
    public float radius;
    public GameObject target = null;
    public Transform slider;
    public Animator anim;
    public bool isDead = false; 
    public bool mustReturn = false;
    public bool allowMove = true;
    public bool isAttacking = false;
    public Vector3 positionFlag;
    public List<GameObject> listEnemy = new List<GameObject>();
    public EnemyController targetEnemy = null;
    public EnemyController enemyCode;
    protected SpriteRenderer sprite;
    public InfoKnight infoKnight;
    public virtual void Start()
    {
        SetInfoKnight();
        slider = transform.Find("HealBar").transform.Find("slider");
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        currentHeal = maxHeal;
    }
    public void Update()
    {
        if (Manager.isFinishing == true) return;
        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 20)), 1, 150);
        sprite.sortingOrder = layer;
        if (isDead) return;
        if (target == null)
        {
            if (gameObject.transform.position == positionFlag)
            {
                if (!isAttacking)
                {
                    anim.SetInteger("Change", 0);
                }
                allowMove = true;
            }
        }
        else
        {
            if (gameObject.transform.position == positionFlag)
            {
                allowMove = true;
            }
            if (Vector2.Distance(transform.position, target.transform.position) > 1f)
            {
                target = null;
                return;
            }
            CheckFlipWith(target);
            if (Vector2.Distance(transform.position, target.transform.position) > 1f) return;
            if (transform.localScale.x == 1)
            {
                if (transform.position != target.transform.position + new Vector3(-0.2f, 0, 0) && allowMove)
                {
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position + new Vector3(-0.2f, 0, 0), Time.deltaTime * moveSpeed);
                    anim.SetInteger("Change", 1);
                    if (Mathf.Abs(transform.position.x - target.transform.position.x) <= 0.3f && Mathf.Abs(transform.position.y - target.transform.position.y) <= 0.2f)
                    {
                        AttackEnemy();
                    }
                }
                else
                {
                    AttackEnemy();
                }
            }
            else if (transform.localScale.x == -1)
            {
                if (transform.position != target.transform.position + new Vector3(0.2f, 0, 0) && allowMove)
                {
                    transform.position = Vector2.MoveTowards(transform.position, target.transform.position + new Vector3(0.2f, 0, 0), Time.deltaTime * moveSpeed);
                    anim.SetInteger("Change", 1);
                    if (Mathf.Abs(transform.position.x - target.transform.position.x) <= 0.3f && Mathf.Abs(transform.position.y - target.transform.position.y) <= 0.2f)
                    {
                        AttackEnemy();
                    }
                }
                else
                {
                    AttackEnemy();
                }
            }
        }
    }
    private void SetInfoKnight()
    {
        dame = infoKnight.dame;
        armor = infoKnight.armor;
        moveSpeed = infoKnight.moveSpeed;
        maxHeal = infoKnight.maxHeal;   
        timeResSpawn = infoKnight.timeResSpawn;
        coolDown = infoKnight.coolDown;
    }
    public void CheckFlipWith(GameObject enemy)
    {
        if (transform.position.x <= enemy.transform.position.x)
        {
            if (transform.localScale.x == -1)
            {
                transform.localScale = new Vector3(1, 1, 1);
                slider.parent.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
            }
        }
        else
        {
            if (transform.localScale.x == 1)
            {
                transform.localScale = new Vector3(-1, 1, 1);
                slider.parent.transform.localScale = new Vector3(-0.3f, 0.3f, 1f);
            }
        }
    }
    public void GiveDame()
    {
        if (targetEnemy == null) return;
        targetEnemy.TakeDamePhysic(dame);
        if (targetEnemy.currentHeal <= 0)
        {
            target = null;
            targetEnemy = null;
        }
    }
    public void UpdateTarget()
    {
        if (Manager.isFinishing == true) return;
        if (target == null) mustReturn = false;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy.GetComponent<EnemyController>() != null)
            {
                enemyCode = enemy.GetComponent<EnemyController>();
            }
            if (enemy == null) return;
            float range = Vector2.Distance(transform.position, enemy.transform.position);
            if (range <= radius && enemyCode.currentHeal > 0)
            {
                if (!listEnemy.Contains(enemy) && enemy != null) { listEnemy.Add(enemy); }

            }
            else
                listEnemy.Remove(enemy);
        }
        RemoveNull();

        foreach (GameObject enemy in listEnemy)
        {
            if (enemy == null) return;
            if (enemy.GetComponent<EnemyController>()._KnightToFight == gameObject)
            {
                SetTarget(enemy);
                mustReturn = true;
                return;
            }
        }
        if (mustReturn == true) return;

        if (listEnemy.Count == 1)
        {
            isAttacking = false;
            if (listEnemy[0] == null) return;
            SetTarget(listEnemy[0]);
            if (CheckEnemyToFight4Ever(this, listEnemy[0]))
            {
                mustReturn = true;
            }
            else if (!CheckEnemyToFight4Ever(this, listEnemy[0]) && listEnemy[0].GetComponent<EnemyController>()._KnightToFight == null)
            {
                isAttacking = false;
                listEnemy[0].GetComponent<EnemyController>()._KnightToFight = this.gameObject;
            }
        }
        if (mustReturn == true) return;
        else if (listEnemy.Count == 2)
        {
            if (listEnemy[0] == null || listEnemy[1] == null) return;
            isAttacking = false;
            RemoveNull();
            for (int i = 0; i <= 1; i++)
            {

                if (CheckEnemyToFight4Ever(this, listEnemy[i]) == true)
                {
                    SetTarget(listEnemy[i]);
                    mustReturn = true;
                    break;
                }
                else if (!CheckEnemyToFight4Ever(this, listEnemy[i]) && listEnemy[i].GetComponent<EnemyController>()._KnightToFight == null)
                {
                    if (mustReturn == true) return;
                    listEnemy[i].GetComponent<EnemyController>()._KnightToFight = this.gameObject;
                    SetTarget(listEnemy[i]);
                    mustReturn = true;
                    break;
                }

            }
            if (!CheckEnemyToFight4Ever(this, listEnemy[0]) && !CheckEnemyToFight4Ever(this, listEnemy[1]) && target == null)
            {
                SetTarget(listEnemy[1]);
                mustReturn = true;
            }
        }
        else if (listEnemy.Count >= 3)
        {
            RemoveNull();
            isAttacking = false;
            if (listEnemy[0] == null || listEnemy[1] == null || listEnemy[2] == null) return;
            foreach (GameObject enemy in listEnemy)
            {
                if (CheckEnemyToFight4Ever(this, enemy))
                {
                    SetTarget(enemy);
                    mustReturn = true;
                    break;
                }
            }
            if (mustReturn == true) return;
            foreach (GameObject enemy in listEnemy)
            {
                if (!CheckEnemyToFight4Ever(this, enemy) && enemy.GetComponent<EnemyController>()._KnightToFight == null)
                {
                    if (mustReturn == true) return;
                    enemy.GetComponent<EnemyController>()._KnightToFight = this.gameObject;
                    SetTarget(enemy);
                    mustReturn = true;
                    break;
                }
            }
            if (!CheckEnemyToFight4Ever(this, listEnemy[0]) && !CheckEnemyToFight4Ever(this, listEnemy[1]) && !CheckEnemyToFight4Ever(this, listEnemy[2]) && target == null)
            {
                SetTarget(listEnemy[Random.Range(0, 3)]);
                mustReturn = true;
            }
        }
    }
    private bool CheckEnemyToFight4Ever(BaseKnight knight, GameObject enemy)
    {
        GameObject KnightToFight = enemy.GetComponent<EnemyController>()._KnightToFight;
        if (KnightToFight == knight.gameObject)
        {
            return true;
        }
        else
            return false;
    }

    private void SetTarget(GameObject enemy)
    {
        target = enemy;
        targetEnemy = target.GetComponent<EnemyController>();
    }
    private void RemoveNull()
    {
        for (int i = 0; i < listEnemy.Count; i++)
        {
            if (listEnemy[i] == null)
                listEnemy.Remove(listEnemy[i]);
        }
    }
    public void AttackEnemy()
    {
        if (isAttacking == false)
        {
            isAttacking = true;
            SoundTower.instance.KnightFight();

            if (target.GetComponent<EnemyController>().StartAttack == false)
            {
                target.GetComponent<EnemyController>().StartAttack = true;
            }
            anim.SetInteger("Change", 2);
            Invoke("SetISAttackingFalse", 1f);
        }
    }
    private void SetISAttackingFalse()
    {
        isAttacking = false;
        anim.SetInteger("Change", 0);
    }
    public void TakeDame(int dame)
    {
        if (currentHeal > 0)
        {
            int trueDame = dame - armor;
            currentHeal -= trueDame;
            if (currentHeal > 0)
                slider.transform.localScale = new Vector3((1 / maxHeal) * currentHeal, transform.localScale.y, transform.localScale.z);
            else
                Die();
        }
        else
            Die();
    }
    public virtual void Die()
    {
        isDead = true;  
        anim.SetInteger("Change", 3);
        Destroy(gameObject, 1f);
    }
}
