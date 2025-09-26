using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : BaseEnemy
{
    private float searchvalue = 0.1f;
    private Transform target;
    public bool AllowMove = true;
    public bool FightToDeath { get; set; }

    public GameObject _KnightToFight = null;
    public bool StartAttack;
    public bool isRange;
    private bool isAttacking = false;
    public float radius;
    public GameObject bloodEffect;
    public Transform blood_pos;
    public int coin;
    public override void Start()
    {
        base.Start();
        StartAttack = false;
        FightToDeath = false;         
        FindPath();
        if (isRange)
        {
            InvokeRepeating("FindKnight", 0, 1f);
        }
    }
    public void FindPath()
    {
        for (int i = 0; i < path.transform.childCount; i++)
        {
            if (!paths.Contains(path.transform.GetChild(i).gameObject))
            {
                paths.Add(path.transform.GetChild(i).gameObject);
            }
        }
        foreach (GameObject path in paths)
        {
            offset = new Vector3(Random.Range(0.05f, 0.1f), Random.Range(0.05f, 0.3f), 0);
            Vector3 pathpos = path.transform.position + offset;
            pathsPos.Add(pathpos);
        }
    }
    private void MoveToPath()
    {
        float neareset_path = 100f;
        for (int i = 0; i < pathsPos.Count; i++)
        {
            float distance = Vector2.Distance(transform.position, pathsPos[i]);
            if (distance <= neareset_path)
            {
                neareset_path = distance;
                pointToMove = pathsPos[i];
            }
        }

        if (transform.position != pointToMove)
        {
            CheckFlip(pointToMove);
            transform.position = Vector2.MoveTowards(transform.position, pointToMove, Time.deltaTime * moveSpeed);
            if (transform.position == pathsPos[pathsPos.Count - 1])
            {
                Manager.instance.TakeHeart();
                Destroy(gameObject);
            }
            if (transform.position.y >= pointToMove.y && Mathf.Abs(transform.position.x - pointToMove.x) <= 0.2f && Mathf.Abs(transform.position.y - pointToMove.y) > 0.2f)
                anim.SetInteger("Change", 2);
            else if (transform.position.y < pointToMove.y && Mathf.Abs(transform.position.x - pointToMove.x) <= 0.2f && Mathf.Abs(transform.position.y - pointToMove.y) > 0.2f)
                anim.SetInteger("Change", 1);
            else
                anim.SetInteger("Change", 0);
        }
        else
        {
            pathsPos.Remove(pointToMove);
        }
    }
    void Update()
    {
        if (Manager.isFinishing == true) { anim.enabled = false; return; }

        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 15)), 1, 150);
        sprite.sortingOrder = layer;
        if (isDead) return;
        if (!StartAttack)
        {
            MoveToPath();
        }
        else
        {
            if (_KnightToFight == null)
            {
                StartAttack = false;
                FightToDeath = false;
            }
            else
            {
                if (!isRange && !isAttacking)
                {
                    isAttacking = true;
                    AttackKnight();
                    Invoke("SetAttackingFalse", 1f);
                }
                else if (isRange && !isAttacking)
                {
                    float distance = Vector2.Distance(transform.position, _KnightToFight.transform.position);
                    if (distance > 0.3f && distance <= radius)
                    {
                        isAttacking = true;
                        ShootKnight();
                        Invoke("SetAttackingFalse", 1f);
                    }
                    else if (distance <= 0.3f)
                    {
                        isAttacking = true;
                        AttackKnight();
                        Invoke("SetAttackingFalse", 1f);
                    }
                    else if (_KnightToFight != null)
                    {
                        _KnightToFight = null;
                    }
                }
            }
        }
    }
    private void SetAttackingFalse()
    {
        isAttacking = false;
    }
    private void CheckFlip(Vector3 pos)
    {
        if (transform.position.x <= pos.x)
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
    public void TakeDamePhysic(int _dame)
    {
        int truedame = _dame - armor;
        if (currentHeal > 0)
        {
            SoundEnemy.instance.Hurt();
            currentHeal = currentHeal - truedame;
            if (currentHeal > 0)
                slider.transform.localScale = new Vector3((1 / maxHeal) * currentHeal, transform.localScale.y, transform.localScale.z);
            else
            {
                slider.transform.localScale = new Vector3(0, 1, 1);
                Die();
            }
        }
        else
            Die();
    }
    public void TakeDamageMagic(int _dame)
    {
        int truedame = _dame - resistantMagic;
        if (currentHeal > 0)
        {
            currentHeal = currentHeal - truedame;
            if (currentHeal > 0)
                slider.transform.localScale = new Vector3((1 / maxHeal) * currentHeal, transform.localScale.y, transform.localScale.z);
            else
            {
                slider.transform.localScale = new Vector3(0, 1, 1);
                Die();
            }
        }
        else
            Die();
    }
    private void Die()
    {
        SoundEnemy.instance.Die();
        anim.SetInteger("Change", 6);
        isDead = true;
        Instantiate(bloodEffect, blood_pos.position, Quaternion.identity);
        Manager.money += coin;
        Manager.instance.SetCoin();
        Destroy(gameObject, 1f);
    }
    private void AttackKnight()
    {
        anim.SetInteger("Change", 4);
        Invoke("GiveDame", 0.5f);
        CheckFlip(_KnightToFight.gameObject.transform.position);
    }
    public void GiveDame()
    {
        if (_KnightToFight != null)
        {
            if (_KnightToFight.GetComponent<KnightController>() != null)
            {
                _KnightToFight.GetComponent<KnightController>().TakeDame(dame);
                if (_KnightToFight.GetComponent<KnightController>().currentHeal <= 0)
                {
                    _KnightToFight = null;
                    StartAttack = false;
                }
            }
            else if (_KnightToFight.GetComponent<Golem>() != null)
            {
                _KnightToFight.GetComponent<Golem>().TakeDame(dame);
                if (_KnightToFight.GetComponent<Golem>().currentHeal <= 0)
                {
                    _KnightToFight = null;
                    StartAttack = false;
                }
            }
            else if (_KnightToFight.GetComponent<Hero>() != null)
            {
                _KnightToFight.GetComponent<Hero>().TakeDame(dame);
                if (_KnightToFight.GetComponent<Hero>().currentHeal <= 0)
                {
                    _KnightToFight = null;
                    StartAttack = false;
                }
            }
        }
    }

    private float getminSpeed()
    {
        float aux = 0.1f;
        while (moreSpeed(aux) == true)
        {
            aux = aux + searchvalue;
        }
        return aux;
    }
    private bool moreSpeed(float speed)
    {
        bool aux = false;
        float xTarget = _KnightToFight.transform.position.x;
        float yTarget = _KnightToFight.transform.position.y;
        float xCurrent = transform.position.x;
        float yCurrent = transform.position.y;
        float xDistance = Mathf.Abs(xTarget - xCurrent);
        float yDistance = yTarget - yCurrent;
        float fireAngle = 1.57075f - (float)(Mathf.Atan((Mathf.Pow(speed, 2f) + Mathf.Sqrt(Mathf.Pow(speed, 4f) - 9.8f * (9.8f * Mathf.Pow(xDistance, 2f) + 2f * yDistance * Mathf.Pow(speed, 2f)))) / (9.8f * xDistance)));
        float xSpeed = (float)Mathf.Sin(fireAngle) * speed;
        float ySpeed = (float)Mathf.Cos(fireAngle) * speed;
        if ((xTarget - xCurrent) < 0f) { xSpeed = -xSpeed; }
        if (float.IsNaN(xSpeed) || float.IsNaN(ySpeed)) { aux = true; }
        return aux;
    }
    private void FindKnight()
    {
        GameObject[] Knights = GameObject.FindGameObjectsWithTag("Knight");
        float nearestDistance = 10f;
        foreach (GameObject knight in Knights)
        {
            float distan = Vector3.Distance(transform.position, knight.transform.position);
            if (distan < nearestDistance)
            {
                nearestDistance = distan;
                _KnightToFight = knight;
            }
        }
        if (nearestDistance < radius)
        {
            StartAttack = true;
        }
    }
    private void ShootKnight()
    {
        CheckFlip(_KnightToFight.transform.position);
        anim.SetInteger("Change", 5);
        GameObject arrow = Instantiate(Resources.Load("Archer/Arrow"), transform.position, Quaternion.identity) as GameObject;
        Parabol _arrow = arrow.GetComponent<Parabol>();
        _arrow.target = _KnightToFight;
        _arrow.Dame = dame;
        if (_KnightToFight != null)
        {
            _arrow.maxLaunch = getminSpeed();
        }
        if (_KnightToFight == null)
            Destroy(arrow);
    }
}
