using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    float maxHP=100f;
   public float currentHP;
   public event Action die;
   [Header("Ref")]
   Animator anim;
    void Awake()
    {
        anim=GetComponent<Animator>();
    }

    void Start()
    {
        currentHP=maxHP;
    }
    
    public void TakeDamage(float damage)
    {
        currentHP-=damage;
        anim.SetTrigger("TakeDamage");
        if (currentHP <= 0)
        {
            Die();
        }
    }
    private void Die()
    {
        die?.Invoke();
         Destroy(gameObject);
    }
}
