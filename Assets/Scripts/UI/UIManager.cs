using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] private UIMain uIMain;
    [SerializeField] private UIUpgrade uIUpgrade;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        uIMain.Init();
    }

    public void ShowUIUpgrade()
    {
        uIUpgrade.Show();
    }
}
