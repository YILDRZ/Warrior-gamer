using System.Reflection.Emit;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Values")]
   public Transform Player;
   float speed=1.5f;
    [Header("Range")]
    float walkpoint=4f;
    float detectRange=7f;
    float attackRange=2f;
    bool Ispatrol;
     Vector2 patrol;

   [Header("Ref")]
   EnemyHit enemyHit;
   Animator anim;
   Rigidbody2D rb;
    void Awake()
    {
        enemyHit=GetComponent<EnemyHit>();
        anim=GetComponent<Animator>();
        rb=GetComponent<Rigidbody2D>();
    } 
    void Update()
    {
        Enemy();
       
    }
    private void Enemy()
    {
        float distance=Vector2.Distance(Player.position,transform.position);
        rb.velocity=new Vector2(0f,0f);
      
        if (distance < detectRange)
        {
           transform.position= Vector2.MoveTowards(transform.position,Player.position,speed*Time.deltaTime);
           anim.SetBool("Walk",true);
           //flip
           if(Player.position.x<transform.position.x && transform.localScale.x > 0)
            {
                transform.localScale=new Vector2(-1,1);
            }
           if(Player.position.x>transform.position.x && transform.localScale.x < 0)
            {
                transform.localScale=new Vector2(1,1);
            }
         

            if (distance < attackRange)
            {
                enemyHit.AttackPlayer();
                anim.SetTrigger("Attack");
                anim.SetBool("Walk",false);
            }
        }
        else
        {
            Patroling();
        }
    }
    private void Patrol()
    {
        float randomX=Random.Range(-walkpoint,walkpoint);
        patrol=new Vector2(transform.position.x+randomX,transform.position.y);
        //flip
        if (patrol.x < transform.position.x && transform.localScale.x>0)
        {
            transform.localScale=new Vector2(-1,1);
        }
        if (patrol.x > transform.position.x &&  transform.localScale.x<0 )
        {
            transform.localScale=new Vector2(1,1);
        }
        Ispatrol=true;

        anim.SetBool("Walk",true);
    }
    private void Patroling()
    {
       if(!Ispatrol)
       Patrol();

        transform.position = Vector2.MoveTowards(transform.position,patrol,speed*Time.deltaTime);
            

        float distance=Vector2.Distance(transform.position,patrol);
        if(distance<0.2f)
        Ispatrol=false;
        
    }
}
