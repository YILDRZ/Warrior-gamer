using UnityEngine;

public class DropItem : MonoBehaviour
{
    public EnemyHealth enemyHealth;
    public GameObject Prefab;
    void OnEnable()
    {
        if(enemyHealth!=null)
        enemyHealth.die+=DropCoin;
    }
    void OnDisable()
    {
        if(enemyHealth!=null)
        enemyHealth.die-=DropCoin;
    }
    private void DropCoin()
    {
            Instantiate(Prefab,transform.position,transform.rotation);
    }
}
