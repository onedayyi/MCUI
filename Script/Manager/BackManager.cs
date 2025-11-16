using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackManager : MonoBehaviour
{
    public int lattices = 27;           //格子数量
    public Inventory[] slots;       //存储框的列表
    public GameObject backManager;
    public static BackManager Instance { get; private set; }   //单列模式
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
        slots = GetComponentsInChildren<Inventory>();
    }
    private void OnEnable()
    {
        EventSO.OnInventoryUpDate += Distribute;
    }
    private void OnDisable()
    {
        EventSO.OnInventoryUpDate -= Distribute;
        
    }
    public void Distribute(ItemSO[] items)        //分配数据
    {
        int minLength = Mathf.Min(slots.Length, items.Length);          //选择更小的数组
        for (int i = 0; i < minLength; i++)
        {
            if(items[i] != null)
            {
                slots[i].item = items[i];
                //slots[i].LoadItems();
            }
            else
            {
                
            }
        }
    }
}
