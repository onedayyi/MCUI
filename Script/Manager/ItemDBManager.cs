using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDBManager : MonoBehaviour
{
    public static ItemDBManager Instance { get; private set; }  //单例模式

    public ItemDBSO itemDB;
    void Start()
    {
        if (Instance != null && Instance != this)  //单例模式初始化
        {
            Destroy(this.gameObject); return;
        }
        Instance = this;
    }

    public ItemSO GetRandomItem()       //随机掉落物品
    {
        int randomIndex = Random.Range(0, itemDB.itemList.Count);   //随机选取物品管理器中的某个物品编号
        return itemDB.itemList[randomIndex];    //返回随机物品
    }
}
