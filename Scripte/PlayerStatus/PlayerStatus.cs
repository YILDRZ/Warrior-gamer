using Unity.VisualScripting;

using UnityEngine;
[CreateAssetMenu(fileName = "PlayerStatus", menuName = "Game/Player Status")]
public class PlayerStatus : ScriptableObject
{
    public bool ısstarted;
    public float CurrentHP;
    public float maxHP=100f;
    public float damage;
    public float startDamage=10f;
    public float TotalCoin;
    public float StartCoin=0;
  
    public void StartStatus()
    {
        if(ısstarted) return;

        CurrentHP=maxHP;
       damage=startDamage;
        TotalCoin=StartCoin;

        ısstarted=true;
    }
    public void ContuineStatus()
    {
        ısstarted=false;
        StartStatus();
    }
}
