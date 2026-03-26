using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public Slider slider;
    
   [Header("Ref")]
   Animator anim;
   public PlayerStatus playerStatus;
   public Respawn respawn;
    void Awake()
    {
        anim=GetComponent<Animator>();
    }

    void Start()
    {
       slider.maxValue=playerStatus.maxHP;
       slider.value=playerStatus.CurrentHP;
    }
    void Update()
    {
        slider.value=playerStatus.CurrentHP;

        if (playerStatus.CurrentHP <= 0)
        {
           respawn.RespawnPos.SetActive(true);
           respawn.ReSpawn();
           playerStatus.CurrentHP=100f;
           Invoke(nameof(respawn.ResetRespawm),2);
        }
    }

    public void TakeDamage(float damage)
    {
        playerStatus.CurrentHP-=damage;
        anim.SetTrigger("TakeDamage");
        slider.value-=playerStatus.CurrentHP;
        
    }
    public void RestorHP(float heal)
    {
        playerStatus.CurrentHP+=heal;
        if (playerStatus.CurrentHP >= playerStatus.maxHP)
        {
            playerStatus.CurrentHP=playerStatus.maxHP;
        }
    }
}
