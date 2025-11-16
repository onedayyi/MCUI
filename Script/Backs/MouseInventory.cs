using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class MouseInventory : MonoBehaviour
{
    public Camera mainCamera;               //主摄像头
    public ItemSO item;
    public Inventory inventory_A;

    public RectTransform rectTransform;     //UI
    public static MouseInventory Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); return;
        }
        Instance = this;
    }

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1) && item && inventory_A)
        {
            inventory_A.ReturnSO();
            inventory_A = null;
            item = null;
        }
    }
    public void Exchange(Inventory inventorySO)     //
    {
        if(inventory_A == null)
            inventory_A = inventorySO;
            
        if(!inventorySO.item && !item)            //格子鼠标都无
        {
            Debug.Log("格子鼠标都无");
            return;
        }else if (inventorySO.item && !item)      //格子有，鼠标无
        {
            Debug.Log("格子有，鼠标无");
            inventorySO.DragSO();       //拖拽
            item = inventorySO.item;
        }else if (!inventorySO.item && item)      //格子无，鼠标有
        {
            Debug.Log("格子无，鼠标有");
            inventorySO.GetSO(item);  //获得
            item = null;
        }else if(inventorySO.item && item)        //格子鼠标都有
        {
            Debug.Log("格子鼠标都有");
            InventoryManager.Instance.ChangeItem(inventory_A, inventorySO);
            inventorySO.ChangeSO(inventory_A);//交换
            //item = inventorySO.item;
            //Debug.Log(item+"当前+点击的目标"+inventorySO.item);
        }
        else
        {
            Debug.Log("鼠标与格子出现交互错误");
        }
    }

}
