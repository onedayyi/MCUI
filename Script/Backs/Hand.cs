using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hand : MonoBehaviour
{
    public bool isClick;    
    public bool isLoad = false;             //已装载物品
    public ItemSO thisItem;
    public ItemSO lastItem;         //上一个SO

    public static Hand Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;
    }

    private void Update()
    {
        
    }

    public void Exchange(ref ItemSO itemSO)     //交换物品 ref：有值传递变为引用传递，能修改原始变量
    {
        if(itemSO != null && !isLoad)               //装载物品：将"框"上的物品拿到鼠标上
        {                
            lastItem = itemSO;
            isLoad = true;
        }
        else if(itemSO != null && isLoad)           // 交换物品：鼠标上的物品和框上的物品交换
        {
        
            ItemSO temp = thisItem;                 // 保存当前物品
            thisItem = itemSO;                      // 框上物品放到当前
            itemSO = lastItem;                      // 鼠标物品放到框上
            lastItem = temp;                        // 更新鼠标物品
        }
        else if(itemSO == null && isLoad)           // 放置物品：鼠标上有物品，放到空框上
        {
            itemSO = lastItem;
            lastItem = null;
            isLoad = false;
         }
    }











}
