using UnityEngine;

public class Respawn : MonoBehaviour
{
    public GameObject RespawnPos;
    public GameObject player;
    void Start()
    {
        RespawnPos.SetActive(false);
    }
    public void ReSpawn()
    {
       player.transform.position= RespawnPos.transform.position;
    }
    public void ResetRespawm()
    {
        RespawnPos.SetActive(false);
    }
}
