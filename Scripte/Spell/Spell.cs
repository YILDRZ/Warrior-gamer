using UnityEngine;

public class Spell : MonoBehaviour
{
    public float damage=10f;
    public ObjectPool Prefab;
   
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<EnemyHealth>().TakeDamage(damage);
            gameObject.SetActive(false);
        }
    }
   

   
}
