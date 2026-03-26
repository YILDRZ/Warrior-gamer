using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float delay;
    bool canspaw;
    void Start() 
    {
      canspaw=true;
    }
    void Update()
    {
        if(canspaw)
        {
           canspaw=false;
           StartCoroutine(Spawn(enemyPrefab,delay));
        }
    }
    IEnumerator Spawn(GameObject prefab,float delay)
    {
        yield return new WaitForSeconds(delay);
        Instantiate(prefab,transform.position,transform.rotation);
        canspaw=true;
    }
   
   
}
