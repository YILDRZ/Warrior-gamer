using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [Header("Values")]
    Animator anim;
   public enum PlayerSate{ıdle,attack,run,jump,attackFromAir}
   PlayerSate currentState;

   [Header("Ref")]
   Player player;
    void Awake()
    {
        player=GetComponent<Player>();
        anim=GetComponentInChildren<Animator>();
    }

    void Update()
    {
       HanldeState();
    }
private void HanldeState()
    {
         if(player.HorizontalI!=0 )
        {
            anim.SetBool("Walk",true);
            currentState=PlayerSate.run;
        }
        //idle
        else
        {
            anim.SetBool("Walk",false);
            currentState=PlayerSate.ıdle;
        }
       

         if (Input.GetMouseButtonDown(0))
        {
            currentState=PlayerSate.attack;
            anim.SetTrigger("Attack");
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentState=PlayerSate.jump;
            anim.SetTrigger("Jump");
            //anim.SetBool("Isground",false);
        }
        if(!player.ısground && Input.GetMouseButtonDown(0))
        {
            currentState=PlayerSate.attackFromAir;
            anim.SetTrigger("AttackFromAir");
        }


    }
    
}
