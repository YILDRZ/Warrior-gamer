using Unity.IO;
[System.Serializable]
public class PlayerData 
{
    public string name;
    public int coin;
    public int damageValue;

     public PlayerData()
    {
        
    }
    public PlayerData(string name,int coin,int damageValue)
    {
        this.name=name;
        this.coin=coin;
        this.damageValue=damageValue;
    }
}
