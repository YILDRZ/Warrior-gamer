using System.Collections;
using UnityEngine;

public class HitDamage : MonoBehaviour
{
    [Header("values")]
    public Transform hitPos;
    public Transform AttackAir;
    public LayerMask enemyLayer;
    public float radius;
    public float airRadius;
    public float KnockBackForce=50;
    bool attack;
    float delayTimer=1f;
    [Header("Ref")]
    public PlayerStatus playerStatus;
    Player player;
    void Awake()
    {
        player=GetComponent<Player>();
    }
    void Start()
    {
        attack=true;
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0)&& attack)
        {
             attack=false;
             Attack();
             StartCoroutine(ResetAttack(delayTimer));
        }
        //attack from air
        if(!player.ısground && Input.GetMouseButtonDown(0))
        {
           Rigidbody2D rb= player.GetComponent<Rigidbody2D>();
           rb.AddForce(Vector2.down*3f,ForceMode2D.Impulse);
           AttackFromAir();
        }
    }
    IEnumerator ResetAttack(float delay)
    {
        yield return new WaitForSeconds(delay);
        attack=true;
    }
   
    private void Attack()
    {
        Collider2D[] attackEnemy=Physics2D.OverlapCircleAll(hitPos.position,radius,enemyLayer);
        for(int i = 0; i < attackEnemy.Length; i++)
        {
           EnemyHealth health= attackEnemy[i].GetComponent<EnemyHealth>();
          EnemyKnockBack knock=attackEnemy[i].GetComponent<EnemyKnockBack>();

            if (health != null)
            {
                health.TakeDamage(playerStatus.damage);
            }
          if(knock!=null)
            {
                knock.KnockBack(transform,KnockBackForce);
            }
        }
    }
     private void AttackFromAir()
    {
        Collider2D[] attackEnemy=Physics2D.OverlapCircleAll(AttackAir.position,airRadius,enemyLayer);
        for(int i = 0; i < attackEnemy.Length; i++)
        {
           EnemyHealth health= attackEnemy[i].GetComponent<EnemyHealth>();
          EnemyKnockBack knock=attackEnemy[i].GetComponent<EnemyKnockBack>();

            if (health != null)
            {
                health.TakeDamage(playerStatus.damage);
            }
          if(knock!=null)
            {
                knock.KnockBack(transform,KnockBackForce);
            }
        }
    }
    void OnDrawGizmos()
    {
        Gizmos.color=Color.red;
        Gizmos.DrawSphere(hitPos.position,radius);
    }
}
