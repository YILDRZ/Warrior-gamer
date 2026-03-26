using System.Collections.Generic;
using UnityEngine;

public class Inventroy : MonoBehaviour
{
    public enum Item
    {
        postion,
        boost,
        coin
    }
    
    
   public Dictionary<Item,int> items=new Dictionary<Item, int>();

    void Start()
    {
        items[Item.postion]=0;
        items[Item.boost]=0;
        items[Item.coin]=0;
    }
    public void AddItem(Item ıtem,int amount=1)
    {
        items[ıtem]+=amount;

         Debug.Log(ıtem + " : " + items[ıtem]);
    }
    public bool UseItem(Item ıtem)
    {
        if(items[ıtem]<=0)
        return false;
        
        items[ıtem]--;
         Debug.Log(ıtem + " used. Left: " + items[ıtem]);
        return true;
    }
}
