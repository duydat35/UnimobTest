using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIConstructionItem : MonoBehaviour
{
    [Header("Upgrade")]
    [SerializeField] private GameObject objUpgrade;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtValue;
    [SerializeField] private TextMeshProUGUI txtTime;
    [SerializeField] private TextMeshProUGUI txtPriceUpgrade;
    [SerializeField] private GameObject objUpgradeMax;
    [SerializeField] private Slider sliderLevel;
    [SerializeField] private Button btnUpgrade;
    [SerializeField] private Button btCloseUpgrade;

    [Header("Info")]
    [SerializeField] private TextMeshProUGUI txtValueInfo;
    [SerializeField] private TextMeshProUGUI txtValuePerMin;
    [SerializeField] private Image imgIcon;
    [SerializeField] private UIIcon icon;

    private DataConstruction _data;

    public void OnEnable()
    {
        btCloseUpgrade.onClick.AddListener(OnClickCloseUpgrade);
        btnUpgrade.onClick.AddListener(OnClickUpgrade);

        EventManager.Instance.AddEvent(EventName.UPGRADE_ITEM, SetUpUIInfo);
    }

    public void OnDisable()
    {
        btCloseUpgrade.onClick.RemoveListener(OnClickCloseUpgrade);
        btnUpgrade.onClick.RemoveListener(OnClickUpgrade);

        EventManager.Instance.RemoveEvent(EventName.UPGRADE_ITEM, SetUpUIInfo);
    }

    public void Init(DataConstruction data)
    {
        _data = data;
        objUpgrade.SetActive(false);

        SetUpUIInfo(null);
        SetUpUIUpgrade();
    }

    public void ShowUpgrade()
    {
        objUpgrade.transform.localScale = Vector3.zero;
        objUpgrade.SetActive(true);
        objUpgrade.transform.DOScale(Vector3.one, 0.3f)
             .SetEase(Ease.OutBack);
        SetUpUIUpgrade();
    }

    private void SetUpUIUpgrade()
    {
        if (DataManager.Instance.GetCurrentLevel(_data.Type) >= DataManager.Instance.GetDataConsturion(_data.Type).levelConfigs.Count)
        {
            objUpgradeMax.SetActive(true);
            btnUpgrade.gameObject.SetActive(false);
        }
        else
        {
            objUpgradeMax.SetActive(false);
            btnUpgrade.gameObject.SetActive(true);
        }

        txtLevel.text = "Level " + DataManager.Instance.GetCurrentLevel(_data.Type).ToString();
        txtName.text = _data.Name;
        txtValue.text = Utils.FormatMoney(DataManager.Instance.GetConstructionValue(_data.Type));
        txtTime.text = _data.TimeBuild + "s";
        txtPriceUpgrade.text = Utils.FormatMoney(DataManager.Instance.GetConstructionPrice(_data.Type));

        sliderLevel.maxValue = DataManager.Instance.GetDataConsturion(_data.Type).levelConfigs.Count;
        sliderLevel.value = DataManager.Instance.GetCurrentLevel(_data.Type);
    }

    public void SetUpUIInfo(object data)
    {
        imgIcon.sprite = icon.GetIcon(_data.Type);
        txtValueInfo.text = Utils.FormatMoney(DataManager.Instance.GetConstructionValue(_data.Type));
        txtValuePerMin.text = Utils.FormatMoney((long)GetValuePerMinute(DataManager.Instance.GetConstructionValue(_data.Type), _data.TimeBuild)) + "/m";
    }

    public double GetValuePerMinute(double value, float time)
    {
        return value * (double)(60f / time);
    }

    private void OnClickCloseUpgrade()
    {
        objUpgrade.transform.DOKill();

        objUpgrade.transform.DOScale(0f, 0.2f)
             .SetEase(Ease.InBack)
             .OnComplete(() =>
             {
                 objUpgrade.SetActive(false);
             });
    }

    private void OnClickUpgrade()
    {
        var curLevel = DataManager.Instance.GetCurrentLevel(_data.Type);
        DataManager.Instance.DataUser.LevelConstruction[_data.Type] = curLevel + 1;

        SetUpUIUpgrade();
        SetUpUIInfo(null);
    }
}
