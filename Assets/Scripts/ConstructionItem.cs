using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConstructionItem : MonoBehaviour
{
    [SerializeField] public int Id;

    [SerializeField] private UIConstructionItem uIConstruction;
    [SerializeField] private ClickObject clickItem;
    [SerializeField] private List<Transform> posTomato;
    [SerializeField] private List<GameObject> listTomato;

    [SerializeField] private Transform posWait;


    public DataConstruction Data;
    public int IdDelivery = -1;

    public Transform PosWait { get => posWait; set => posWait = value; }

    private void OnEnable()
    {
        clickItem.onClick.AddListener(OnClickItem);
    }

    private void OnDisable()
    {
        clickItem.onClick.RemoveListener(OnClickItem);
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Init(DataConstruction data)
    {
        Data = data;
        listTomato.ForEach(x => x.SetActive(false));
        uIConstruction.Init(data);
    }

    public void ShowTomato()
    {
        var index = 0;

        for (int i = 0; i < posTomato.Count; i++)
        {
            DOVirtual.DelayedCall(i * .15f, () =>
            {
                listTomato[index].SetActive(true);
                index++;

                if (index == posTomato.Count)
                {
                    GameManager.Instance.PlayDeliveryGetItem(this);
                }
            });
        }
    }

    public void PlayMoveTomato(Delivery delivery)
    {
        IdDelivery = delivery.ID;
        var t = 0;
        for (int i = 0; i < listTomato.Count; i++)
        {
            Transform tomato = listTomato[i].transform;
            Vector3 end = delivery.ListPoint[i].position;

            tomato.DOJump(end, 1f, 1, 0.6f)
           .SetDelay(i * 0.1f)
           .OnComplete(() =>
               {
                   listTomato[t].SetActive(false);
                   listTomato[t].transform.localPosition = Vector3.zero;
                   delivery.ShowTomato(t);
                   t++;

                   if (t == listTomato.Count)
                   {
                       GameManager.Instance.CheckCustomerWait();
                       DOVirtual.DelayedCall(.5f, () =>
                       {
                           ShowTomato();
                       });
                   }
               });
        }
    }

    public void SetPosition(Vector3 pos)
    {
        gameObject.transform.position = pos;
    }

    private void OnClickItem()
    {
        uIConstruction.ShowUpgrade();
    }

}
