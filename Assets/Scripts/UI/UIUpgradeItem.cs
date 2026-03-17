using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIUpgradeItem : MonoBehaviour
{
    [SerializeField] private UIIcon icon;
    [SerializeField] private Image imgIcon;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtDes;
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private Button btnUpgrade;

    private void OnEnable()
    {
        btnUpgrade.onClick.AddListener(OnClickUpgrade);
    }

    private void OnDisable()
    {
        btnUpgrade.onClick.RemoveListener(OnClickUpgrade);
    }


    public DataUpgrade _data;

    public void Init(DataUpgrade data)
    {
        _data = data;

        SetupUI();

    }

    public void SetupUI()
    {
        imgIcon.sprite = icon.GetIcon(_data.ConstructionType);
        txtName.text = string.Format(_data.Name, _data.ConstructionType.ToString());
        txtDes.text = string.Format(_data.Des, _data.ConstructionType.ToString());
        txtPrice.text = Utils.FormatMoney(_data.Price);
    }

    private void OnClickUpgrade()
    {
        if (_data.ConstructionType == ConstructionType.None)
        {
            GameManager.Instance.AddCustomer(_data.Value);
        }
        else if (_data.ConstructionType == ConstructionType.All)
        {
            DataManager.Instance.AddValueUpgrade(ConstructionType.Clay, _data.Value);
            DataManager.Instance.AddValueUpgrade(ConstructionType.Steel, _data.Value);
            DataManager.Instance.AddValueUpgrade(ConstructionType.Wheat, _data.Value);
            DataManager.Instance.AddValueUpgrade(ConstructionType.Wood, _data.Value);

            EventManager.Instance.Notify(EventName.UPGRADE_ITEM);
        }
        else
        {
            DataManager.Instance.AddValueUpgrade(_data.ConstructionType, _data.Value);

            EventManager.Instance.Notify(EventName.UPGRADE_ITEM);
        }

        DataManager.Instance.DataUser.ListIdUpgraded.Add(_data.Id);
        gameObject.SetActive(false);
    }
}
