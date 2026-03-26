using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Values")]
    Rigidbody2D rb;
   public Vector2 moveDir;
   [Header("Movement")]
   public float HorizontalI;
    public float moveSpeed;
  public bool leftside;
   [Header("Jump")]
   public float jumpForce;
   public LayerMask ground;
   public KeyCode JumpKey=KeyCode.Space;
   public float delay;
   public bool canjump;
  public bool ısground;
[Header("Ref")]
   Inventroy ınventroy;
   public PlayerStatus playerStatus;
  
  public static Player Instance;

    void Awake()
    {
        rb=GetComponent<Rigidbody2D>();
        ınventroy=GetComponent<Inventroy>();
    }
    void Start()
    {
         leftside=true;
        canjump=true;
    }
    void Update()
    {
        ısground=Physics2D.Raycast(transform.position,Vector2.down,1.53125f,ground);
        Inputs();
    }
    void FixedUpdate()
    {
        Movement();
    }
    private void Inputs()
    {
        HorizontalI=Input.GetAxis("Horizontal");

        if(Input.GetKeyDown(JumpKey) && ısground && canjump)
        {
            canjump=false;
            Jump();
            StartCoroutine(JumpReset(delay));
        }
        //iksir
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
           if(ınventroy!=null)
           {
            if (ınventroy.UseItem(Inventroy.Item.postion))
            {
               playerStatus.CurrentHP+=10;
                Debug.Log("iksir kullanıldı");
            }
            else
            {
                Debug.Log("iksir yok");
            }
           }
           else
            {
                  Debug.Log("ınventory yok");
            }
        }
         if (Input.GetKeyDown(KeyCode.Alpha2))
        {
           if(ınventroy!=null)
           {
            if ( ınventroy.UseItem(Inventroy.Item.boost))
            {
               playerStatus.damage+=5f;
                Debug.Log("iksir kullanıldı");
            }
            else
            {
                Debug.Log("iksir yok");
            }
           }
           else
            {
                  Debug.Log("ınventory yok");
            }
        }
        
    }
    private void Movement()
    {
        rb.velocity=new Vector2(HorizontalI*moveSpeed,rb.velocity.y);

        //player flip
       if(HorizontalI<0 && leftside)
       PlayerFlip();
       
       if(HorizontalI>0 && !leftside)
        PlayerFlip();
    }
   private void PlayerFlip()
    {
        leftside=!leftside;
        Vector3 Scale=transform.localScale;
        Scale.x*=-1f;
        transform.localScale=Scale;
    }
    private void Jump()
    {
       rb.velocity=new Vector2(rb.velocity.x,rb.velocity.y);
       rb.AddForce(transform.up*jumpForce,ForceMode2D.Impulse);

    }
    IEnumerator JumpReset(float delay)
    {
        yield return new WaitForSeconds(delay);
        canjump=true;
    }
}
