using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{

    public int id;              //当前物品栏id
    public ItemSO item;         //当前存储的物品
    public Vector2 rect;

    public InventoryManager inventoryManager;       //库存管理器
    public MouseInventory mouseInventory;           //鼠标文件
    public Color color;                             //一个颜色，HSVA通道都为0

    [Header("点击设置")]
    public bool isDrag;                             // 被拖拽
    [Header("摄像机设置")]
    public Camera mainCamera;                       // 摄像机
    public float distanceFromCamera = 1f;           // 鼠标深度（固定）
    [Header("子组件")]
    public Inventory inventory;
    public RectTransform rectTransform;             //UI坐标
    public Image spriteUI;                         //Image组件
    public Transform IconTransform;
    public Transform TextTransform;
    public TMP_Text item_Number_text;

    public Vector3 originalWorldPosition;
    public Vector3 originalIconPosition;

    private void Awake()
    {
        // 安全的获取组件
        inventory = GetComponent<Inventory>();
        
        // 自动查找主摄像机（如果未在Inspector中赋值）
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null)
            {
                mainCamera = FindObjectOfType<Camera>();
            }

            if (mainCamera != null)
            {
                //Debug.Log("自动找到摄像机: " + mainCamera.name);
            }
            else
            {
                //Debug.LogError("找不到摄像机！请手动在Inspector中赋值。");
            }
        }

        // 安全获取子物体和Image组件
        if (transform.childCount > 0)
        {
            IconTransform = transform.GetChild(0);
            spriteUI = IconTransform.GetComponent<Image>();

            TextTransform = transform.GetChild(1);
            item_Number_text = TextTransform.GetComponent<TMP_Text>();
            rectTransform = IconTransform.GetComponent<RectTransform>();

            if (spriteUI != null)
            {
                spriteUI.raycastTarget = true; // 禁用射线检测
            }
        }
        else
        {
            Debug.LogError("没有找到子物体！");
        }
    }
    private void Start()
    {
        inventoryManager = InventoryManager.Instance;
        mouseInventory = MouseInventory.Instance;

        rect = mainCamera.WorldToScreenPoint(transform.position);

        originalWorldPosition = transform.position;
        originalIconPosition = IconTransform.position;
    }
    private void Update()
    {
        if (item)
        {
            LoadItems();
        }
        else
        {
            DontLoadItems();
        }
        if (isDrag)
        {
            FollowMouse();
        }
        // 安全检查所有必要的引用
        if (mainCamera == null || IconTransform == null || spriteUI == null) return;

        // 安全检查MouseInventory实例
        if (MouseInventory.Instance == null)
        {
            Debug.LogError("MouseInventory.Instance 为 null!");
            return;
        }
    }
    public void DontLoadItems()
    {
        spriteUI.enabled = false;
    }
    public void LoadItems()                 //有物品载入时
    {
        spriteUI.enabled = true;
        spriteUI.sprite = item.icon;

        if(item.icon != null)
            item_Number_text.text = item.currentStackSize == 1 ? "" : $"{item.currentStackSize}";

    }
    public void IsClick() // 在Event Trigger中设置点击事件
    {
        if(inventory != null)
        {
            MouseInventory.Instance.Exchange(inventory);
        }
        Debug.Log("被点击");
    }
    public void DragSO()                            //拖拽
    {
        //FollowMouse();
        isDrag = true;
    }
    public void ReturnSO()                      //回位
    {
        if (isDrag)
        {
            isDrag = false;
            transform.position = originalWorldPosition;
            IconTransform.position = originalIconPosition;
        }
    }
    public void ChangeSO(Inventory inventory)          //交换物品 ref：有值传递变为引用传递，能修改原始变量
    {
        if (!isDrag)
        {
            ItemSO aItem = inventory.item;
            inventory.item = item;
            item = aItem;
            Debug.Log("改变存储的物品，执行交换" + item + this.name + inventory.name);
        }
    }
    public void GetSO(ItemSO itemSO)             //获得
    {
        if(itemSO == null) return;

        item = itemSO;
        Debug.Log("获得物品");
    }
    public void LoseSO()                        //丢弃
    {
        InventoryManager.Instance.RemoveItem(id);
    }

    public void FollowMouse()
    {
        // 安全检查
        if (mainCamera == null || IconTransform == null) return;

        // 直接转换（在固定深度）
        Vector3 worldPosition = GetMouseWorldPositionDirect();

        // 调试信息
        Vector2 screenPos = mainCamera.WorldToScreenPoint(worldPosition);

        // 安全设置子物体位置
        if (IconTransform != null)
        {
            IconTransform.transform.position = screenPos; // 图片坐标跟随鼠标坐标
        }
    }

    Vector3 GetMouseWorldPositionDirect() //屏幕上的鼠标坐标
    {
        if (mainCamera == null) return Vector3.zero;

        Vector3 mousePos = Input.mousePosition; // 鼠标坐标
        mousePos.z = distanceFromCamera;        // 默认z轴深度
        return mainCamera.ScreenToWorldPoint(mousePos);
    }
}
