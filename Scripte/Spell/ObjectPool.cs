using System.Collections.Generic;
using System.Collections;
using UnityEngine;


public class ObjectPool : MonoBehaviour
{
    public GameObject prefab;
    Queue<GameObject> pool=new Queue<GameObject>();
    int poolsize=5;
    public Transform SpellPos;
    public float SpellForce=10f;
    
    
    void Start()
    {
        for(int i = 0; i < poolsize; i++)
        {
            GameObject spell=Instantiate(prefab,Vector2.zero,Quaternion.identity);
            pool.Enqueue(spell);
            spell.SetActive(false);
        }
    }
    void Update()
    {
        
        if (Input.GetMouseButtonDown(1))
        {
            GameObject spell=GetSpell();
            if(spell!=null)
            {
                spell.transform.position = SpellPos.position;
                spell.transform.rotation = SpellPos.rotation;

                Rigidbody2D rb=spell.GetComponent<Rigidbody2D>();
                float dir=transform.localScale.x;
                rb.velocity=Vector2.right*dir*SpellForce;
                StartCoroutine(ResetPool(spell,2f));
            }
        }
    }
    public GameObject GetSpell()
    {
        if (pool.Count > 0)
        {
            GameObject spell=pool.Dequeue();
            spell.transform.position = SpellPos.position;
            spell.transform.rotation = SpellPos.rotation;
            spell.SetActive(true);

            return spell;
        }
        return null;
    }
    public void ResetSpell(GameObject spell)
    {
         pool.Enqueue(spell);
        spell.SetActive(false);
    }
    IEnumerator ResetPool(GameObject spell,float delay)
    {
          yield return new WaitForSeconds(delay);
           ResetSpell(spell);
    }
   
}
