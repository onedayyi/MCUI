using Microsoft.Unity.VisualStudio.Editor;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.UIElements;

public class Frame : MonoBehaviour
{
    public Camera mainCamera;                       //摄像机
    public Transform childTransform;                //子对象的TransForm组件
    public UnityEngine.UI.Image childImage;         //子对象的image组件
    public Inventory Inventory;                     //自己的Inventory组件

    public float distanceFromCamera = 1f;           //鼠标深度  （固定）
    public bool isClicked;                          //被点击

    private void Awake()
    {


    }
    private void Start()
    {
        childTransform = transform.GetChild(0);
        childImage = childTransform.GetComponent<UnityEngine.UI.Image>();
    }
    void Update()
    {
        if (isClicked)
        {
            FollowMouse();

        }

        if (Input.GetMouseButtonDown(1))
        {
            isClicked = false;
        }
    }

    public void IsClick()           //在Event Trigger中设置点击事件
    {
        isClicked = true;

    }

    public void FollowMouse()
    {
        // 直接转换（在固定深度）
        Vector3 worldPosition = GetMouseWorldPositionDirect();

        transform.position = worldPosition;

        // 调试信息
        Vector2 screenPos = mainCamera.WorldToScreenPoint(transform.position);

        childTransform.position = screenPos;             //图片坐标跟随鼠标坐标
        //Debug.Log($"物体位置: {transform.position}, 屏幕位置: {screenPos}");d
    }
    Vector3 GetMouseWorldPositionDirect()                   //鼠标射线默认深度
    {
        Vector3 mousePos = Input.mousePosition;             //鼠标坐标
        mousePos.z = distanceFromCamera;                    //默认z轴深度
        return mainCamera.ScreenToWorldPoint(mousePos);
    }
}

