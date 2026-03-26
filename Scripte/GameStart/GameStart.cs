using UnityEngine;

public class GameStart : MonoBehaviour
{
    public PlayerStatus playerStatus;


    void Start()
    {
        playerStatus.ısstarted=false;
        playerStatus.StartStatus();
    }
}
