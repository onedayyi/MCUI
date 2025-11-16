using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    //public ItemSO itemSO;

    public void OnCollisionEnter2D(Collision2D Collision)
    {
        if(Collision.gameObject.tag == "DroppedItems")
        {
            PickableObject po = Collision.gameObject.GetComponent<PickableObject>();

            if (po != null)
            {
                InventoryManager.Instance.AddItem(po.itemSO);   //将物品添加到库存管理器中
                Destroy(po.gameObject);                         //销毁物品
            }
        }
    }

}
