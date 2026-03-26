using System.IO;
using UnityEngine;

public class SaveLoad : MonoBehaviour
{
   public PlayerData pd=new PlayerData();
    void Start()
    {
        JsonLoad();
    }
    public void JsonData()
    {
        string jsonString=JsonUtility.ToJson(pd);
        File.WriteAllText(Application.dataPath+"/save/playerData",jsonString);
    }
    public void JsonLoad()
    {
        string path=Application.dataPath+"/save/playerData";
        if (File.Exists(path))
        {
            string jsonRead=File.ReadAllText(path);
            pd=JsonUtility.FromJson<PlayerData>(jsonRead);
        }
        else
        {
            Debug.Log("there is no data");
        }
    }
}
