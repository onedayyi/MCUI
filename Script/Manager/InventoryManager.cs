using System.Collections;
using System.Collections.Generic;
using UnityEditor.VersionControl;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }   //单列模式

    public ItemSO[] inventoryList = new ItemSO[27];    //背包 静态数组 能装27个类型为ItemSO的元素
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); return;
        }
        Instance = this;
    }


    public void AddItem(ItemSO item)                //添加到仓库
    {       //遍历每一个格子无法添加物品的情况：1.无法堆叠 2.所有格子都有物品

        for(int i = 0; i < inventoryList.Length; i++)
        {
            if (inventoryList[i] != null)                   //格子不为空,查看是否可堆叠
            {
                if(item.name == inventoryList[i].name && inventoryList[i].currentStackSize < inventoryList[i].maxStackSize) //名称相同且可堆叠
                {
                    inventoryList[i].currentStackSize++;   //堆叠成功
                    EventSO.InvetoryUpdate(inventoryList);
                    return;
                }

            }
            else                        //格子为空
            {
                ItemSO newItem = Instantiate(item);         //创建新的SO
                inventoryList[i] = newItem;
                EventSO.InvetoryUpdate(inventoryList);
                //Debug.Log($"添加新物品: {item.name} 到格子 {i}");
                return;
            }
            
        }
    }
    public void GetItem(Inventory inventory)
    {

    }
    public void ChangeItem(Inventory inventory_A, Inventory inventory)
    {
        inventoryList[inventory_A.id] = inventory.item;
        inventoryList[inventory.id] = inventory_A.item;
    }
    public void RemoveItem(int id)
    {
        inventoryList[id] = null;
    }
}
