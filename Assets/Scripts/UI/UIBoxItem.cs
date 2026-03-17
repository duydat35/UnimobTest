using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBoxItem : MonoBehaviour
{
    [Header("BuildItem")]
    [SerializeField] private GameObject objBuildItem;
    [SerializeField] private TextMeshProUGUI txtName;
    [SerializeField] private TextMeshProUGUI txtPrice;
    [SerializeField] private Image imgIcon;
    [SerializeField] private UIIcon icon;
    [SerializeField] private Button btnBuild;
    [SerializeField] private Button btnClose;


    [Header("Slider")]
    [SerializeField] private Slider slider;
    [SerializeField] private TextMeshProUGUI txtTime;

    private Action _onClickBuild = null;
    private DataConstruction _data;


    private void OnEnable()
    {
        btnClose.onClick.AddListener(OnClickClose);
        btnBuild.onClick.AddListener(OnClickBuild);
    }

    private void OnDisable()
    {
        btnClose.onClick.RemoveListener(OnClickClose);
        btnBuild.onClick.AddListener(OnClickBuild);
    }

    public void Init(DataConstruction data, Action onClickBuild = null)
    {
        _data = data;
        _onClickBuild = onClickBuild;
        objBuildItem.SetActive(false);
        SetupUI();
    }

    public void SetupUI()
    {
        txtName.text = _data.Name;
        txtPrice.text = Utils.FormatMoney(_data.PriceUnlock);
        imgIcon.sprite = icon.GetIcon(_data.Type);
    }

    public void ShowBuildUI()
    {
        objBuildItem.SetActive(true);
    }

    public void HideBuildUI()
    {
        objBuildItem.SetActive(false);
    }

    public void ShowSlider()
    {
        slider.gameObject.SetActive(true);
    }

    public void HideSlider()
    {
        slider.gameObject.SetActive(false);
    }

    public void PlaySlider(Action onDone)
    {
        ShowSlider();
        DOVirtual.Float(4, 0, 3, (v) =>
        {
            txtTime.text = v.ToString("F1");
            slider.value = v / 4f;
        }).OnComplete(() =>
        {
            onDone?.Invoke();
            HideSlider();
        });
    }

    private void OnClickBuild()
    {
        HideBuildUI();
        _onClickBuild?.Invoke();
    }

    private void OnClickClose()
    {
        if (!objBuildItem.activeInHierarchy) return;
        HideBuildUI();
    }

}
