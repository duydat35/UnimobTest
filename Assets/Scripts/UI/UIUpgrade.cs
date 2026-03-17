using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIUpgrade : MonoBehaviour
{
    [SerializeField] private Transform content;
    [SerializeField] private UIUpgradeItem uIUpgradeItem;
    [SerializeField] private Button btnClose;

    private Queue<UIUpgradeItem> _temp;
    private readonly Queue<UIUpgradeItem> _items = new();

    private void OnEnable()
    {
        btnClose.onClick.AddListener(OnClickClose);
    }

    private void OnDisable()
    {
        btnClose.onClick.RemoveListener(OnClickClose);
    }

    public void Show()
    {
        Init();
        gameObject.transform.localScale = Vector3.zero;
        gameObject.SetActive(true);
        gameObject.transform.DOScale(1f, 0.3f).SetEase(Ease.OutBack);

    }

    public void Hide()
    {
        gameObject.transform.DOKill();

        gameObject.transform.DOScale(0f, 0.2f)
             .SetEase(Ease.InBack)
             .OnComplete(() => gameObject.SetActive(false));
    }

    public void Init()
    {
        ShowItemUpgrade(DataManager.Instance.GetAvilabeDataUpgrade());
    }

    private void ShowItemUpgrade(List<DataUpgrade> dataUpgrade)
    {
        _temp = new Queue<UIUpgradeItem>(_items);
        foreach (UIUpgradeItem item in _temp)
        {
            item.gameObject.SetActive(false);
        }

        for (int i = dataUpgrade.Count - 1; i >= 0; i--)
        {
            var data = dataUpgrade[i];
            if (_temp.Count > 0)
            {
                var item = _temp.Dequeue();
                item.gameObject.SetActive(true);
                item.Init(data);
            }
            else
            {
                var item = Instantiate(uIUpgradeItem, content);
                item.Init(data);
                _items.Enqueue(item);
            }
        }
    }

    private void OnClickClose()
    {
        Hide();
    }
}
