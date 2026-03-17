using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIMain : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI txtCoin;
    [SerializeField] TextMeshProUGUI txtGem;

    [SerializeField] Button btnUpgrade;

    private void OnEnable()
    {
        btnUpgrade.onClick.AddListener(OnClickUpgrade);

        EventManager.Instance.AddEvent(EventName.UPDATE_COIN, SetTextCoin);
    }

    private void OnDisable()
    {
        btnUpgrade.onClick.RemoveListener(OnClickUpgrade);

        EventManager.Instance.RemoveEvent(EventName.UPDATE_COIN, SetTextCoin);
    }

    public void Init()
    {
        txtCoin.text = Utils.FormatMoney(DataManager.Instance.DataUser.Coin);
        txtGem.text = Utils.FormatMoney(DataManager.Instance.DataUser.Gem);
    }

    private void SetTextCoin(object data)
    {
        txtCoin.text = Utils.FormatMoney(DataManager.Instance.DataUser.Coin);
    }

    private void OnClickUpgrade()
    {
        UIManager.Instance.ShowUIUpgrade();
    }
}
