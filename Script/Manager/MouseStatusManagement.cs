using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseStatusManagement : MonoBehaviour
{
    public static MouseStatusManagement Instance { get; private set; }
    public bool isMoveItems;            //正在移动物品

    void Start()
    {
        if (Instance != null && Instance != this)  //单例模式初始化
        {
            Destroy(this.gameObject); return;
        }
        Instance = this;
    }
}
