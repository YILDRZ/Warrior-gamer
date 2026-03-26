using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Market : MonoBehaviour
{
    public Button HealButton;
    public Button BoostButton;
    public TextMeshProUGUI CoinInfo;
    [Header("Ref")]
   public PlayerStatus playerStatus;
   public Inventroy ınventroy;
    public HitDamage hitDamage;
    public Health health;
   

    void Awake()
    {
        
         BoostButton.onClick.AddListener(() =>
        {
           PowerBoost();
        });

         HealButton.onClick.AddListener(() =>
        {
           HealBoost();
        });
    }
    void Update()
    {
        //CoinInfo.text=$"Coin: {playerStatus.TotalCoin.ToString()}";
        CoinInfo.text=$"Coin: {ınventroy.items[Inventroy.Item.coin].ToString()}";
    }
    private void PowerBoost()
    {
        if (playerStatus.TotalCoin >= 1)
        {
            ınventroy.AddItem(Inventroy.Item.boost,1);
            if(playerStatus!=null)
            {
              playerStatus.TotalCoin-=1;
            }
        }
        /*if (ınventroy.UseItem(Inventroy.Item.coin))
        {
            ınventroy.AddItem(Inventroy.Item.boost,1);
        }*/
       

    }
    private void HealBoost()
    {
        if (playerStatus.TotalCoin >= 1)
        {
             ınventroy.AddItem(Inventroy.Item.postion,1);
            if(playerStatus!=null)
            {
             playerStatus.TotalCoin-=1;
            }

        }
        /* if (ınventroy.UseItem(Inventroy.Item.coin))
        {
            ınventroy.AddItem(Inventroy.Item.postion,1);
        }*/
        
    }
}
