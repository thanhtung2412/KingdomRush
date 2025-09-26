using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyController : BaseEnemy
{
    public override void Start()
    {
        base.Start();
        FindPath();
    }
    private void FindPath()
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
            float distance = Vector3.Distance(transform.position, pathsPos[i]);
            if (distance <= neareset_path)
            {
                neareset_path = distance;
                pointToMove = pathsPos[i];
            }
        }
        if (transform.position != pointToMove)
        {
            CheckFlipWith(pointToMove);
            transform.position = Vector3.MoveTowards(transform.position, pointToMove, Time.deltaTime * moveSpeed);
            if (transform.position == pathsPos[pathsPos.Count - 1])
            {
                Manager.instance.TakeHeart();
                Destroy(gameObject);
            }
            if (transform.position.y >= pointToMove.y && Mathf.Abs(transform.position.x - pointToMove.x) <= 0.2f)
                anim.SetInteger("Change", 2);
            else if (transform.position.y < pointToMove.y && Mathf.Abs(transform.position.x - pointToMove.x) <= 0.2f)
                anim.SetInteger("Change", 1);
            else
                anim.SetInteger("Change", 0);
        }
        else
        {
            pathsPos.Remove(pointToMove);
        }
    }
    private void CheckFlipWith(Vector3 target)
    {
        if (transform.position.x <= target.x)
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
            currentHeal = currentHeal - truedame;
            if (currentHeal > 0)
                slider.transform.localScale = new Vector3((1 / maxHeal) * currentHeal, transform.localScale.y, transform.localScale.z);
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
            {
                slider.transform.localScale = new Vector3((1 / maxHeal) * currentHeal, transform.localScale.y, transform.localScale.z);
            }
            else
            {
                slider.transform.localScale = new Vector3(0, 1, 1);
                Die();
            }
        }
        else
        {
            Die();
        }
    }
    private void Die()
    {
        SoundEnemy.instance.Die();
        anim.SetInteger("Change", 3);
        isDead = true;
        Destroy(gameObject, 1f);
    }
    void Update()
    {
        if (Manager.isFinishing == true) 
        { 
            anim.enabled = false; 
            return; 
        }
        int layer = Mathf.Clamp(Mathf.Abs(50 - Mathf.RoundToInt((transform.position.y - 1) * 15)), 1, 150);
        sprite.sortingOrder = layer;
        if (isDead) 
        { 
            return;
        }
        MoveToPath();
    }
}
