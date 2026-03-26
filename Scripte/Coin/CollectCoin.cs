using UnityEngine;

public class CollectCoin : MonoBehaviour
{
  //public PlayerStatus playerStatus;
  Inventroy ınventroy;
    void Awake()
    {
        ınventroy=GetComponent<Inventroy>();
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            //playerStatus.TotalCoin++;
            ınventroy.AddItem(Inventroy.Item.coin,1);
            
            Destroy(collision.gameObject);
           
        }
    }
}
