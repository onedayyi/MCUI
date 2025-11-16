using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackUI : MonoBehaviour
{
    public static BackUI Instance { get; private set; }        //全局单例
    
    

    public GameObject uiGameObject;
    public bool isShow;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        Instance = this;

        Hide();
    }
    private void Start()
    {
        uiGameObject = transform.Find("UI").gameObject;

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))        //按B打开/关闭背包
        {
            if (isShow)
            {
                Hide();
                isShow = false;
            }
            else
            {
                Show();
                isShow = true;
            }
        }
    }

    public void Show()
    {
        uiGameObject.SetActive(true);
    }
    public void Hide()
    {
        uiGameObject.SetActive(false);
    }
}
