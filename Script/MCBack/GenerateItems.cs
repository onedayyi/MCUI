using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenerateItems : MonoBehaviour              //生成物品
{
    public int number = 3;
    public ItemDBSO itemDBSO;

    private void Start()
    {
        
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            GenerateItem();
        }
    }

    public void GenerateItem()
    {
        for (int i = 0; i < number; i++)        //生成掉落物
        {
            SpawnPickableItem();
        }
    }
    private void SpawnPickableItem()        //产出物品
    {
        ItemSO item = ItemDBManager.Instance.GetRandomItem();       //1.获取随机物品    创建ItemSo类型的临时物品
        //print(transform.position);                                
        GameObject go = GameObject.Instantiate(item.prefab, transform.position, Quaternion.identity); //2.实例化物品预制体
        //go.tag = Tag.INTERACTABLE;                           //设置为可交互标签
        Animator anim = go.GetComponent<Animator>();        //3.禁用动画（防止预制体自带动画干扰）
        if (anim != null)
        {
            anim.enabled = false;
        }
        PickableObject po = go.AddComponent<PickableObject>();  //4.添加可拾取组件并设置物品数据
        po.itemSO = item;

        Collider collider = go.GetComponent<Collider>();        //5.配置物理组件
        if (collider != null)
        {
            collider.enabled = true;                    //开启collider组件
            collider.isTrigger = false;                 //关闭Trigger触发器
        }
        Rigidbody rgd = go.GetComponent<Rigidbody>();
        if (rgd != null)
        {
            rgd.isKinematic = false;        //启用物理
            rgd.useGravity = true;          //启用重力
        }
    }

}
