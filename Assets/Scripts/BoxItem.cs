using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxItem : MonoBehaviour
{
    [SerializeField] public int Id;

    [SerializeField] private ClickObject clickBox;
    [SerializeField] private UIBoxItem uIBoxItem;

    [SerializeField] private Animation animBox;

    private const string BOXOPEN = "BoxOpen";
    private const string BOXIDLE = "BoxIdle";

    private DataConstruction _data;

    public void OnEnable()
    {
        clickBox.onClick.AddListener(OnClickBox);
    }

    public void OnDisable()
    {
        clickBox.onClick.RemoveListener(OnClickBox);
    }

    private void Start()
    {
        //Init();
    }

    public void Init(DataConstruction data)
    {
        _data = data;

        gameObject.SetActive(true);
        animBox.Play(BOXIDLE);
        uIBoxItem.Init(data, () => OnClickBuild());
    }

    public void SetPositon(Transform trs)
    {
        gameObject.transform.position = trs.position;
    }

    // BOX

    public void OnClickBuild()
    {
        animBox.Play(BOXOPEN);
        uIBoxItem.PlaySlider(() =>
        {
            GameManager.Instance.ShowConstruction(Id, _data);
            gameObject.SetActive(false);
        });
    }

    private void OnClickBox()
    {
        uIBoxItem.ShowBuildUI();
    }
}
