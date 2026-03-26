using UnityEngine;
using UnityEngine.AI;

public class NavmeshAI : MonoBehaviour
{
    [Header("Values")]
    //Transform Player;
   NavMeshAgent Agent;
   float speed=1.5f;
    [Header("Range")]
    float detectRange=7f;
    float attackRange=2f;
   
   [Header("Ref")]
   EnemyHit enemyHit;
   Animator anim;
  Player player;
    void Awake()
    {
         Agent=GetComponent<NavMeshAgent>();
        anim=GetComponent<Animator>();
        enemyHit=GetComponent<EnemyHit>();
        player=FindAnyObjectByType<Player>();
        
    }
    void Start()
    {
        Agent.updateRotation=false;
        Agent.updateUpAxis=false;
    }
    void Update()
    {
        Enemy();
    }
    private void Enemy()
    {
        float distance=Vector2.Distance(player.transform.position,transform.position);
       
      
        if (distance < detectRange)
        {
          Agent.SetDestination(player.transform.position);
           anim.SetBool("Walk",true);
           //flip
           if(player.transform.position.x<transform.position.x && transform.localScale.x > 0)
            {
                transform.localScale=new Vector2(-1,1);
            }
           if(player.transform.position.x>transform.position.x && transform.localScale.x < 0)
            {
                transform.localScale=new Vector2(1,1);
            }
         

            if (distance < attackRange)
            {
                Agent.ResetPath();
                enemyHit.AttackPlayer();
                anim.SetTrigger("Attack");
                anim.SetBool("Walk",false);
            }
        }
        else
        {
            Agent.ResetPath();
        }
    }
   
}
