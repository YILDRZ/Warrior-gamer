using UnityEngine;
using System.Collections;

public class EnemyHit : MonoBehaviour
{
     [Header("values")]
    public Transform hitPos;
    public LayerMask playerLayer;
    public float radius;
    float damage=10f;
    bool attack;
    float delayTimer=2.5f;
    
    public void AttackPlayer()
    {
         if(attack)
        {
             attack=false;
             Attack();
             StartCoroutine(ResetAttack(delayTimer));
        }
    }
    IEnumerator ResetAttack(float delay)
    {
        yield return new WaitForSeconds(delay);
        attack=true;
    }
    void Start()
    {
        attack=true;
    }
    public void Attack()
    {
        Collider2D[] attackEnemy=Physics2D.OverlapCircleAll(hitPos.position,radius,playerLayer);
        for(int i = 0; i < attackEnemy.Length; i++)
        {
           Health health= attackEnemy[i].GetComponent<Health>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
            else
            {
                  Debug.Log("Health scripti yok!");
            }
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color=Color.red;
        Gizmos.DrawSphere(hitPos.position,radius);
    }
}
