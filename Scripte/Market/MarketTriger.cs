
using UnityEngine;
using UnityEngine.UI;

public class MarketTriger : MonoBehaviour
{
    public GameObject MarketUı;
    void Start()
    {
      MarketUı.SetActive(false);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Market"))
        {
             MarketUı.SetActive(true);
        }
      
    }
    void OnTriggerExit2D(Collider2D collision)
    {
         if (collision.CompareTag("Market"))
        {
             MarketUı.SetActive(false);
        }
    }
}
