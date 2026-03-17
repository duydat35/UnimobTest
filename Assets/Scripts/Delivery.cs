using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Delivery : Human
{

    private long _value = 0;

    public long Value { get => _value; set => _value = value; }

    public override void Init()
    {
        _value = 0;
        base.Init();
    }

    public void PlayMoveTomato(Customer customer)
    {
        var t = 0;
        for (int i = 0; i < ListTomato.Count; i++)
        {
            Transform tomato = ListTomato[i].transform;
            Vector3 end = customer.ListPoint[i].position;

            tomato.DOJump(end, 1f, 1, 0.6f)
           .SetDelay(i * 0.1f)
           .OnComplete(() =>
           {
               ListTomato[t].SetActive(false);
               customer.ShowTomato(t);
               t++;

               if (t == ListTomato.Count)
               {
                   DataManager.Instance.AddCoin(_value);
                   PlayEffect.Instance.PlayGetItemDone(customer.gameObject.transform.position);
                   GameManager.Instance.ClearTransition(ID, customer.IndexWait);
               }
           });
        }
    }

    public void SetValue(DataConstruction data)
    {
        _value = DataManager.Instance.GetConstructionValue(data.Type);
    }
}
