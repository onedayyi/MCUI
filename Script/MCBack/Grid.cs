using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour
{
    public Goods currentGoods;          //当前物品

    //private void OnMouseDown()
    //{
    //    HandManager.Instance.OnCellClick(this);
    //}

    //public bool AddPlant(Plant plant)                   //放置植物
    //{
    //    if (currentPlant != null) return false;         //当前格子有植物则返回false

    //    currentPlant = plant;                           //当前植物 = 选择的植物
    //    currentPlant.transform.position = transform.position;       //坐标偏移 将植物放在格子上
    //    plant.TransitionToEnable();
    //    return true;
    //}
}
