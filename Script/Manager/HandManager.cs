using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HandManager : MonoBehaviour
{
    public ItemSO handItem;                     //鼠标上的SO
    public static HandManager Instance { get; private set; }


    private void Awake()
    {
        Instance = this;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && EventSystem.current.IsPointerOverGameObject() == false)
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);    //从主摄像机创建一条射线，方向指向鼠标在屏幕上的位置

            RaycastHit hit;                                             //声明射线碰撞信息变量
            bool isCollide = Physics.Raycast(ray, out hit);             //发射射线并检测碰撞，结果存储在hit变量中

            //Debug.Log(hit);
            }
        }
    }


