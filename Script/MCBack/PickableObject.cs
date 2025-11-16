using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickableObject : MonoBehaviour
{
    public ItemSO itemSO;

    protected void Interact()      //与玩家的交互
    {
        Destroy(this.gameObject);                   //销毁物品
        InventoryManager.Instance.AddItem(itemSO);  //添加物品到库存   Instance：单例模式的静态实例
    }
}
