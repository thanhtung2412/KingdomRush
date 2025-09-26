using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PoisonEffect : MonoBehaviour
{
    public int Dame;
    public Color _color;
    void Start()
    {
        StartCoroutine(PoisonDame());
        transform.parent.GetComponent<SpriteRenderer>().color = _color;
    }
    IEnumerator PoisonDame()
    {
        yield return new WaitForSeconds(1f);
        GiveDame();
        yield return new WaitForSeconds(1f);
        GiveDame();
        yield return new WaitForSeconds(1f);
        GiveDame();
        transform.parent.GetComponent<SpriteRenderer>().color = Color.white;
        Destroy(gameObject);
    }
    private void GiveDame()
    {
        if (transform.parent.GetComponent<EnemyController>() != null)
        {
            transform.parent.GetComponent<EnemyController>().TakeDamePhysic(Dame / 3);
        }
        else if (transform.parent.GetComponent<FlyController>() != null)
        {
            transform.parent.GetComponent<FlyController>().TakeDamePhysic(Dame / 3);
        }
    }
}
