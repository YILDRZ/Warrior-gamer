using UnityEngine;
using UnityEngine.AI;

public class EnemyKnockBack : MonoBehaviour
{
    Rigidbody2D rb;
    bool ısknock;
    NavMeshAgent agent;
    void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
        agent=GetComponent<NavMeshAgent>();

    }
    public void KnockBack(Transform playerTrans,float KnockBackForce)
    {
        if(ısknock) return;
        
        ısknock=true;
        agent.enabled=false;

        Vector2 dir=(transform.position-playerTrans.position).normalized;
        rb.velocity=Vector2.zero;

        rb.AddForce(dir*KnockBackForce,ForceMode2D.Impulse);
        
        
        Invoke(nameof(ResetKnock),0.25f);
    }
    private void ResetKnock()
    {
        rb.velocity=Vector2.zero;
        ısknock=false;
        agent.enabled=true;
    }
}
